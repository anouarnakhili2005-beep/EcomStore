using EcomStore.Data;
using EcomStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace EcomStore.Controllers
{
    public class ShopController : Controller
    {
        private readonly AppDbContext _context;
        private const string PanierKey = "PanierSession";

        public ShopController(AppDbContext context)
        {
            _context = context;
        }

        private List<PanierItem> GetPanier()
        {
            var data = HttpContext.Session.GetString(PanierKey);
            return string.IsNullOrEmpty(data)
                ? new List<PanierItem>()
                : JsonSerializer.Deserialize<List<PanierItem>>(data) ?? new List<PanierItem>();
        }

        private void SavePanier(List<PanierItem> panier)
        {
            HttpContext.Session.SetString(PanierKey, JsonSerializer.Serialize(panier));
        }

        public async Task<IActionResult> Index(string? search, string? categorie)
        {
            var query = _context.Produits.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Nom.Contains(search) || p.Description.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(categorie))
            {
                query = query.Where(p => p.Categorie == categorie);
            }

            var produits = await query.OrderByDescending(p => p.Id).ToListAsync();
            var panier = GetPanier();

            ViewBag.Categories = await _context.Produits.Select(p => p.Categorie).Distinct().ToListAsync();
            ViewBag.Search = search;
            ViewBag.SelectedCategorie = categorie;
            ViewBag.Panier = panier;
            ViewBag.TotalPanier = panier.Sum(i => i.SousTotal);
            ViewBag.NbArticlesPanier = panier.Sum(i => i.Quantite);

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                ViewBag.MesCommandes = await _context.Commandes
                    .Where(c => c.UtilisateurId == userId)
                    .Include(c => c.Lignes)
                    .ThenInclude(l => l.Produit)
                    .OrderByDescending(c => c.DateCommande)
                    .ToListAsync();
            }

            return View(produits);
        }

        [HttpPost]
        public async Task<IActionResult> AjouterAuPanier(int produitId)
        {
            var produit = await _context.Produits.FindAsync(produitId);
            if (produit == null || produit.Stock <= 0)
            {
                TempData["Error"] = "Produit indisponible en stock.";
                return RedirectToAction("Index");
            }

            var panier = GetPanier();
            var item = panier.FirstOrDefault(i => i.ProduitId == produitId);

            if (item != null)
            {
                if (item.Quantite < produit.Stock)
                    item.Quantite++;
                else
                    TempData["Error"] = "Stock maximum atteint pour ce produit.";
            }
            else
            {
                panier.Add(new PanierItem
                {
                    ProduitId = produit.Id,
                    Nom = produit.Nom,
                    Prix = produit.Prix,
                    Quantite = 1,
                    ImageUrl = produit.ImageUrl
                });
            }

            SavePanier(panier);
            if (TempData["Error"] == null)
                TempData["Success"] = $"\"{produit.Nom}\" ajouté au panier !";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ModifierQuantite(int produitId, int delta)
        {
            var panier = GetPanier();
            var item = panier.FirstOrDefault(i => i.ProduitId == produitId);

            if (item != null)
            {
                var produit = await _context.Produits.FindAsync(produitId);
                var nouvelleQte = item.Quantite + delta;

                if (nouvelleQte <= 0)
                    panier.Remove(item);
                else if (produit != null && nouvelleQte <= produit.Stock)
                    item.Quantite = nouvelleQte;
                else
                    TempData["Error"] = "Stock insuffisant.";

                SavePanier(panier);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RetirerDuPanier(int produitId)
        {
            var panier = GetPanier();
            panier.RemoveAll(i => i.ProduitId == produitId);
            SavePanier(panier);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ValiderCommande()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["Error"] = "Veuillez vous connecter pour confirmer votre commande.";
                return RedirectToAction("Login", "Auth");
            }

            var panier = GetPanier();
            if (!panier.Any())
            {
                TempData["Error"] = "Votre panier est vide.";
                return RedirectToAction("Index");
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Vérification du stock
            foreach (var item in panier)
            {
                var prod = await _context.Produits.FindAsync(item.ProduitId);
                if (prod == null || prod.Stock < item.Quantite)
                {
                    TempData["Error"] = $"Stock insuffisant pour {item.Nom}.";
                    return RedirectToAction("Index");
                }
            }

            var commande = new Commande
            {
                UtilisateurId = userId,
                DateCommande = DateTime.Now,
                Total = panier.Sum(i => i.SousTotal),
                Statut = "En attente",
                Lignes = new List<LigneCommande>()
            };

            foreach (var item in panier)
            {
                var prod = await _context.Produits.FindAsync(item.ProduitId);
                prod!.Stock -= item.Quantite;

                commande.Lignes.Add(new LigneCommande
                {
                    ProduitId = item.ProduitId,
                    Quantite = item.Quantite,
                    PrixUnitaire = item.Prix
                });
            }

            _context.Commandes.Add(commande);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove(PanierKey);
            TempData["Success"] = $"Commande #{commande.Id} confirmée avec succès !";
            return RedirectToAction("Index");
        }
    }
}