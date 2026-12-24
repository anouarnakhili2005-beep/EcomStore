using System.ComponentModel.DataAnnotations;

namespace EcomStore.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string Nom { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string MotDePasseHash { get; set; } = string.Empty;

        // "Admin" ou "Client"
        public string Role { get; set; } = "Client";

        public List<Commande> Commandes { get; set; } = new();
    }
}