namespace EcomStore.Services;

/// <summary>
/// Représente le résultat standardisé d'une opération métier.
/// </summary>
public record ServiceResult(bool Success, string? Message = null)
{
    public static ServiceResult Ok(string? message = null) => new(true, message);
    public static ServiceResult Fail(string message) => new(false, message);
}

/// <summary>
/// Représente le résultat standardisé d'une opération métier retournant une valeur.
/// </summary>
public record ServiceResult<T>(bool Success, T? Data = default, string? Message = null)
{
    public static ServiceResult<T> Ok(T data, string? message = null) => new(true, data, message);
    public static ServiceResult<T> Fail(string message) => new(false, default, message);
}
