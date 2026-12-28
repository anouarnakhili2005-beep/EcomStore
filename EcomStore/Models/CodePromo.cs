using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcomStore.Models;

/// <summary>
/// Code promotionnel applicable au panier / checkout.
/// </summary>
public class CodePromo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le code promo est obligatoire.")]
    [StringLength(32, MinimumLength = 3)]
    public string Code { get; set; } = string.Empty;

    [StringLength(200)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 80, ErrorMessage = "La remise doit être comprise entre 1 % et 80 %.")]
    public int PourcentageRemise { get; set; }

    [Range(0, 100000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal MontantMinimum { get; set; }

    public bool EstActif { get; set; } = true;

    public DateTime? DateExpiration { get; set; }

    public int NombreUtilisations { get; set; }

    [NotMapped]
    public bool EstValideMaintenant =>
        EstActif && (!DateExpiration.HasValue || DateExpiration.Value.Date >= DateTime.UtcNow.Date);
}
