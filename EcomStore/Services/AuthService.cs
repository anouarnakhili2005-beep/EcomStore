using System.Security.Cryptography;
using System.Text;
using EcomStore.Data;
using EcomStore.Models;
using EcomStore.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Services;

/// <summary>
/// Contrat du service d'authentification et de gestion du profil utilisateur.
/// </summary>
public interface IAuthService
{
    Task<ServiceResult<Utilisateur>> AuthenticateAsync(string email, string password);
    Task<ServiceResult<Utilisateur>> RegisterClientAsync(string nom, string email, string password);
    Task<Utilisateur?> GetByIdAsync(int userId);
    Task<ServiceResult<Utilisateur>> UpdateProfileAsync(int userId, ProfileViewModel model);
    Task<ServiceResult> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    string HashPassword(Utilisateur user, string password);
}

public class AuthService(AppDbContext context, ILogger<AuthService> logger) : IAuthService
{
    private readonly AppDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ILogger<AuthService> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly PasswordHasher<Utilisateur> _passwordHasher = new();

    public string HashPassword(Utilisateur user, string password)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        return _passwordHasher.HashPassword(user, password);
    }

    public Task<Utilisateur?> GetByIdAsync(int userId) =>
        _context.Utilisateurs.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);

    public async Task<ServiceResult<Utilisateur>> AuthenticateAsync(string email, string password)
    {
        var normalizedEmail = NormalizeEmail(email);
        if (string.IsNullOrEmpty(normalizedEmail) || string.IsNullOrEmpty(password))
        {
            return ServiceResult<Utilisateur>.Fail("Email ou mot de passe incorrect.");
        }

        var user = await _context.Utilisateurs
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

        if (user is null)
        {
            return ServiceResult<Utilisateur>.Fail("Email ou mot de passe incorrect.");
        }

        var (verified, needsRehash) = VerifyPassword(user, password);
        if (!verified)
        {
            _logger.LogWarning("Échec de connexion pour l'email {Email}.", normalizedEmail);
            return ServiceResult<Utilisateur>.Fail("Email ou mot de passe incorrect.");
        }

        if (needsRehash)
        {
            user.MotDePasseHash = _passwordHasher.HashPassword(user, password);
            await _context.SaveChangesAsync();
        }

        return ServiceResult<Utilisateur>.Ok(user);
    }

    public async Task<ServiceResult<Utilisateur>> RegisterClientAsync(string nom, string email, string password)
    {
        var cleanNom = nom?.Trim() ?? string.Empty;
        var normalizedEmail = NormalizeEmail(email);

        if (cleanNom.Length < 2)
        {
            return ServiceResult<Utilisateur>.Fail("Le nom complet doit contenir au moins 2 caractères.");
        }

        if (string.IsNullOrEmpty(normalizedEmail) || !normalizedEmail.Contains('@'))
        {
            return ServiceResult<Utilisateur>.Fail("Veuillez fournir une adresse email valide.");
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
        {
            return ServiceResult<Utilisateur>.Fail("Le mot de passe doit contenir au moins 6 caractères.");
        }

        var exists = await _context.Utilisateurs
            .AsNoTracking()
            .AnyAsync(u => u.Email.ToLower() == normalizedEmail);

        if (exists)
        {
            return ServiceResult<Utilisateur>.Fail("Cette adresse email est déjà associée à un compte.");
        }

        var newUser = new Utilisateur
        {
            Nom = cleanNom,
            Email = normalizedEmail,
            Role = "Client",
            DateCreation = DateTime.UtcNow
        };
        newUser.MotDePasseHash = _passwordHasher.HashPassword(newUser, password);

        _context.Utilisateurs.Add(newUser);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Nouveau compte client créé : {UserId} ({Email}).", newUser.Id, newUser.Email);
        return ServiceResult<Utilisateur>.Ok(newUser, "Compte créé avec succès.");
    }

    public async Task<ServiceResult<Utilisateur>> UpdateProfileAsync(int userId, ProfileViewModel model)
    {
        var user = await _context.Utilisateurs.FindAsync(userId);
        if (user is null)
        {
            return ServiceResult<Utilisateur>.Fail("Utilisateur introuvable.");
        }

        user.Nom = model.Nom.Trim();
        user.Telephone = (model.Telephone ?? string.Empty).Trim();
        user.AdresseParDefaut = (model.AdresseParDefaut ?? string.Empty).Trim();
        user.VilleParDefaut = string.IsNullOrWhiteSpace(model.VilleParDefaut) ? "Casablanca" : model.VilleParDefaut.Trim();

        await _context.SaveChangesAsync();
        return ServiceResult<Utilisateur>.Ok(user, "Votre profil a été mis à jour.");
    }

    public async Task<ServiceResult> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _context.Utilisateurs.FindAsync(userId);
        if (user is null)
        {
            return ServiceResult.Fail("Utilisateur introuvable.");
        }

        var (verified, _) = VerifyPassword(user, currentPassword);
        if (!verified)
        {
            return ServiceResult.Fail("Le mot de passe actuel est incorrect.");
        }

        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
        {
            return ServiceResult.Fail("Le nouveau mot de passe doit contenir au moins 6 caractères.");
        }

        user.MotDePasseHash = _passwordHasher.HashPassword(user, newPassword);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok("Mot de passe modifié avec succès.");
    }

    private (bool Verified, bool NeedsRehash) VerifyPassword(Utilisateur user, string password)
    {
        try
        {
            var result = _passwordHasher.VerifyHashedPassword(user, user.MotDePasseHash, password);
            if (result == PasswordVerificationResult.Success)
            {
                return (true, false);
            }
            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                return (true, true);
            }
        }
        catch (FormatException)
        {
            // Legacy SHA-256 hash fallback
        }

        return VerifyLegacySha256(password, user.MotDePasseHash)
            ? (true, true)
            : (false, false);
    }

    private static string NormalizeEmail(string? email) =>
        (email ?? string.Empty).Trim().ToLowerInvariant();

    private static bool VerifyLegacySha256(string password, string storedHash)
    {
        var computed = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computed),
            Encoding.UTF8.GetBytes(storedHash));
    }
}
