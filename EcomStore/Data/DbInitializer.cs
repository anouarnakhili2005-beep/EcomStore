using EcomStore.Models;
using System.Security.Cryptography;
using System.Text;

namespace EcomStore.Data
{
    public static class DbInitializer
    {
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Utilisateurs.Any())
            {
                context.Utilisateurs.AddRange(
                    new Utilisateur
                    {
                        Nom = "Admin Principal",
                        Email = "admin@store.ma",
                        MotDePasseHash = HashPassword("Admin123"),
                        Role = "Admin"
                    },
                    new Utilisateur
                    {
                        Nom = "Anouar Client",
                        Email = "client@store.ma",
                        MotDePasseHash = HashPassword("Client123"),
                        Role = "Client"
                    }
                );
                context.SaveChanges();
            }

            if (!context.Produits.Any())
            {
                context.Produits.AddRange(
                    new Produit { Nom = "Clavier Mécanique RGB", Description = "Switchs Red silencieux, rétroéclairage personnalisable, châssis aluminium.", Prix = 650, Stock = 15, Categorie = "Périphériques", ImageUrl = "https://images.unsplash.com/photo-1595225476474-87563907a212?w=500&q=80" },
                    new Produit { Nom = "Souris Gaming Sans Fil", Description = "Capteur optique 26000 DPI, ultra-légère 58g, autonomie 70h.", Prix = 480, Stock = 20, Categorie = "Périphériques", ImageUrl = "https://images.unsplash.com/photo-1527814050087-3793815479db?w=500&q=80" },
                    new Produit { Nom = "Casque Studio Sans Fil", Description = "Réduction de bruit active (ANC), son Hi-Res, micro détachable.", Prix = 890, Stock = 10, Categorie = "Audio", ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=500&q=80" },
                    new Produit { Nom = "Écran IPS 27\" 165Hz", Description = "Résolution QHD 2K, temps de réponse 1ms, compatible G-Sync.", Prix = 2450, Stock = 6, Categorie = "Écrans", ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=500&q=80" },
                    new Produit { Nom = "Hub USB-C 8-en-1", Description = "HDMI 4K 60Hz, Ethernet RJ45, 3x USB 3.0, lecteur SD et PD 100W.", Prix = 320, Stock = 25, Categorie = "Accessoires", ImageUrl = "https://images.unsplash.com/photo-1625842268584-8f3296236761?w=500&q=80" },
                    new Produit { Nom = "Webcam 4K Pro Stream", Description = "Autofocus rapide, double micro stéréo, cache de confidentialité.", Prix = 740, Stock = 12, Categorie = "Accessoires", ImageUrl = "https://images.unsplash.com/photo-1587826080692-f439cd0b70da?w=500&q=80" }
                );
                context.SaveChanges();
            }
        }
    }
}