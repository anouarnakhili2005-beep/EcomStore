using System.ComponentModel.DataAnnotations;

namespace EcomStore.Models;

/// <summary>
/// Catégorie normalisée regroupant les produits du catalogue.
/// </summary>
public class Categorie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom de la catégorie est obligatoire.")]
    [StringLength(80, MinimumLength = 2)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(260)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Identifiant d'icône SVG locale (keyboard, headphones, monitor, hard-drive, cpu, cable).</summary>
    [StringLength(40)]
    public string Icone { get; set; } = "box";

    public int OrdreAffichage { get; set; } = 1;

    public List<Produit> Produits { get; set; } = new();
}
