using System.Globalization;
using System.Text;
using EcomStore.Data;
using EcomStore.Models;
using EcomStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Services;

/// <summary>
/// Contrat du service transactionnel des commandes, analytiques Admin et export CSV.
/// </summary>
public interface IOrderService
{
    Task<List<Commande>> GetUserOrdersAsync(int userId, string? statusFilter = null);
    Task<List<Commande>> GetAllOrdersAsync(string? statusFilter = null, string? search = null);
    Task<Commande?> GetOrderByIdAsync(int orderId);
    Task<ServiceResult<Commande>> CreateOrderFromCartAsync(int userId, CheckoutViewModel checkout);
    Task<ServiceResult<Commande>> UpdateStatusAsync(int commandeId, string nouveauStatut);
    Task<ServiceResult> CancelOrderByClientAsync(int commandeId, int userId);
    Task<AdminOverviewViewModel> GetAdminOverviewAsync();
    Task<List<CustomerSummaryVm>> GetCustomerSummariesAsync(string? search = null);
    Task<byte[]> ExportOrdersCsvAsync(string? statusFilter = null);
}

public class OrderService(
    AppDbContext context,
    ICartService cartService,
    IPromoService promoService,
    ILogger<OrderService> logger) : IOrderService
{
    private readonly AppDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ICartService _cartService = cartService ?? throw new ArgumentNullException(nameof(cartService));
    private readonly IPromoService _promoService = promoService ?? throw new ArgumentNullException(nameof(promoService));
    private readonly ILogger<OrderService> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<List<Commande>> GetUserOrdersAsync(int userId, string? statusFilter = null)
    {
        var query = _context.Commandes
            .AsNoTracking()
            .Where(c => c.UtilisateurId == userId)
            .Include(c => c.Lignes)
            .ThenInclude(l => l.Produit)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(statusFilter) && OrderStatuses.IsValid(statusFilter))
        {
            query = query.Where(c => c.Statut == statusFilter);
        }

        return await query.OrderByDescending(c => c.DateCommande).ToListAsync();
    }

    public async Task<List<Commande>> GetAllOrdersAsync(string? statusFilter = null, string? search = null)
    {
        var query = _context.Commandes
            .AsNoTracking()
            .Include(c => c.Utilisateur)
            .Include(c => c.Lignes)
            .ThenInclude(l => l.Produit)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(statusFilter) && OrderStatuses.IsValid(statusFilter))
        {
            query = query.Where(c => c.Statut == statusFilter);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c =>
                c.Reference.Contains(term) ||
                c.Ville.Contains(term) ||
                (c.Utilisateur != null && (c.Utilisateur.Nom.Contains(term) || c.Utilisateur.Email.Contains(term))));
        }

        return await query.OrderByDescending(c => c.DateCommande).ToListAsync();
    }

    public Task<Commande?> GetOrderByIdAsync(int orderId) =>
        _context.Commandes
            .AsNoTracking()
            .Include(c => c.Utilisateur)
            .Include(c => c.Lignes)
            .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.Id == orderId);

    public async Task<ServiceResult<Commande>> CreateOrderFromCartAsync(int userId, CheckoutViewModel checkout)
    {
        var cart = await _cartService.GetCartSummaryAsync();
        if (cart.Items.Count == 0)
        {
            return ServiceResult<Commande>.Fail("Votre panier est vide.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var productIds = cart.Items.Select(i => i.ProduitId).Distinct().ToList();
            var dbProducts = await _context.Produits
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            var lignes = new List<LigneCommande>();
            decimal sousTotalDb = 0m;

            foreach (var item in cart.Items)
            {
                if (!dbProducts.TryGetValue(item.ProduitId, out var produit))
                {
                    await transaction.RollbackAsync();
                    return ServiceResult<Commande>.Fail($"Le produit « {item.Nom} » n'est plus disponible.");
                }

                if (produit.Stock < item.Quantite)
                {
                    await transaction.RollbackAsync();
                    return ServiceResult<Commande>.Fail($"Stock insuffisant pour « {produit.Nom} » ({produit.Stock} disponible(s)).");
                }

                produit.Stock -= item.Quantite;
                sousTotalDb += produit.Prix * item.Quantite;

                lignes.Add(new LigneCommande
                {
                    ProduitId = produit.Id,
                    Quantite = item.Quantite,
                    PrixUnitaire = produit.Prix
                });
            }

            // Évaluation serveur du code promo (si renseigné)
            decimal remise = 0m;
            int? promoId = null;
            string? codeUtilise = null;

            if (!string.IsNullOrWhiteSpace(checkout.CodePromo))
            {
                var eval = await _promoService.EvaluateAsync(checkout.CodePromo, sousTotalDb);
                if (!eval.IsValid || eval.Promo is null)
                {
                    await transaction.RollbackAsync();
                    return ServiceResult<Commande>.Fail(eval.Message);
                }

                remise = eval.DiscountAmount;
                promoId = eval.Promo.Id;
                codeUtilise = eval.Promo.Code;

                var trackedPromo = await _context.CodesPromo.FindAsync(eval.Promo.Id);
                if (trackedPromo is not null)
                {
                    trackedPromo.NombreUtilisations++;
                }
            }

            var totalApresRemise = Math.Max(0m, sousTotalDb - remise);
            var fraisLivraison = totalApresRemise >= Commande.SeuilLivraisonGratuite ? 0m : Commande.FraisLivraisonStandard;
            var totalFinal = totalApresRemise + fraisLivraison;

            var reference = await GenerateOrderReferenceAsync();
            var commande = new Commande
            {
                Reference = reference,
                UtilisateurId = userId,
                DateCommande = DateTime.UtcNow,
                SousTotal = sousTotalDb,
                Remise = remise,
                FraisLivraison = fraisLivraison,
                Total = totalFinal,
                CodePromoId = promoId,
                CodePromoUtilise = codeUtilise,
                Statut = OrderStatuses.EnAttente,
                AdresseLivraison = checkout.AdresseLivraison.Trim(),
                Ville = checkout.Ville.Trim(),
                Telephone = checkout.Telephone.Trim(),
                ModePaiement = checkout.ModePaiement.Trim(),
                NotesClient = string.IsNullOrWhiteSpace(checkout.NotesClient) ? null : checkout.NotesClient.Trim(),
                Lignes = lignes
            };

            // Sauvegarder les coordonnées par défaut sur le profil si vides
            var user = await _context.Utilisateurs.FindAsync(userId);
            if (user is not null)
            {
                if (string.IsNullOrWhiteSpace(user.Telephone)) user.Telephone = commande.Telephone;
                if (string.IsNullOrWhiteSpace(user.AdresseParDefaut)) user.AdresseParDefaut = commande.AdresseLivraison;
                user.VilleParDefaut = commande.Ville;
            }

            _context.Commandes.Add(commande);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _cartService.ClearCart();
            _logger.LogInformation("Commande {Reference} créée ({Total} DH, promo={Promo}).", commande.Reference, commande.Total, codeUtilise ?? "aucune");
            return ServiceResult<Commande>.Ok(commande, $"Commande {commande.Reference} confirmée avec succès.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Erreur lors de la création de commande pour l'utilisateur {UserId}.", userId);
            return ServiceResult<Commande>.Fail("Une erreur est survenue lors de l'enregistrement de la commande.");
        }
    }

    public async Task<ServiceResult<Commande>> UpdateStatusAsync(int commandeId, string nouveauStatut)
    {
        if (!OrderStatuses.IsValid(nouveauStatut))
        {
            return ServiceResult<Commande>.Fail("Statut de commande non autorisé.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var commande = await _context.Commandes
                .Include(c => c.Lignes)
                .FirstOrDefaultAsync(c => c.Id == commandeId);

            if (commande is null)
            {
                return ServiceResult<Commande>.Fail("Commande introuvable.");
            }

            if (commande.Statut == nouveauStatut)
            {
                return ServiceResult<Commande>.Ok(commande, $"La commande {commande.Reference} est déjà au statut « {nouveauStatut} ».");
            }

            var wasCancelled = commande.Statut == OrderStatuses.Annulee;
            var willBeCancelled = nouveauStatut == OrderStatuses.Annulee;

            if (!wasCancelled && willBeCancelled)
            {
                foreach (var ligne in commande.Lignes)
                {
                    var produit = await _context.Produits.FindAsync(ligne.ProduitId);
                    if (produit is not null) produit.Stock += ligne.Quantite;
                }
            }
            else if (wasCancelled && !willBeCancelled)
            {
                foreach (var ligne in commande.Lignes)
                {
                    var produit = await _context.Produits.FindAsync(ligne.ProduitId);
                    if (produit is null || produit.Stock < ligne.Quantite)
                    {
                        await transaction.RollbackAsync();
                        return ServiceResult<Commande>.Fail("Impossible de réactiver la commande : stock insuffisant.");
                    }
                    produit.Stock -= ligne.Quantite;
                }
            }

            commande.Statut = nouveauStatut;
            commande.DateMiseAJour = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return ServiceResult<Commande>.Ok(commande, $"Commande {commande.Reference} passée au statut « {nouveauStatut} ».");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Erreur mise à jour statut commande {CommandeId}.", commandeId);
            return ServiceResult<Commande>.Fail("Erreur lors de la mise à jour du statut.");
        }
    }

    public async Task<ServiceResult> CancelOrderByClientAsync(int commandeId, int userId)
    {
        var commande = await _context.Commandes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == commandeId && c.UtilisateurId == userId);

        if (commande is null)
        {
            return ServiceResult.Fail("Commande introuvable.");
        }

        if (commande.Statut != OrderStatuses.EnAttente)
        {
            return ServiceResult.Fail("Seules les commandes en attente peuvent être annulées depuis votre espace client.");
        }

        var result = await UpdateStatusAsync(commandeId, OrderStatuses.Annulee);
        return result.Success
            ? ServiceResult.Ok($"La commande {commande.Reference} a été annulée et les articles remis en stock.")
            : ServiceResult.Fail(result.Message ?? "Annulation impossible.");
    }

    public async Task<AdminOverviewViewModel> GetAdminOverviewAsync()
    {
        var produits = await _context.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .ToListAsync();

        var commandes = await _context.Commandes
            .AsNoTracking()
            .Include(c => c.Utilisateur)
            .Include(c => c.Lignes)
            .ThenInclude(l => l.Produit!)
            .ThenInclude(p => p.Categorie)
            .OrderByDescending(c => c.DateCommande)
            .ToListAsync();

        var nbClients = await _context.Utilisateurs.AsNoTracking().CountAsync(u => u.Role == "Client");
        var totalAvis = await _context.Avis.AsNoTracking().CountAsync();

        var activeOrders = commandes.Where(c => c.Statut != OrderStatuses.Annulee).ToList();
        var totalVentes = activeOrders.Sum(c => c.Total);
        var panierMoyen = activeOrders.Count > 0 ? Math.Round(totalVentes / activeOrders.Count, 2) : 0m;

        // 1. Courbe CA sur les 14 derniers jours
        var today = DateTime.UtcNow.Date;
        var dailyLabels = new List<string>();
        var dailyRevenue = new List<decimal>();
        for (var i = 13; i >= 0; i--)
        {
            var day = today.AddDays(-i);
            dailyLabels.Add(day.ToString("dd/MM", CultureInfo.InvariantCulture));
            var daySum = activeOrders
                .Where(c => c.DateCommande.Date == day)
                .Sum(c => c.Total);
            dailyRevenue.Add(daySum);
        }

        // 2. Ventes par catégorie
        var byCategory = activeOrders
            .SelectMany(c => c.Lignes)
            .GroupBy(l => l.Produit?.Categorie?.Nom ?? "Autre")
            .Select(g => new { Categorie = g.Key, Revenue = g.Sum(l => l.PrixUnitaire * l.Quantite) })
            .OrderByDescending(x => x.Revenue)
            .ToList();

        // 3. Répartition des statuts
        var statusLabels = OrderStatuses.All.ToList();
        var statusCounts = statusLabels.Select(s => commandes.Count(c => c.Statut == s)).ToList();

        // 4. Top 5 produits vendus
        var topProducts = activeOrders
            .SelectMany(c => c.Lignes)
            .Where(l => l.Produit is not null)
            .GroupBy(l => l.ProduitId)
            .Select(g =>
            {
                var first = g.First().Produit!;
                return new TopProductVm
                {
                    ProduitId = g.Key,
                    Nom = first.Nom,
                    Categorie = first.Categorie?.Nom ?? string.Empty,
                    ImageUrl = first.ImageUrl,
                    QuantiteVendue = g.Sum(x => x.Quantite),
                    ChiffreAffaires = g.Sum(x => x.PrixUnitaire * x.Quantite)
                };
            })
            .OrderByDescending(x => x.ChiffreAffaires)
            .Take(5)
            .ToList();

        var lowStock = produits
            .Where(p => p.Stock <= 5)
            .OrderBy(p => p.Stock)
            .ThenBy(p => p.Nom)
            .ToList();

        return new AdminOverviewViewModel
        {
            TotalVentes = totalVentes,
            PanierMoyen = panierMoyen,
            NbCommandes = commandes.Count,
            NbEnAttente = commandes.Count(c => c.Statut == OrderStatuses.EnAttente),
            NbClients = nbClients,
            TotalProduits = produits.Count,
            TotalStock = produits.Sum(p => p.Stock),
            NbStockFaible = lowStock.Count,
            TotalAvis = totalAvis,
            DailyLabels = dailyLabels,
            DailyRevenue = dailyRevenue,
            CategoryLabels = byCategory.Select(x => x.Categorie).ToList(),
            CategoryRevenue = byCategory.Select(x => x.Revenue).ToList(),
            StatusLabels = statusLabels,
            StatusCounts = statusCounts,
            TopProduits = topProducts,
            LowStockProduits = lowStock,
            RecentCommandes = commandes.Take(6).ToList()
        };
    }

    public async Task<List<CustomerSummaryVm>> GetCustomerSummariesAsync(string? search = null)
    {
        var query = _context.Utilisateurs
            .AsNoTracking()
            .Include(u => u.Commandes)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.Nom.Contains(term) || u.Email.Contains(term) || u.VilleParDefaut.Contains(term));
        }

        var users = await query.OrderByDescending(u => u.DateCreation).ToListAsync();
        return users.Select(u => new CustomerSummaryVm
        {
            Id = u.Id,
            Nom = u.Nom,
            Email = u.Email,
            Role = u.Role,
            Ville = u.VilleParDefaut,
            Telephone = u.Telephone,
            DateCreation = u.DateCreation,
            NbCommandes = u.Commandes.Count,
            TotalDepense = u.Commandes.Where(c => c.Statut != OrderStatuses.Annulee).Sum(c => c.Total)
        }).ToList();
    }

    public async Task<byte[]> ExportOrdersCsvAsync(string? statusFilter = null)
    {
        var orders = await GetAllOrdersAsync(statusFilter);
        var sb = new StringBuilder();
        sb.AppendLine("Reference;Date;Client;Email;Ville;Telephone;ModePaiement;Statut;SousTotal_DH;Remise_DH;Livraison_DH;Total_DH;CodePromo");

        foreach (var c in orders)
        {
            sb.AppendLine(string.Join(';',
                EscapeCsv(c.Reference),
                c.DateCommande.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                EscapeCsv(c.Utilisateur?.Nom),
                EscapeCsv(c.Utilisateur?.Email),
                EscapeCsv(c.Ville),
                EscapeCsv(c.Telephone),
                EscapeCsv(c.ModePaiement),
                EscapeCsv(c.Statut),
                c.SousTotal.ToString("F2", CultureInfo.InvariantCulture),
                c.Remise.ToString("F2", CultureInfo.InvariantCulture),
                c.FraisLivraison.ToString("F2", CultureInfo.InvariantCulture),
                c.Total.ToString("F2", CultureInfo.InvariantCulture),
                EscapeCsv(c.CodePromoUtilise)));
        }

        // UTF-8 BOM pour ouverture propre directe dans Excel
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        var clean = value.Replace("\"", "\"\"");
        return clean.Contains(';') || clean.Contains('\n') ? $"\"{clean}\"" : clean;
    }

    private async Task<string> GenerateOrderReferenceAsync()
    {
        var year = DateTime.UtcNow.Year;
        var count = await _context.Commandes.CountAsync() + 1;
        var candidate = $"TS-{year}-{count:D4}";

        while (await _context.Commandes.AsNoTracking().AnyAsync(c => c.Reference == candidate))
        {
            count++;
            candidate = $"TS-{year}-{count:D4}";
        }

        return candidate;
    }
}
