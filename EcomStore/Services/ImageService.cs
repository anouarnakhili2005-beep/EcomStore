namespace EcomStore.Services;

/// <summary>
/// Contrat du service sécurisé de gestion et validation des images produits.
/// </summary>
public interface IImageService
{
    Task<ServiceResult<string?>> SaveUploadedImageAsync(IFormFile? imageFile);
    ServiceResult<string> ValidateImageUrl(string? imageUrl);
    void DeleteLocalImageIfUnused(string? imageUrl);
}

/// <summary>
/// Valide les extensions, le Content-Type, la taille (5 Mo max) et les octets magiques des images téléversées.
/// </summary>
public class ImageService(IWebHostEnvironment env, ILogger<ImageService> logger) : IImageService
{
    public const string DefaultPlaceholderUrl = "/images/placeholder-product.svg";
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 Mo

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/jpg", "image/png", "image/webp"
    };

    private readonly IWebHostEnvironment _env = env ?? throw new ArgumentNullException(nameof(env));
    private readonly ILogger<ImageService> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<ServiceResult<string?>> SaveUploadedImageAsync(IFormFile? imageFile)
    {
        if (imageFile is null || imageFile.Length == 0)
        {
            return ServiceResult<string?>.Ok(null);
        }

        if (imageFile.Length > MaxFileSizeBytes)
        {
            return ServiceResult<string?>.Fail("L'image dépasse la taille maximale autorisée (5 Mo).");
        }

        var extension = Path.GetExtension(imageFile.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            return ServiceResult<string?>.Fail("Format non autorisé. Utilisez JPG, PNG ou WebP.");
        }

        if (!AllowedContentTypes.Contains(imageFile.ContentType))
        {
            return ServiceResult<string?>.Fail("Type MIME d'image invalide.");
        }

        await using var validationStream = imageFile.OpenReadStream();
        if (!await HasValidImageSignatureAsync(validationStream, extension))
        {
            return ServiceResult<string?>.Fail("Le fichier sélectionné ne correspond pas à une image valide.");
        }

        var imagesDir = Path.Combine(_env.WebRootPath, "images", "uploads");
        Directory.CreateDirectory(imagesDir);

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var filePath = Path.Combine(imagesDir, fileName);

        await using (var targetStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await imageFile.CopyToAsync(targetStream);
        }

        _logger.LogInformation("Image produit enregistrée : {FileName} ({Size} octets).", fileName, imageFile.Length);
        return ServiceResult<string?>.Ok($"/images/uploads/{fileName}");
    }

    public ServiceResult<string> ValidateImageUrl(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return ServiceResult<string>.Ok(DefaultPlaceholderUrl);
        }

        var trimmed = imageUrl.Trim();
        if (trimmed.StartsWith("/images/", StringComparison.OrdinalIgnoreCase) && !trimmed.Contains(".."))
        {
            return ServiceResult<string>.Ok(trimmed);
        }

        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
        {
            return ServiceResult<string>.Ok(trimmed);
        }

        return ServiceResult<string>.Fail("L'URL de l'image doit commencer par https://, http:// ou /images/.");
    }

    public void DeleteLocalImageIfUnused(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) ||
            !imageUrl.StartsWith("/images/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fileName = Path.GetFileName(imageUrl);
        var fullPath = Path.Combine(_env.WebRootPath, "images", "uploads", fileName);
        if (File.Exists(fullPath))
        {
            try
            {
                File.Delete(fullPath);
            }
            catch (IOException ex)
            {
                _logger.LogWarning(ex, "Impossible de supprimer l'ancienne image locale {FilePath}.", fullPath);
            }
        }
    }

    private static async Task<bool> HasValidImageSignatureAsync(Stream stream, string extension)
    {
        var header = new byte[12];
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length));
        if (bytesRead < 4)
        {
            return false;
        }

        return extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => bytesRead >= 8 &&
                      header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                      header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            ".webp" => bytesRead >= 12 &&
                       header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                       header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
            _ => false
        };
    }
}
