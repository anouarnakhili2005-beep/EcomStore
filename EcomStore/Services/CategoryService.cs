using System.Text;
using System.Text.RegularExpressions;
using EcomStore.Data;
using EcomStore.Models;
using EcomStore.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Services;

/// <summary>
/// Contrat du service de gestion des catégories du catalogue.
/// </summary>
public interface ICategoryService
{
    Task<List<CategoryCardVm>> GetCategoryCardsAsync();
    Task<List<Categorie>> GetAllAsync();
    Task<ServiceResult<Categorie>> CreateAsync(CategoryFormViewModel model);
    Task<ServiceResult<Categorie>> UpdateAsync(CategoryFormViewModel model);
    Task<ServiceResult> DeleteAsync(int id);
}

public class CategoryService(AppDbContext context) : ICategoryService
{
    private readonly AppDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public Task<List<CategoryCardVm>> GetCategoryCardsAsync() =>
        _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.OrdreAffichage)
            .ThenBy(c => c.Nom)
            .Select(c => new CategoryCardVm
            {
                Id = c.Id,
                Nom = c.Nom,
                Slug = c.Slug,
                Description = c.Description,
                Icone = c.Icone,
                ProductCount = c.Produits.Count
            })
            .ToListAsync();

    public Task<List<Categorie>> GetAllAsync() =>
        _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.OrdreAffichage)
            .ThenBy(c => c.Nom)
            .ToListAsync();

    public async Task<ServiceResult<Categorie>> CreateAsync(CategoryFormViewModel model)
    {
        var nom = model.Nom.Trim();
        var slug = GenerateSlug(nom);

        var exists = await _context.Categories.AsNoTracking()
            .AnyAsync(c => c.Nom.ToLower() == nom.ToLower() || c.Slug == slug);
        if (exists)
        {
            return ServiceResult<Categorie>.Fail("Une catégorie portant ce nom existe déjà.");
        }

        var cat = new Categorie
        {
            Nom = nom,
            Slug = slug,
            Description = (model.Description ?? string.Empty).Trim(),
            Icone = string.IsNullOrWhiteSpace(model.Icone) ? "box" : model.Icone.Trim(),
            OrdreAffichage = model.OrdreAffichage
        };

        _context.Categories.Add(cat);
        await _context.SaveChangesAsync();
        return ServiceResult<Categorie>.Ok(cat, $"Catégorie « {cat.Nom} » créée.");
    }

    public async Task<ServiceResult<Categorie>> UpdateAsync(CategoryFormViewModel model)
    {
        var cat = await _context.Categories.FindAsync(model.Id);
        if (cat is null)
        {
            return ServiceResult<Categorie>.Fail("Catégorie introuvable.");
        }

        var nom = model.Nom.Trim();
        var slug = GenerateSlug(nom);

        var conflict = await _context.Categories.AsNoTracking()
            .AnyAsync(c => c.Id != model.Id && (c.Nom.ToLower() == nom.ToLower() || c.Slug == slug));
        if (conflict)
        {
            return ServiceResult<Categorie>.Fail("Une autre catégorie utilise déjà ce nom.");
        }

        cat.Nom = nom;
        cat.Slug = slug;
        cat.Description = (model.Description ?? string.Empty).Trim();
        cat.Icone = string.IsNullOrWhiteSpace(model.Icone) ? "box" : model.Icone.Trim();
        cat.OrdreAffichage = model.OrdreAffichage;

        await _context.SaveChangesAsync();
        return ServiceResult<Categorie>.Ok(cat, $"Catégorie « {cat.Nom} » mise à jour.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var cat = await _context.Categories.FindAsync(id);
        if (cat is null)
        {
            return ServiceResult.Fail("Catégorie introuvable.");
        }

        var hasProducts = await _context.Produits.AsNoTracking().AnyAsync(p => p.CategorieId == id);
        if (hasProducts)
        {
            return ServiceResult.Fail("Impossible de supprimer cette catégorie car des produits y sont rattachés.");
        }

        _context.Categories.Remove(cat);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok($"Catégorie « {cat.Nom} » supprimée.");
    }

    public static string GenerateSlug(string input)
    {
        var normalized = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in normalized)
        {
            var cat = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch);
            if (cat != System.Globalization.UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }
        var clean = Regex.Replace(sb.ToString(), @"[^a-z0-9]+", "-").Trim('-');
        return string.IsNullOrEmpty(clean) ? "categorie" : clean;
    }
}
