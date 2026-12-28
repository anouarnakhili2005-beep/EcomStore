using System.ComponentModel.DataAnnotations;
using EcomStore.Models;

namespace EcomStore.ViewModels;

/// <summary>
/// Espace Profil Client (coordonnées et indicateurs personnels).
/// </summary>
public class ProfileViewModel
{
    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [StringLength(120, MinimumLength = 2)]
    [Display(Name = "Nom complet")]
    public string Nom { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^$|^(\+212|0)[5-7]\d{8}$", ErrorMessage = "Format marocain attendu (ex : 0661248910).")]
    [StringLength(30)]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Adresse de livraison par défaut")]
    public string AdresseParDefaut { get; set; } = string.Empty;

    [StringLength(80)]
    [Display(Name = "Ville par défaut")]
    public string VilleParDefaut { get; set; } = "Casablanca";

    public DateTime DateCreation { get; set; }
    public int OrdersCount { get; set; }
    public int WishlistCount { get; set; }
    public decimal TotalSpent { get; set; }
}

/// <summary>
/// Formulaire de changement sécurisé de mot de passe.
/// </summary>
public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Le mot de passe actuel est obligatoire.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe actuel")]
    public string MotDePasseActuel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nouveau mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nouveau mot de passe")]
    public string NouveauMotDePasse { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez confirmer le nouveau mot de passe.")]
    [Compare(nameof(NouveauMotDePasse), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmation du mot de passe")]
    public string ConfirmationMotDePasse { get; set; } = string.Empty;
}

/// <summary>
/// Page dédiée Mes Commandes côté client.
/// </summary>
public class AccountOrdersViewModel
{
    public List<Commande> Commandes { get; set; } = new();
    public string? StatusFilter { get; set; }
}

/// <summary>
/// Page dédiée Mes Favoris (Wishlist).
/// </summary>
public class WishlistViewModel
{
    public List<Produit> Produits { get; set; } = new();
}
