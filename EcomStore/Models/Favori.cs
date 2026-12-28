namespace EcomStore.Models;

/// <summary>
/// Produit sauvegardé dans la liste de favoris (Wishlist) d'un utilisateur.
/// </summary>
public class Favori
{
    public int Id { get; set; }

    public int UtilisateurId { get; set; }
    public Utilisateur? Utilisateur { get; set; }

    public int ProduitId { get; set; }
    public Produit? Produit { get; set; }

    public DateTime DateAjout { get; set; } = DateTime.UtcNow;
}
