using System.Text.Json;
using EcomStore.Data;
using EcomStore.Models;
using EcomStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Services;

/// <summary>
/// Contrat du service de gestion du panier utilisateur stocké en session.
/// </summary>
public interface ICartService
{
    Task<CartSummaryDto> GetCartSummaryAsync();
    Task<ServiceResult<CartSummaryDto>> AddItemAsync(int produitId, int quantite = 1);
    Task<ServiceResult<CartSummaryDto>> UpdateQuantityAsync(int produitId, int delta);
    Task<ServiceResult<CartSummaryDto>> RemoveItemAsync(int produitId);
    void ClearCart();
}

/// <summary>
/// Resynchronise systématiquement le panier avec les prix et stocks réels en base de données.
/// </summary>
public class CartService(
    AppDbContext context,
    IHttpContextAccessor httpContextAccessor) : ICartService
{
    private const string PanierKey = "PanierSession";
    private readonly AppDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

    private ISession Session =>
        _httpContextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException("Session HTTP indisponible.");

    public async Task<CartSummaryDto> GetCartSummaryAsync()
    {
        var rawItems = ReadSessionItems();
        if (rawItems.Count == 0)
        {
            return new CartSummaryDto();
        }

        var ids = rawItems.Select(i => i.ProduitId).Distinct().ToList();
        var dbProducts = await _context.Produits
            .AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var syncedSession = new List<PanierItem>();
        var dtoItems = new List<CartItemDto>();

        foreach (var item in rawItems)
        {
            if (!dbProducts.TryGetValue(item.ProduitId, out var prod) || prod.Stock <= 0)
            {
                continue;
            }

            var safeQty = Math.Clamp(item.Quantite, 1, prod.Stock);
            var safeImg = string.IsNullOrWhiteSpace(prod.ImageUrl) ? ImageService.DefaultPlaceholderUrl : prod.ImageUrl;

            syncedSession.Add(new PanierItem
            {
                ProduitId = prod.Id,
                Nom = prod.Nom,
                Marque = prod.Marque,
                Prix = prod.Prix,
                PrixAncien = prod.PrixAncien,
                Quantite = safeQty,
                StockDisponible = prod.Stock,
                ImageUrl = safeImg
            });

            dtoItems.Add(new CartItemDto
            {
                ProduitId = prod.Id,
                Nom = prod.Nom,
                Marque = prod.Marque,
                Prix = prod.Prix,
                PrixAncien = prod.PrixAncien,
                Quantite = safeQty,
                StockDisponible = prod.Stock,
                ImageUrl = safeImg
            });
        }

        WriteSessionItems(syncedSession);
        return new CartSummaryDto { Items = dtoItems };
    }

    public async Task<ServiceResult<CartSummaryDto>> AddItemAsync(int produitId, int quantite = 1)
    {
        if (quantite <= 0)
        {
            return ServiceResult<CartSummaryDto>.Fail("Quantité invalide.");
        }

        var produit = await _context.Produits.AsNoTracking().FirstOrDefaultAsync(p => p.Id == produitId);
        if (produit is null || produit.Stock <= 0)
        {
            var current = await GetCartSummaryAsync();
            return new ServiceResult<CartSummaryDto>(false, current, "Ce produit est actuellement en rupture de stock.");
        }

        var items = ReadSessionItems();
        var existing = items.FirstOrDefault(i => i.ProduitId == produitId);

        if (existing is not null)
        {
            if (existing.Quantite + quantite > produit.Stock)
            {
                var current = await GetCartSummaryAsync();
                return new ServiceResult<CartSummaryDto>(false, current, $"Stock maximum atteint ({produit.Stock} disponible(s)).");
            }
            existing.Quantite += quantite;
        }
        else
        {
            items.Add(new PanierItem
            {
                ProduitId = produit.Id,
                Nom = produit.Nom,
                Marque = produit.Marque,
                Prix = produit.Prix,
                PrixAncien = produit.PrixAncien,
                Quantite = Math.Min(quantite, produit.Stock),
                StockDisponible = produit.Stock,
                ImageUrl = produit.ImageUrl
            });
        }

        WriteSessionItems(items);
        var updated = await GetCartSummaryAsync();
        return ServiceResult<CartSummaryDto>.Ok(updated, $"« {produit.Nom} » ajouté au panier.");
    }

    public async Task<ServiceResult<CartSummaryDto>> UpdateQuantityAsync(int produitId, int delta)
    {
        var items = ReadSessionItems();
        var existing = items.FirstOrDefault(i => i.ProduitId == produitId);
        if (existing is null)
        {
            return ServiceResult<CartSummaryDto>.Ok(await GetCartSummaryAsync());
        }

        var newQty = existing.Quantite + delta;
        if (newQty <= 0)
        {
            items.Remove(existing);
            WriteSessionItems(items);
            return ServiceResult<CartSummaryDto>.Ok(await GetCartSummaryAsync(), "Article retiré du panier.");
        }

        var produit = await _context.Produits.AsNoTracking().FirstOrDefaultAsync(p => p.Id == produitId);
        if (produit is null || newQty > produit.Stock)
        {
            var current = await GetCartSummaryAsync();
            return new ServiceResult<CartSummaryDto>(false, current, $"Stock insuffisant ({produit?.Stock ?? 0} disponible(s)).");
        }

        existing.Quantite = newQty;
        WriteSessionItems(items);
        return ServiceResult<CartSummaryDto>.Ok(await GetCartSummaryAsync(), "Quantité mise à jour.");
    }

    public async Task<ServiceResult<CartSummaryDto>> RemoveItemAsync(int produitId)
    {
        var items = ReadSessionItems();
        items.RemoveAll(i => i.ProduitId == produitId);
        WriteSessionItems(items);
        return ServiceResult<CartSummaryDto>.Ok(await GetCartSummaryAsync(), "Article supprimé du panier.");
    }

    public void ClearCart() => Session.Remove(PanierKey);

    private List<PanierItem> ReadSessionItems()
    {
        var raw = Session.GetString(PanierKey);
        if (string.IsNullOrEmpty(raw))
        {
            return new List<PanierItem>();
        }

        try
        {
            return JsonSerializer.Deserialize<List<PanierItem>>(raw) ?? new List<PanierItem>();
        }
        catch (JsonException)
        {
            return new List<PanierItem>();
        }
    }

    private void WriteSessionItems(List<PanierItem> items) =>
        Session.SetString(PanierKey, JsonSerializer.Serialize(items));
}
