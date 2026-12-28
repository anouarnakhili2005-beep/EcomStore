using System.ComponentModel.DataAnnotations;
using EcomStore.Models;

namespace EcomStore.ViewModels;

/// <summary>
/// Carte catégorie pour la vitrine et les filtres.
/// </summary>
public class CategoryCardVm
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icone { get; set; } = "box";
    public int ProductCount { get; set; }
}

/// <summary>
/// Page d'accueil riche de la boutique (Hero, Catégories, Promotions, Vedettes, Nouveautés).
/// </summary>
public class ShopHomeViewModel
{
    public Produit? HeroProduit { get; set; }
    public List<CategoryCardVm> Categories { get; set; } = new();
    public List<Produit> PromoProduits { get; set; } = new();
    public List<Produit> FeaturedProduits { get; set; } = new();
    public List<Produit> NewArrivals { get; set; } = new();
    public HashSet<int> WishlistIds { get; set; } = new();
    public CartSummaryDto Panier { get; set; } = new();
    public int TotalProduits { get; set; }
    public CodePromo? PromoBanniere { get; set; }
}

/// <summary>
/// Page Catalogue avec filtres combinables (catégorie, marque, prix, stock, promo, tri) et pagination.
/// </summary>
public class CatalogViewModel
{
    public List<Produit> Produits { get; set; } = new();
    public List<CategoryCardVm> Categories { get; set; } = new();
    public List<string> Marques { get; set; } = new();

    public string? Search { get; set; }
    public string? CategorieSlug { get; set; }
    public string? ActiveCategorieNom { get; set; }
    public string? Marque { get; set; }
    public decimal? PrixMin { get; set; }
    public decimal? PrixMax { get; set; }
    public bool EnStockSeulement { get; set; }
    public bool EnPromoSeulement { get; set; }
    public string Sort { get; set; } = "recent";

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
    public int TotalResults { get; set; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling((double)TotalResults / PageSize));

    public HashSet<int> WishlistIds { get; set; } = new();
    public CartSummaryDto Panier { get; set; } = new();
}

/// <summary>
/// Fiche produit détaillée avec galerie, spécifications, avis clients et produits similaires.
/// </summary>
public class ProductDetailsViewModel
{
    public Produit Produit { get; set; } = null!;
    public List<Produit> ProduitsSimilaires { get; set; } = new();
    public bool EstDansFavoris { get; set; }
    public bool UtilisateurADejaCommente { get; set; }
    public ReviewFormViewModel NewReview { get; set; } = new();
    public Dictionary<int, int> RatingDistribution { get; set; } = new();
    public HashSet<int> WishlistIds { get; set; } = new();
}

/// <summary>
/// Formulaire de dépôt d'avis produit.
/// </summary>
public class ReviewFormViewModel
{
    public int ProduitId { get; set; }

    [Range(1, 5, ErrorMessage = "Veuillez sélectionner une note de 1 à 5 étoiles.")]
    public int Note { get; set; } = 5;

    [Required(ErrorMessage = "Veuillez saisir un titre pour votre avis.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Le titre doit contenir entre 3 et 120 caractères.")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez rédiger votre commentaire.")]
    [StringLength(1000, MinimumLength = 8, ErrorMessage = "Le commentaire doit contenir au moins 8 caractères.")]
    public string Commentaire { get; set; } = string.Empty;
}

/// <summary>
/// Représentation JSON-friendly d'une ligne de panier pour les mises à jour AJAX.
/// </summary>
public class CartItemDto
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

/// <summary>
/// Résumé du panier synchronisé avec la base de données et calcul des frais de livraison.
/// </summary>
public class CartSummaryDto
{
    public List<CartItemDto> Items { get; set; } = new();
    public int TotalItems => Items.Sum(i => i.Quantite);
    public decimal TotalAmount => Items.Sum(i => i.SousTotal);
    public decimal FreeShippingThreshold => Commande.SeuilLivraisonGratuite;
    public decimal ShippingFee => TotalAmount == 0m || TotalAmount >= FreeShippingThreshold ? 0m : Commande.FraisLivraisonStandard;
    public decimal RemainingForFreeShipping => TotalAmount >= FreeShippingThreshold ? 0m : FreeShippingThreshold - TotalAmount;
    public int FreeShippingProgressPercent => TotalAmount <= 0m ? 0 : (int)Math.Min(100m, Math.Round((TotalAmount / FreeShippingThreshold) * 100m));
    public decimal EstimatedTotal => TotalAmount + ShippingFee;
}

/// <summary>
/// Formulaire de validation de commande (Checkout avec code promo et livraison).
/// </summary>
public class CheckoutViewModel
{
    [Required(ErrorMessage = "L'adresse de livraison est obligatoire.")]
    [StringLength(250, MinimumLength = 5, ErrorMessage = "Veuillez saisir une adresse complète (minimum 5 caractères).")]
    [Display(Name = "Adresse de livraison")]
    public string AdresseLivraison { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ville est obligatoire.")]
    [StringLength(80)]
    [Display(Name = "Ville")]
    public string Ville { get; set; } = "Casablanca";

    [Required(ErrorMessage = "Le numéro de téléphone est obligatoire.")]
    [RegularExpression(@"^(\+212|0)[5-7]\d{8}$", ErrorMessage = "Format marocain attendu (ex : 0612345678 ou +212612345678).")]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez choisir un mode de paiement.")]
    [Display(Name = "Mode de paiement")]
    public string ModePaiement { get; set; } = "Paiement à la livraison";

    [StringLength(32)]
    [Display(Name = "Code promo")]
    public string? CodePromo { get; set; }

    [StringLength(400)]
    [Display(Name = "Instructions de livraison (optionnel)")]
    public string? NotesClient { get; set; }

    public decimal RemiseEstimee { get; set; }
    public string? PromoMessage { get; set; }
    public CartSummaryDto Panier { get; set; } = new();

    public decimal TotalApresRemise => Math.Max(0m, Panier.TotalAmount - RemiseEstimee);
    public decimal FraisLivraisonFinaux => TotalApresRemise == 0m || TotalApresRemise >= Commande.SeuilLivraisonGratuite ? 0m : Commande.FraisLivraisonStandard;
    public decimal TotalFinal => TotalApresRemise + FraisLivraisonFinaux;

    public static readonly string[] VillesMaroc =
    [
        "Casablanca",
        "Rabat",
        "Tanger",
        "Marrakech",
        "Fès",
        "Agadir",
        "Meknès",
        "Oujda",
        "Kénitra",
        "Tétouan"
    ];

    public static readonly string[] ModesPaiement =
    [
        "Paiement à la livraison",
        "Carte bancaire (simulation CMI)"
    ];
}

/// <summary>
/// Modèle d'affichage de la confirmation / facture imprimable.
/// </summary>
public class OrderConfirmationViewModel
{
    public Commande Commande { get; set; } = null!;
    public bool IsAdminView { get; set; }
}
