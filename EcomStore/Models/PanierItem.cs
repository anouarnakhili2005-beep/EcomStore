namespace EcomStore.Models;

/// <summary>
/// Ligne du panier stocké en session.
/// </summary>
public class PanierItem
{
    public int ProduitId { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Marque { get; set; } = string.Empty;
    public decimal Prix { get; set; }
    public decimal? PrixAncien { get; set; }
    public int Quantite { get; set; }
    public int StockDisponible { get; set; }
    public string ImageUrl { get; set; } = "/images/placeholder-product.svg";

    public decimal SousTotal => Prix * Quantite;
}
