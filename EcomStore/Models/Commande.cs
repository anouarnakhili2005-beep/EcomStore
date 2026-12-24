using System.ComponentModel.DataAnnotations.Schema;

namespace EcomStore.Models
{
    public class Commande
    {
        public int Id { get; set; }
        public DateTime DateCommande { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        // "En attente", "Validée", "Annulée"
        public string Statut { get; set; } = "En attente";

        public int UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }

        public List<LigneCommande> Lignes { get; set; } = new();
    }
}