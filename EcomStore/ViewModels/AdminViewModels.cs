using System.ComponentModel.DataAnnotations;
using EcomStore.Models;

namespace EcomStore.ViewModels;

/// <summary>
/// Résumé d'un produit best-seller pour le tableau de bord Admin.
/// </summary>
public class TopProductVm
{
    public int ProduitId { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Categorie { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = "/images/placeholder-product.svg";
    public int QuantiteVendue { get; set; }
    public decimal ChiffreAffaires { get; set; }
}

/// <summary>
/// Résumé d'un client pour la page Clients de l'Admin.
/// </summary>
public class CustomerSummaryVm
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "Client";
    public string Ville { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; }
    public int NbCommandes { get; set; }
    public decimal TotalDepense { get; set; }
}

/// <summary>
/// Vue d'ensemble analytique Admin (KPIs + Chart.js + Alertes).
/// </summary>
public class AdminOverviewViewModel
{
    public decimal TotalVentes { get; set; }
    public decimal PanierMoyen { get; set; }
    public int NbCommandes { get; set; }
    public int NbEnAttente { get; set; }
    public int NbClients { get; set; }
    public int TotalProduits { get; set; }
    public int TotalStock { get; set; }
    public int NbStockFaible { get; set; }
    public int TotalAvis { get; set; }

    public List<string> DailyLabels { get; set; } = new();
    public List<decimal> DailyRevenue { get; set; } = new();
    public List<string> CategoryLabels { get; set; } = new();
    public List<decimal> CategoryRevenue { get; set; } = new();
    public List<string> StatusLabels { get; set; } = new();
    public List<int> StatusCounts { get; set; } = new();

    public List<TopProductVm> TopProduits { get; set; } = new();
    public List<Produit> LowStockProduits { get; set; } = new();
    public List<Commande> RecentCommandes { get; set; } = new();
}

/// <summary>
/// Page Admin : Gestion des produits.
/// </summary>
public class AdminProductsViewModel
{
    public List<Produit> Produits { get; set; } = new();
    public List<Categorie> Categories { get; set; } = new();
    public string? Search { get; set; }
    public int? CategorieId { get; set; }
    public string? StockFilter { get; set; }
    public bool PromoOnly { get; set; }
}

/// <summary>
/// Page Admin : Gestion des catégories.
/// </summary>
public class AdminCategoriesViewModel
{
    public List<CategoryCardVm> Categories { get; set; } = new();
}

/// <summary>
/// Page Admin : Gestion des commandes.
/// </summary>
public class AdminOrdersViewModel
{
    public List<Commande> Commandes { get; set; } = new();
    public string? StatusFilter { get; set; }
    public string? Search { get; set; }
    public int NbEnAttente { get; set; }
}

/// <summary>
/// Page Admin : Gestion des clients.
/// </summary>
public class AdminCustomersViewModel
{
    public List<CustomerSummaryVm> Clients { get; set; } = new();
    public string? Search { get; set; }
}

/// <summary>
/// Page Admin : Gestion des codes promotionnels.
/// </summary>
public class AdminPromosViewModel
{
    public List<CodePromo> Promos { get; set; } = new();
}

/// <summary>
/// Page Admin : Modération des avis clients.
/// </summary>
public class AdminReviewsViewModel
{
    public List<Avis> Avis { get; set; } = new();
}

/// <summary>
/// Formulaire CRUD Produit (Admin).
/// </summary>
public class ProductFormViewModel
{
    public int Id { get; set; }

    [StringLength(40)]
    public string? Sku { get; set; }

    [Required(ErrorMessage = "Le nom du produit est obligatoire.")]
    [StringLength(160, MinimumLength = 2)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "La marque est obligatoire.")]
    [StringLength(80, MinimumLength = 2)]
    public string Marque { get; set; } = string.Empty;

    [StringLength(1500)]
    public string Description { get; set; } = string.Empty;

    [StringLength(2500)]
    public string? Specifications { get; set; }

    [Required(ErrorMessage = "Le prix est obligatoire.")]
    [Range(1, 1000000)]
    public decimal Prix { get; set; }

    [Range(1, 1000000)]
    public decimal? PrixAncien { get; set; }

    [Required(ErrorMessage = "Le stock est obligatoire.")]
    [Range(0, 10000)]
    public int Stock { get; set; }

    [Required(ErrorMessage = "La catégorie est obligatoire.")]
    public int CategorieId { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [StringLength(1500)]
    public string? ImageGalerie { get; set; }

    public bool EstEnVedette { get; set; }

    [Range(0, 60)]
    public int GarantieMois { get; set; } = 12;
}

/// <summary>
/// Formulaire CRUD Catégorie (Admin).
/// </summary>
public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom de la catégorie est obligatoire.")]
    [StringLength(80, MinimumLength = 2)]
    public string Nom { get; set; } = string.Empty;

    [StringLength(260)]
    public string? Description { get; set; }

    [StringLength(40)]
    public string Icone { get; set; } = "box";

    [Range(1, 99)]
    public int OrdreAffichage { get; set; } = 1;
}

/// <summary>
/// Formulaire CRUD Code Promo (Admin).
/// </summary>
public class PromoFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le code est obligatoire.")]
    [StringLength(32, MinimumLength = 3)]
    public string Code { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    [Range(1, 80, ErrorMessage = "La remise doit être comprise entre 1 % et 80 %.")]
    public int PourcentageRemise { get; set; } = 10;

    [Range(0, 100000)]
    public decimal MontantMinimum { get; set; }

    public bool EstActif { get; set; } = true;

    public DateTime? DateExpiration { get; set; }
}
