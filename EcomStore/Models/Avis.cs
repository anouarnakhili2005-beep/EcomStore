using System.ComponentModel.DataAnnotations;

namespace EcomStore.Models;

/// <summary>
/// Avis et note client (1 à 5 étoiles) associés à un produit.
/// </summary>
public class Avis
{
    public int Id { get; set; }

    public int ProduitId { get; set; }
    public Produit? Produit { get; set; }

    public int UtilisateurId { get; set; }
    public Utilisateur? Utilisateur { get; set; }

    [Range(1, 5, ErrorMessage = "La note doit être comprise entre 1 et 5.")]
    public int Note { get; set; } = 5;

    [Required(ErrorMessage = "Un titre court est obligatoire.")]
    [StringLength(120, MinimumLength = 3)]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le commentaire est obligatoire.")]
    [StringLength(1000, MinimumLength = 8)]
    public string Commentaire { get; set; } = string.Empty;

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}
