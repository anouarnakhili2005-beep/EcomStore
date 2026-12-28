using EcomStore.Data;
using EcomStore.Models;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Services;

/// <summary>
/// Résultat d'un basculement de favori pour réponse AJAX.
/// </summary>
public record WishlistToggleResult(bool IsFavorite, int Count, string Message);

/// <summary>
/// Contrat du service de gestion des favoris (Wishlist).
/// </summary>
public interface IWishlistService
{
    Task<HashSet<int>> GetUserWishlistProductIdsAsync(int userId);
    Task<int> GetUserWishlistCountAsync(int userId);
    Task<List<Produit>> GetUserWishlistProductsAsync(int userId);
    Task<ServiceResult<WishlistToggleResult>> ToggleAsync(int userId, int produitId);
}

public class WishlistService(AppDbContext context) : IWishlistService
{
    private readonly AppDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<HashSet<int>> GetUserWishlistProductIdsAsync(int userId)
    {
        var ids = await _context.Favoris
            .AsNoTracking()
            .Where(f => f.UtilisateurId == userId)
            .Select(f => f.ProduitId)
            .ToListAsync();
        return ids.ToHashSet();
    }

    public Task<int> GetUserWishlistCountAsync(int userId) =>
        _context.Favoris.AsNoTracking().CountAsync(f => f.UtilisateurId == userId);

    public Task<List<Produit>> GetUserWishlistProductsAsync(int userId) =>
        _context.Favoris
            .AsNoTracking()
            .Where(f => f.UtilisateurId == userId)
            .OrderByDescending(f => f.DateAjout)
            .Include(f => f.Produit!)
            .ThenInclude(p => p.Categorie)
            .Include(f => f.Produit!)
            .ThenInclude(p => p.Avis)
            .Select(f => f.Produit!)
            .ToListAsync();

    public async Task<ServiceResult<WishlistToggleResult>> ToggleAsync(int userId, int produitId)
    {
        var productExists = await _context.Produits.AsNoTracking().AnyAsync(p => p.Id == produitId);
        if (!productExists)
        {
            return ServiceResult<WishlistToggleResult>.Fail("Produit introuvable.");
        }

        var existing = await _context.Favoris
            .FirstOrDefaultAsync(f => f.UtilisateurId == userId && f.ProduitId == produitId);

        bool isFav;
        string message;
        if (existing is not null)
        {
            _context.Favoris.Remove(existing);
            isFav = false;
            message = "Retiré de vos favoris.";
        }
        else
        {
            _context.Favoris.Add(new Favori
            {
                UtilisateurId = userId,
                ProduitId = produitId,
                DateAjout = DateTime.UtcNow
            });
            isFav = true;
            message = "Ajouté à vos favoris.";
        }

        await _context.SaveChangesAsync();
        var count = await GetUserWishlistCountAsync(userId);
        return ServiceResult<WishlistToggleResult>.Ok(new WishlistToggleResult(isFav, count, message), message);
    }
}
