using System.ComponentModel.DataAnnotations;

namespace EcomStore.Models;

/// <summary>
/// Représente un compte utilisateur (Client ou Admin) avec ses coordonnées de livraison par défaut.
/// </summary>
public class Utilisateur
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(120, MinimumLength = 2)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse email est obligatoire.")]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string MotDePasseHash { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Role { get; set; } = "Client";

    [StringLength(30)]
    public string Telephone { get; set; } = string.Empty;

    [StringLength(250)]
    public string AdresseParDefaut { get; set; } = string.Empty;

    [StringLength(80)]
    public string VilleParDefaut { get; set; } = "Casablanca";

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public List<Commande> Commandes { get; set; } = new();
    public List<Avis> Avis { get; set; } = new();
    public List<Favori> Favoris { get; set; } = new();
}
