using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcomStore.Models
{
    public class Produit
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du produit est obligatoire")]
        public string Nom { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required, Range(1, 1000000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Prix { get; set; }

        [Required, Range(0, 10000)]
        public int Stock { get; set; }

        [Required]
        public string Categorie { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = "/images/default.png";
    }
}