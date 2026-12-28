using System.Security.Claims;
using EcomStore.Models;
using EcomStore.Services;
using EcomStore.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace EcomStore.Controllers;

/// <summary>
/// Gère l'authentification par cookies (connexion, inscription client, déconnexion POST, accès refusé).
/// </summary>
public class AuthController(IAuthService authService) : Controller
{
    private readonly IAuthService _authService = authService ?? throw new ArgumentNullException(nameof(authService));

    [HttpGet]
    public IActionResult Login(string? returnUrl = null, string? tab = "login")
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectAfterLogin(User.IsInRole("Admin") ? "Admin" : "Client", returnUrl);
        }

        var safeReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        var model = new AuthPageViewModel
        {
            ActiveTab = string.Equals(tab, "register", StringComparison.OrdinalIgnoreCase) ? "register" : "login",
            ReturnUrl = safeReturnUrl,
            Login = new LoginViewModel { ReturnUrl = safeReturnUrl },
            Register = new RegisterViewModel { ReturnUrl = safeReturnUrl }
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Login([Bind(Prefix = "Login")] LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(BuildPageModel(login: model, activeTab: "login", returnUrl: model.ReturnUrl));
        }

        var result = await _authService.AuthenticateAsync(model.Email, model.MotDePasse);
        if (!result.Success || result.Data is null)
        {
            return View(BuildPageModel(
                login: model,
                activeTab: "login",
                error: result.Message ?? "Email ou mot de passe incorrect.",
                returnUrl: model.ReturnUrl));
        }

        await SignInUserAsync(result.Data);
        return RedirectAfterLogin(result.Data.Role, model.ReturnUrl);
    }

    [HttpPost]
    public async Task<IActionResult> Register([Bind(Prefix = "Register")] RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Login", BuildPageModel(register: model, activeTab: "register", returnUrl: model.ReturnUrl));
        }

        var result = await _authService.RegisterClientAsync(model.Nom, model.Email, model.MotDePasse);
        if (!result.Success || result.Data is null)
        {
            return View("Login", BuildPageModel(
                register: model,
                activeTab: "register",
                error: result.Message ?? "Impossible de créer votre compte.",
                returnUrl: model.ReturnUrl));
        }

        await SignInUserAsync(result.Data);
        TempData["Success"] = $"Bienvenue {result.Data.Nom} ! Votre compte a été créé.";
        return RedirectAfterLogin(result.Data.Role, model.ReturnUrl);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Success"] = "Vous avez été déconnecté.";
        return RedirectToAction("Index", "Shop");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    private async Task SignInUserAsync(Utilisateur user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Nom),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var props = new AuthenticationProperties
        {
            IsPersistent = true,
            IssuedUtc = DateTimeOffset.UtcNow
        };

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);
    }

    private IActionResult RedirectAfterLogin(string role, string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)
            ? RedirectToAction("Index", "Admin")
            : RedirectToAction("Index", "Shop");
    }

    private AuthPageViewModel BuildPageModel(
        LoginViewModel? login = null,
        RegisterViewModel? register = null,
        string activeTab = "login",
        string? error = null,
        string? returnUrl = null)
    {
        var safeReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        return new AuthPageViewModel
        {
            Login = login ?? new LoginViewModel { ReturnUrl = safeReturnUrl },
            Register = register ?? new RegisterViewModel { ReturnUrl = safeReturnUrl },
            ActiveTab = activeTab,
            ErrorMessage = error,
            ReturnUrl = safeReturnUrl
        };
    }
}
