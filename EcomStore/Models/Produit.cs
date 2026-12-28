using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcomStore.Models;

/// <summary>
/// Représente un produit complet avec marque, SKU, spécifications, galerie, promo et avis clients.
/// </summary>
public class Produit
{
    public int Id { get; set; }

    [Required]
    [StringLength(40)]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom du produit est obligatoire.")]
    [StringLength(160, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 160 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [StringLength(180)]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "La marque est obligatoire.")]
    [StringLength(80)]
    public string Marque { get; set; } = "TechStore";

    [StringLength(1500, ErrorMessage = "La description ne peut pas dépasser 1500 caractères.")]
    public string Description { get; set; } = string.Empty;

    /// <summary>Spécifications techniques au format "Clé: Valeur", une par ligne.</summary>
    [StringLength(2500)]
    public string Specifications { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prix est obligatoire.")]
    [Range(1, 1000000, ErrorMessage = "Le prix doit être compris entre 1 et 1 000 000 DH.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Prix { get; set; }

    [Range(1, 1000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal? PrixAncien { get; set; }

    [Required(ErrorMessage = "Le stock est obligatoire.")]
    [Range(0, 10000, ErrorMessage = "Le stock doit être compris entre 0 et 10 000.")]
    public int Stock { get; set; }

    public int CategorieId { get; set; }
    public Categorie? Categorie { get; set; }

    [StringLength(500)]
    public string ImageUrl { get; set; } = "/images/placeholder-product.svg";

    /// <summary>URLs d'images secondaires séparées par des points-virgules.</summary>
    [StringLength(1500)]
    public string ImageGalerie { get; set; } = string.Empty;

    public bool EstEnVedette { get; set; }

    [Range(0, 60)]
    public int GarantieMois { get; set; } = 12;

    public DateTime DateAjout { get; set; } = DateTime.UtcNow;

    public List<Avis> Avis { get; set; } = new();

    [NotMapped]
    public bool EstEnPromo => PrixAncien.HasValue && PrixAncien.Value > Prix;

    [NotMapped]
    public int PourcentageRemise =>
        EstEnPromo ? (int)Math.Round((1m - (Prix / PrixAncien!.Value)) * 100m) : 0;

    [NotMapped]
    public decimal Economie => EstEnPromo ? PrixAncien!.Value - Prix : 0m;

    [NotMapped]
    public double NoteMoyenne =>
        Avis.Count > 0 ? Math.Round(Avis.Average(a => a.Note), 1) : 0d;

    [NotMapped]
    public int NombreAvis => Avis.Count;

    [NotMapped]
    public List<string> ToutesImages
    {
        get
        {
            var list = new List<string>();
            if (!string.IsNullOrWhiteSpace(ImageUrl))
            {
                list.Add(ImageUrl);
            }
            if (!string.IsNullOrWhiteSpace(ImageGalerie))
            {
                var extras = ImageGalerie.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var url in extras)
                {
                    if (!list.Contains(url, StringComparer.OrdinalIgnoreCase))
                    {
                        list.Add(url);
                    }
                }
            }
            if (list.Count == 0)
            {
                list.Add("/images/placeholder-product.svg");
            }
            return list;
        }
    }

    [NotMapped]
    public List<(string Cle, string Valeur)> SpecsList
    {
        get
        {
            var result = new List<(string, string)>();
            if (string.IsNullOrWhiteSpace(Specifications))
            {
                return result;
            }

            var lines = Specifications.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var line in lines)
            {
                var idx = line.IndexOf(':');
                if (idx > 0 && idx < line.Length - 1)
                {
                    result.Add((line[..idx].Trim(), line[(idx + 1)..].Trim()));
                }
            }
            return result;
        }
    }
}
