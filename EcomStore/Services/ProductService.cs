using EcomStore.Data;
using EcomStore.Models;
using EcomStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Services;

/// <summary>
/// Contrat du service catalogue, fiches produits, filtres avancés et CRUD Admin.
/// </summary>
public interface IProductService
{
    Task<ShopHomeViewModel> GetHomeDataAsync(int? userId, CartSummaryDto cart, CodePromo? bannerPromo);
    Task<CatalogViewModel> GetCatalogAsync(
        string? search,
        string? categorieSlug,
        string? marque,
        decimal? prixMin,
        decimal? prixMax,
        bool enStockSeulement,
        bool enPromoSeulement,
        string? sort,
        int page,
        int? userId,
        CartSummaryDto cart);
    Task<ProductDetailsViewModel?> GetProductDetailsAsync(int id, int? userId);
    Task<List<object>> SearchSuggestionsAsync(string? query);
    Task<List<Produit>> GetAdminProductsAsync(string? search, int? categorieId, string? stockFilter, bool promoOnly);
    Task<ServiceResult<Produit>> CreateAsync(ProductFormViewModel model, IFormFile? imageFile);
    Task<ServiceResult<Produit>> UpdateAsync(ProductFormViewModel model, IFormFile? imageFile);
    Task<ServiceResult> DeleteAsync(int id);
}

public class ProductService(
    AppDbContext context,
    ICategoryService categoryService,
    IWishlistService wishlistService,
    IImageService imageService,
    ILogger<ProductService> logger) : IProductService
{
    private readonly AppDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ICategoryService _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
    private readonly IWishlistService _wishlistService = wishlistService ?? throw new ArgumentNullException(nameof(wishlistService));
    private readonly IImageService _imageService = imageService ?? throw new ArgumentNullException(nameof(imageService));
    private readonly ILogger<ProductService> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<ShopHomeViewModel> GetHomeDataAsync(int? userId, CartSummaryDto cart, CodePromo? bannerPromo)
    {
        var allProducts = await _context.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Avis)
            .OrderByDescending(p => p.DateAjout)
            .ToListAsync();

        var categories = await _categoryService.GetCategoryCardsAsync();
        var wishlistIds = userId.HasValue
            ? await _wishlistService.GetUserWishlistProductIdsAsync(userId.Value)
            : new HashSet<int>();

        var heroProduct = allProducts
            .Where(p => p.EstEnVedette && p.Stock > 0)
            .OrderByDescending(p => p.Prix)
            .FirstOrDefault() ?? allProducts.FirstOrDefault();

        var promos = allProducts
            .Where(p => p.EstEnPromo && p.Stock > 0)
            .OrderByDescending(p => p.PourcentageRemise)
            .Take(4)
            .ToList();

        var featured = allProducts
            .Where(p => p.EstEnVedette)
            .OrderByDescending(p => p.NoteMoyenne)
            .Take(8)
            .ToList();

        var newArrivals = allProducts
            .OrderByDescending(p => p.DateAjout)
            .Take(4)
            .ToList();

        return new ShopHomeViewModel
        {
            HeroProduit = heroProduct,
            Categories = categories,
            PromoProduits = promos,
            FeaturedProduits = featured,
            NewArrivals = newArrivals,
            WishlistIds = wishlistIds,
            Panier = cart,
            TotalProduits = allProducts.Count,
            PromoBanniere = bannerPromo
        };
    }

    public async Task<CatalogViewModel> GetCatalogAsync(
        string? search,
        string? categorieSlug,
        string? marque,
        decimal? prixMin,
        decimal? prixMax,
        bool enStockSeulement,
        bool enPromoSeulement,
        string? sort,
        int page,
        int? userId,
        CartSummaryDto cart)
    {
        const int pageSize = 9;
        var normalizedSort = sort is "prix_asc" or "prix_desc" or "nom" or "note" or "promo" ? sort : "recent";

        var query = _context.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Avis)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.Nom.Contains(term) ||
                p.Description.Contains(term) ||
                p.Marque.Contains(term) ||
                p.Sku.Contains(term) ||
                (p.Categorie != null && p.Categorie.Nom.Contains(term)));
        }

        string? activeCategorieNom = null;
        if (!string.IsNullOrWhiteSpace(categorieSlug))
        {
            var slug = categorieSlug.Trim().ToLowerInvariant();
            query = query.Where(p => p.Categorie != null && p.Categorie.Slug == slug);
            activeCategorieNom = await _context.Categories
                .AsNoTracking()
                .Where(c => c.Slug == slug)
                .Select(c => c.Nom)
                .FirstOrDefaultAsync();
        }

        if (!string.IsNullOrWhiteSpace(marque))
        {
            var m = marque.Trim();
            query = query.Where(p => p.Marque == m);
        }

        if (prixMin.HasValue && prixMin.Value > 0)
        {
            query = query.Where(p => p.Prix >= prixMin.Value);
        }

        if (prixMax.HasValue && prixMax.Value > 0)
        {
            query = query.Where(p => p.Prix <= prixMax.Value);
        }

        if (enStockSeulement)
        {
            query = query.Where(p => p.Stock > 0);
        }

        if (enPromoSeulement)
        {
            query = query.Where(p => p.PrixAncien != null && p.PrixAncien > p.Prix);
        }

        var list = await query.ToListAsync();

        list = normalizedSort switch
        {
            "prix_asc" => list.OrderBy(p => p.Prix).ThenByDescending(p => p.Id).ToList(),
            "prix_desc" => list.OrderByDescending(p => p.Prix).ThenByDescending(p => p.Id).ToList(),
            "nom" => list.OrderBy(p => p.Nom).ToList(),
            "note" => list.OrderByDescending(p => p.NoteMoyenne).ThenByDescending(p => p.NombreAvis).ToList(),
            "promo" => list.OrderByDescending(p => p.PourcentageRemise).ThenByDescending(p => p.Id).ToList(),
            _ => list.OrderByDescending(p => p.DateAjout).ThenByDescending(p => p.Id).ToList()
        };

        var totalResults = list.Count;
        var totalPages = Math.Max(1, (int)Math.Ceiling((double)totalResults / pageSize));
        var safePage = Math.Clamp(page, 1, totalPages);
        var pagedItems = list.Skip((safePage - 1) * pageSize).Take(pageSize).ToList();

        var categories = await _categoryService.GetCategoryCardsAsync();
        var marques = await _context.Produits
            .AsNoTracking()
            .Select(p => p.Marque)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync();

        var wishlistIds = userId.HasValue
            ? await _wishlistService.GetUserWishlistProductIdsAsync(userId.Value)
            : new HashSet<int>();

        return new CatalogViewModel
        {
            Produits = pagedItems,
            Categories = categories,
            Marques = marques,
            Search = search?.Trim(),
            CategorieSlug = categorieSlug?.Trim(),
            ActiveCategorieNom = activeCategorieNom,
            Marque = marque?.Trim(),
            PrixMin = prixMin,
            PrixMax = prixMax,
            EnStockSeulement = enStockSeulement,
            EnPromoSeulement = enPromoSeulement,
            Sort = normalizedSort,
            Page = safePage,
            PageSize = pageSize,
            TotalResults = totalResults,
            WishlistIds = wishlistIds,
            Panier = cart
        };
    }

    public async Task<ProductDetailsViewModel?> GetProductDetailsAsync(int id, int? userId)
    {
        var produit = await _context.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Avis.OrderByDescending(a => a.DateCreation))
            .ThenInclude(a => a.Utilisateur)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (produit is null)
        {
            return null;
        }

        var similaires = await _context.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Avis)
            .Where(p => p.CategorieId == produit.CategorieId && p.Id != produit.Id)
            .OrderByDescending(p => p.EstEnVedette)
            .ThenByDescending(p => p.DateAjout)
            .Take(4)
            .ToListAsync();

        var wishlistIds = userId.HasValue
            ? await _wishlistService.GetUserWishlistProductIdsAsync(userId.Value)
            : new HashSet<int>();

        var distribution = new Dictionary<int, int>();
        for (var star = 5; star >= 1; star--)
        {
            distribution[star] = produit.Avis.Count(a => a.Note == star);
        }

        var alreadyReviewed = userId.HasValue && produit.Avis.Any(a => a.UtilisateurId == userId.Value);

        return new ProductDetailsViewModel
        {
            Produit = produit,
            ProduitsSimilaires = similaires,
            EstDansFavoris = wishlistIds.Contains(produit.Id),
            UtilisateurADejaCommente = alreadyReviewed,
            NewReview = new ReviewFormViewModel { ProduitId = produit.Id, Note = 5 },
            RatingDistribution = distribution,
            WishlistIds = wishlistIds
        };
    }

    public async Task<List<object>> SearchSuggestionsAsync(string? query)
    {
        var q = (query ?? string.Empty).Trim();
        var dbQuery = _context.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .AsQueryable();

        if (!string.IsNullOrEmpty(q))
        {
            dbQuery = dbQuery.Where(p =>
                p.Nom.Contains(q) ||
                p.Marque.Contains(q) ||
                p.Sku.Contains(q) ||
                (p.Categorie != null && p.Categorie.Nom.Contains(q)));
        }
        else
        {
            dbQuery = dbQuery.Where(p => p.EstEnVedette);
        }

        return await dbQuery
            .OrderByDescending(p => p.EstEnVedette)
            .ThenBy(p => p.Nom)
            .Take(6)
            .Select(p => (object)new
            {
                id = p.Id,
                nom = p.Nom,
                marque = p.Marque,
                categorie = p.Categorie != null ? p.Categorie.Nom : "",
                prix = p.Prix,
                prixAncien = p.PrixAncien,
                imageUrl = p.ImageUrl,
                enStock = p.Stock > 0
            })
            .ToListAsync();
    }

    public async Task<List<Produit>> GetAdminProductsAsync(string? search, int? categorieId, string? stockFilter, bool promoOnly)
    {
        var query = _context.Produits
            .AsNoTracking()
            .Include(p => p.Categorie)
            .Include(p => p.Avis)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Nom.Contains(term) || p.Marque.Contains(term) || p.Sku.Contains(term));
        }

        if (categorieId.HasValue && categorieId.Value > 0)
        {
            query = query.Where(p => p.CategorieId == categorieId.Value);
        }

        if (stockFilter == "low")
        {
            query = query.Where(p => p.Stock > 0 && p.Stock <= 5);
        }
        else if (stockFilter == "out")
        {
            query = query.Where(p => p.Stock == 0);
        }

        if (promoOnly)
        {
            query = query.Where(p => p.PrixAncien != null && p.PrixAncien > p.Prix);
        }

        return await query.OrderByDescending(p => p.Id).ToListAsync();
    }

    public async Task<ServiceResult<Produit>> CreateAsync(ProductFormViewModel model, IFormFile? imageFile)
    {
        if (!await _context.Categories.AsNoTracking().AnyAsync(c => c.Id == model.CategorieId))
        {
            return ServiceResult<Produit>.Fail("Catégorie sélectionnée invalide.");
        }

        if (model.PrixAncien.HasValue && model.PrixAncien.Value <= model.Prix)
        {
            return ServiceResult<Produit>.Fail("L'ancien prix barré doit être strictement supérieur au prix de vente.");
        }

        var uploadResult = await _imageService.SaveUploadedImageAsync(imageFile);
        if (!uploadResult.Success)
        {
            return ServiceResult<Produit>.Fail(uploadResult.Message ?? "Erreur lors du téléversement de l'image.");
        }

        string finalImageUrl;
        if (!string.IsNullOrEmpty(uploadResult.Data))
        {
            finalImageUrl = uploadResult.Data;
        }
        else
        {
            var urlResult = _imageService.ValidateImageUrl(model.ImageUrl);
            if (!urlResult.Success)
            {
                return ServiceResult<Produit>.Fail(urlResult.Message ?? "URL d'image invalide.");
            }
            finalImageUrl = urlResult.Data!;
        }

        var sku = string.IsNullOrWhiteSpace(model.Sku)
            ? $"TS-{Random.Shared.Next(10000, 99999)}"
            : model.Sku.Trim().ToUpperInvariant();

        if (await _context.Produits.AsNoTracking().AnyAsync(p => p.Sku == sku))
        {
            return ServiceResult<Produit>.Fail($"La référence SKU « {sku} » est déjà utilisée.");
        }

        var produit = new Produit
        {
            Sku = sku,
            Nom = model.Nom.Trim(),
            Slug = CategoryService.GenerateSlug(model.Nom),
            Marque = model.Marque.Trim(),
            Description = (model.Description ?? string.Empty).Trim(),
            Specifications = (model.Specifications ?? string.Empty).Trim(),
            Prix = model.Prix,
            PrixAncien = model.PrixAncien,
            Stock = model.Stock,
            CategorieId = model.CategorieId,
            ImageUrl = finalImageUrl,
            ImageGalerie = (model.ImageGalerie ?? string.Empty).Trim(),
            EstEnVedette = model.EstEnVedette,
            GarantieMois = model.GarantieMois,
            DateAjout = DateTime.UtcNow
        };

        _context.Produits.Add(produit);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Produit créé : {Id} ({Sku} - {Nom}).", produit.Id, produit.Sku, produit.Nom);
        return ServiceResult<Produit>.Ok(produit, $"Produit « {produit.Nom} » ajouté au catalogue.");
    }

    public async Task<ServiceResult<Produit>> UpdateAsync(ProductFormViewModel model, IFormFile? imageFile)
    {
        var existing = await _context.Produits.FindAsync(model.Id);
        if (existing is null)
        {
            return ServiceResult<Produit>.Fail("Produit introuvable.");
        }

        if (model.PrixAncien.HasValue && model.PrixAncien.Value <= model.Prix)
        {
            return ServiceResult<Produit>.Fail("L'ancien prix barré doit être strictement supérieur au prix de vente.");
        }

        var uploadResult = await _imageService.SaveUploadedImageAsync(imageFile);
        if (!uploadResult.Success)
        {
            return ServiceResult<Produit>.Fail(uploadResult.Message ?? "Erreur lors du téléversement de l'image.");
        }

        var previousImage = existing.ImageUrl;
        if (!string.IsNullOrEmpty(uploadResult.Data))
        {
            existing.ImageUrl = uploadResult.Data;
            _imageService.DeleteLocalImageIfUnused(previousImage);
        }
        else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            var urlResult = _imageService.ValidateImageUrl(model.ImageUrl);
            if (!urlResult.Success)
            {
                return ServiceResult<Produit>.Fail(urlResult.Message ?? "URL d'image invalide.");
            }
            existing.ImageUrl = urlResult.Data!;
        }

        if (!string.IsNullOrWhiteSpace(model.Sku))
        {
            var newSku = model.Sku.Trim().ToUpperInvariant();
            var conflict = await _context.Produits.AsNoTracking().AnyAsync(p => p.Id != model.Id && p.Sku == newSku);
            if (conflict)
            {
                return ServiceResult<Produit>.Fail($"La référence SKU « {newSku} » est déjà utilisée par un autre produit.");
            }
            existing.Sku = newSku;
        }

        existing.Nom = model.Nom.Trim();
        existing.Slug = CategoryService.GenerateSlug(model.Nom);
        existing.Marque = model.Marque.Trim();
        existing.Description = (model.Description ?? string.Empty).Trim();
        existing.Specifications = (model.Specifications ?? string.Empty).Trim();
        existing.Prix = model.Prix;
        existing.PrixAncien = model.PrixAncien;
        existing.Stock = model.Stock;
        existing.CategorieId = model.CategorieId;
        existing.ImageGalerie = (model.ImageGalerie ?? string.Empty).Trim();
        existing.EstEnVedette = model.EstEnVedette;
        existing.GarantieMois = model.GarantieMois;

        await _context.SaveChangesAsync();
        return ServiceResult<Produit>.Ok(existing, $"Produit « {existing.Nom} » mis à jour.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit is null)
        {
            return ServiceResult.Fail("Produit introuvable.");
        }

        var hasOrderLines = await _context.LignesCommandes.AsNoTracking().AnyAsync(l => l.ProduitId == id);
        if (hasOrderLines)
        {
            return ServiceResult.Fail("Impossible de supprimer ce produit car il figure dans des commandes existantes. Mettez son stock à 0.");
        }

        var imageToDelete = produit.ImageUrl;
        _context.Produits.Remove(produit);
        await _context.SaveChangesAsync();

        _imageService.DeleteLocalImageIfUnused(imageToDelete);
        return ServiceResult.Ok($"Produit « {produit.Nom} » supprimé.");
    }
}
