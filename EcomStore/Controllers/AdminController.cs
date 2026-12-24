using EcomStore.Data;
using EcomStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var produits = await _context.Produits.OrderByDescending(p => p.Id).ToListAsync();
            var commandes = await _context.Commandes
                .Include(c => c.Utilisateur)
                .Include(c => c.Lignes)
                .ThenInclude(l => l.Produit)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();

            ViewBag.TotalVentes = commandes.Where(c => c.Statut != "Annulée").Sum(c => c.Total);
            ViewBag.NbCommandes = commandes.Count;
            ViewBag.NbEnAttente = commandes.Count(c => c.Statut == "En attente");
            ViewBag.TotalStock = produits.Sum(p => p.Stock);
            ViewBag.Commandes = commandes;

            return View(produits);
        }

        private async Task<string?> SaveImageAsync(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0) return null;

            var imagesDir = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(imagesDir))
                Directory.CreateDirectory(imagesDir);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(imagesDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return "/images/" + fileName;
        }

        [HttpPost]
        public async Task<IActionResult> AjouterProduit(Produit produit, IFormFile? imageFile)
        {
            var uploadedUrl = await SaveImageAsync(imageFile);
            if (uploadedUrl != null)
            {
                produit.ImageUrl = uploadedUrl;
            }
            else if (string.IsNullOrWhiteSpace(produit.ImageUrl))
            {
                produit.ImageUrl = "https://images.unsplash.com/photo-1518770660439-4636190af475?w=500&q=80";
            }

            _context.Produits.Add(produit);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Produit ajouté avec succès !";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ModifierProduit(Produit produit, IFormFile? imageFile)
        {
            var existant = await _context.Produits.FindAsync(produit.Id);
            if (existant == null) return RedirectToAction("Index");

            existant.Nom = produit.Nom;
            existant.Description = produit.Description;
            existant.Prix = produit.Prix;
            existant.Stock = produit.Stock;
            existant.Categorie = produit.Categorie;

            var uploadedUrl = await SaveImageAsync(imageFile);
            if (uploadedUrl != null)
            {
                existant.ImageUrl = uploadedUrl;
            }
            else if (!string.IsNullOrWhiteSpace(produit.ImageUrl))
            {
                existant.ImageUrl = produit.ImageUrl;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Produit modifié avec succès !";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> SupprimerProduit(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null) return RedirectToAction("Index");

            bool estDansCommande = await _context.LignesCommandes.AnyAsync(l => l.ProduitId == id);
            if (estDansCommande)
            {
                TempData["Error"] = "Impossible de supprimer ce produit car il figure dans une commande existante (mettez son stock à 0).";
                return RedirectToAction("Index");
            }

            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Produit supprimé.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ChangerStatut(int commandeId, string statut)
        {
            var commande = await _context.Commandes
                .Include(c => c.Lignes)
                .FirstOrDefaultAsync(c => c.Id == commandeId);

            if (commande == null) return RedirectToAction("Index");

            // Si l'admin annule une commande, on remet les articles en stock
            if (statut == "Annulée" && commande.Statut != "Annulée")
            {
                foreach (var ligne in commande.Lignes)
                {
                    var prod = await _context.Produits.FindAsync(ligne.ProduitId);
                    if (prod != null) prod.Stock += ligne.Quantite;
                }
            }

            commande.Statut = statut;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Statut de la commande #{commande.Id} mis à jour : {statut}.";
            return RedirectToAction("Index");
        }
    }
}