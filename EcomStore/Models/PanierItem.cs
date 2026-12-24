namespace EcomStore.Models
{
    public class PanierItem
    {
        public int ProduitId { get; set; }
        public string Nom { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public int Quantite { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public decimal SousTotal => Prix * Quantite;
    }
}