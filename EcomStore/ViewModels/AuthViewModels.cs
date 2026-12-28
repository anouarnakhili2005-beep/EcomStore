using System.ComponentModel.DataAnnotations;

namespace EcomStore.ViewModels;

/// <summary>
/// Formulaire de connexion utilisateur.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "L'adresse email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Veuillez saisir une adresse email valide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [DataType(DataType.Password)]
    public string MotDePasse { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

/// <summary>
/// Formulaire d'inscription client.
/// </summary>
public class RegisterViewModel
{
    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 120 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Veuillez saisir une adresse email valide.")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
    [DataType(DataType.Password)]
    public string MotDePasse { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez confirmer votre mot de passe.")]
    [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    [DataType(DataType.Password)]
    public string ConfirmationMotDePasse { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

/// <summary>
/// Modèle composite de la page d'authentification (Connexion + Inscription).
/// </summary>
public class AuthPageViewModel
{
    public LoginViewModel Login { get; set; } = new();
    public RegisterViewModel Register { get; set; } = new();
    public string ActiveTab { get; set; } = "login";
    public string? ErrorMessage { get; set; }
    public string? ReturnUrl { get; set; }
}
