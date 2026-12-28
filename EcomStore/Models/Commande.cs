using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcomStore.Models;

/// <summary>
/// Statuts officiels du cycle de vie d'une commande.
/// </summary>
public static class OrderStatuses
{
    public const string EnAttente = "En attente";
    public const string Validee = "Validée";
    public const string Expediee = "Expédiée";
    public const string Livree = "Livrée";
    public const string Annulee = "Annulée";

    public static readonly string[] All =
    [
        EnAttente,
        Validee,
        Expediee,
        Livree,
        Annulee
    ];

    public static bool IsValid(string? statut) =>
        !string.IsNullOrWhiteSpace(statut) && All.Contains(statut, StringComparer.Ordinal);
}

/// <summary>
/// Représente une commande complète avec sous-total, remise promo, frais de livraison et suivi.
/// </summary>
public class Commande
{
    public const decimal SeuilLivraisonGratuite = 1000m;
    public const decimal FraisLivraisonStandard = 49m;

    public int Id { get; set; }

    [Required]
    [StringLength(32)]
    public string Reference { get; set; } = string.Empty;

    public DateTime DateCommande { get; set; } = DateTime.UtcNow;

    public DateTime? DateMiseAJour { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SousTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Remise { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal FraisLivraison { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    [StringLength(32)]
    public string? CodePromoUtilise { get; set; }

    public int? CodePromoId { get; set; }
    public CodePromo? CodePromo { get; set; }

    [Required]
    [StringLength(30)]
    public string Statut { get; set; } = OrderStatuses.EnAttente;

    [StringLength(250)]
    public string AdresseLivraison { get; set; } = string.Empty;

    [StringLength(80)]
    public string Ville { get; set; } = string.Empty;

    [StringLength(30)]
    public string Telephone { get; set; } = string.Empty;

    [StringLength(60)]
    public string ModePaiement { get; set; } = "Paiement à la livraison";

    [StringLength(400)]
    public string? NotesClient { get; set; }

    public int UtilisateurId { get; set; }
    public Utilisateur? Utilisateur { get; set; }

    public List<LigneCommande> Lignes { get; set; } = new();
}
