using EcomStore.Data;
using EcomStore.Models;
using EcomStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Services;

/// <summary>
/// Résultat d'évaluation d'un code promotionnel sur un sous-total donné.
/// </summary>
public record PromoEvaluationResult(
    bool IsValid,
    string Message,
    CodePromo? Promo = null,
    decimal DiscountAmount = 0m);

/// <summary>
/// Contrat du service de gestion et validation des codes promotionnels.
/// </summary>
public interface IPromoService
{
    Task<PromoEvaluationResult> EvaluateAsync(string? code, decimal subTotal);
    Task<CodePromo?> GetFeaturedBannerPromoAsync();
    Task<List<CodePromo>> GetAllAsync();
    Task<ServiceResult<CodePromo>> CreateAsync(PromoFormViewModel model);
    Task<ServiceResult> ToggleActiveAsync(int id);
    Task<ServiceResult> DeleteAsync(int id);
}

public class PromoService(AppDbContext context) : IPromoService
{
    private readonly AppDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<PromoEvaluationResult> EvaluateAsync(string? code, decimal subTotal)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return new PromoEvaluationResult(false, "Veuillez saisir un code promo.");
        }

        var normalized = code.Trim().ToUpperInvariant();
        var promo = await _context.CodesPromo
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Code == normalized);

        if (promo is null)
        {
            return new PromoEvaluationResult(false, $"Le code « {normalized} » n'existe pas.");
        }

        if (!promo.EstActif)
        {
            return new PromoEvaluationResult(false, $"Le code « {promo.Code} » est désactivé.");
        }

        if (promo.DateExpiration.HasValue && promo.DateExpiration.Value.Date < DateTime.UtcNow.Date)
        {
            return new PromoEvaluationResult(false, $"Le code « {promo.Code} » a expiré.");
        }

        if (subTotal < promo.MontantMinimum)
        {
            return new PromoEvaluationResult(false,
                $"Montant minimum requis : {promo.MontantMinimum:N2} DH pour appliquer « {promo.Code} ».");
        }

        var discount = Math.Round(subTotal * (promo.PourcentageRemise / 100m), 2, MidpointRounding.AwayFromZero);
        return new PromoEvaluationResult(
            true,
            $"Code « {promo.Code} » appliqué (−{promo.PourcentageRemise} %, soit −{discount:N2} DH).",
            promo,
            discount);
    }

    public Task<CodePromo?> GetFeaturedBannerPromoAsync() =>
        _context.CodesPromo
            .AsNoTracking()
            .Where(p => p.EstActif && (!p.DateExpiration.HasValue || p.DateExpiration.Value >= DateTime.UtcNow.Date))
            .OrderBy(p => p.MontantMinimum)
            .FirstOrDefaultAsync();

    public Task<List<CodePromo>> GetAllAsync() =>
        _context.CodesPromo
            .AsNoTracking()
            .OrderByDescending(p => p.EstActif)
            .ThenBy(p => p.Code)
            .ToListAsync();

    public async Task<ServiceResult<CodePromo>> CreateAsync(PromoFormViewModel model)
    {
        var normalized = model.Code.Trim().ToUpperInvariant();
        if (await _context.CodesPromo.AsNoTracking().AnyAsync(p => p.Code == normalized))
        {
            return ServiceResult<CodePromo>.Fail($"Le code « {normalized} » existe déjà.");
        }

        var promo = new CodePromo
        {
            Code = normalized,
            Description = (model.Description ?? string.Empty).Trim(),
            PourcentageRemise = model.PourcentageRemise,
            MontantMinimum = model.MontantMinimum,
            EstActif = model.EstActif,
            DateExpiration = model.DateExpiration
        };

        _context.CodesPromo.Add(promo);
        await _context.SaveChangesAsync();
        return ServiceResult<CodePromo>.Ok(promo, $"Code promo « {promo.Code} » créé.");
    }

    public async Task<ServiceResult> ToggleActiveAsync(int id)
    {
        var promo = await _context.CodesPromo.FindAsync(id);
        if (promo is null)
        {
            return ServiceResult.Fail("Code promo introuvable.");
        }

        promo.EstActif = !promo.EstActif;
        await _context.SaveChangesAsync();
        return ServiceResult.Ok($"Code « {promo.Code} » {(promo.EstActif ? "activé" : "désactivé")}.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var promo = await _context.CodesPromo.FindAsync(id);
        if (promo is null)
        {
            return ServiceResult.Fail("Code promo introuvable.");
        }

        _context.CodesPromo.Remove(promo);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok($"Code « {promo.Code} » supprimé.");
    }
}
