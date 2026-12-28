using EcomStore.Data;
using EcomStore.Models;
using EcomStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Services;

/// <summary>
/// Contrat du service des avis et notations clients.
/// </summary>
public interface IReviewService
{
    Task<ServiceResult<Avis>> AddOrUpdateReviewAsync(int userId, ReviewFormViewModel model);
    Task<List<Avis>> GetAllReviewsAsync();
    Task<ServiceResult> DeleteReviewAsync(int reviewId);
}

public class ReviewService(AppDbContext context) : IReviewService
{
    private readonly AppDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<ServiceResult<Avis>> AddOrUpdateReviewAsync(int userId, ReviewFormViewModel model)
    {
        var productExists = await _context.Produits.AsNoTracking().AnyAsync(p => p.Id == model.ProduitId);
        if (!productExists)
        {
            return ServiceResult<Avis>.Fail("Produit introuvable.");
        }

        var existing = await _context.Avis
            .FirstOrDefaultAsync(a => a.ProduitId == model.ProduitId && a.UtilisateurId == userId);

        if (existing is not null)
        {
            existing.Note = Math.Clamp(model.Note, 1, 5);
            existing.Titre = model.Titre.Trim();
            existing.Commentaire = model.Commentaire.Trim();
            existing.DateCreation = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return ServiceResult<Avis>.Ok(existing, "Votre avis a été mis à jour.");
        }

        var avis = new Avis
        {
            ProduitId = model.ProduitId,
            UtilisateurId = userId,
            Note = Math.Clamp(model.Note, 1, 5),
            Titre = model.Titre.Trim(),
            Commentaire = model.Commentaire.Trim(),
            DateCreation = DateTime.UtcNow
        };

        _context.Avis.Add(avis);
        await _context.SaveChangesAsync();
        return ServiceResult<Avis>.Ok(avis, "Merci ! Votre avis a été publié.");
    }

    public Task<List<Avis>> GetAllReviewsAsync() =>
        _context.Avis
            .AsNoTracking()
            .Include(a => a.Produit)
            .Include(a => a.Utilisateur)
            .OrderByDescending(a => a.DateCreation)
            .ToListAsync();

    public async Task<ServiceResult> DeleteReviewAsync(int reviewId)
    {
        var avis = await _context.Avis.FindAsync(reviewId);
        if (avis is null)
        {
            return ServiceResult.Fail("Avis introuvable.");
        }

        _context.Avis.Remove(avis);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Avis supprimé.");
    }
}
