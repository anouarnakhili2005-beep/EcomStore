using System.Security.Claims;
using EcomStore.Models;
using EcomStore.Services;
using EcomStore.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcomStore.Controllers;

/// <summary>
/// Espace client complet : Profil, changement de mot de passe, suivi des commandes et liste de favoris (Wishlist).
/// </summary>
[Authorize]
public class AccountController(
    IAuthService authService,
    IOrderService orderService,
    IWishlistService wishlistService) : Controller
{
    private readonly IAuthService _authService = authService ?? throw new ArgumentNullException(nameof(authService));
    private readonly IOrderService _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    private readonly IWishlistService _wishlistService = wishlistService ?? throw new ArgumentNullException(nameof(wishlistService));

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userId = GetUserId();
        var user = await _authService.GetByIdAsync(userId);
        if (user is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var orders = await _orderService.GetUserOrdersAsync(userId);
        var wishlistCount = await _wishlistService.GetUserWishlistCountAsync(userId);

        var model = new ProfileViewModel
        {
            Nom = user.Nom,
            Email = user.Email,
            Telephone = user.Telephone,
            AdresseParDefaut = user.AdresseParDefaut,
            VilleParDefaut = string.IsNullOrWhiteSpace(user.VilleParDefaut) ? "Casablanca" : user.VilleParDefaut,
            DateCreation = user.DateCreation,
            OrdersCount = orders.Count,
            WishlistCount = wishlistCount,
            TotalSpent = orders.Where(c => c.Statut != OrderStatuses.Annulee).Sum(c => c.Total)
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        var userId = GetUserId();
        var user = await _authService.GetByIdAsync(userId);
        if (user is null) return RedirectToAction("Login", "Auth");

        if (!ModelState.IsValid)
        {
            model.Email = user.Email;
            model.DateCreation = user.DateCreation;
            return View(model);
        }

        var result = await _authService.UpdateProfileAsync(userId, model);
        if (result.Success && result.Data is not null)
        {
            await RefreshAuthCookieNameAsync(result.Data);
            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Profile));
        }

        TempData["Error"] = result.Message ?? "Impossible de mettre à jour le profil.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Vérifiez les champs du mot de passe.";
            return RedirectToAction(nameof(Profile));
        }

        var result = await _authService.ChangePasswordAsync(GetUserId(), model.MotDePasseActuel, model.NouveauMotDePasse);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public async Task<IActionResult> Orders(string? status = null)
    {
        var orders = await _orderService.GetUserOrdersAsync(GetUserId(), status);
        return View(new AccountOrdersViewModel
        {
            Commandes = orders,
            StatusFilter = status
        });
    }

    [HttpPost]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var result = await _orderService.CancelOrderByClientAsync(id, GetUserId());
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Orders));
    }

    [HttpGet]
    public async Task<IActionResult> Wishlist()
    {
        var produits = await _wishlistService.GetUserWishlistProductsAsync(GetUserId());
        return View(new WishlistViewModel { Produits = produits });
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> ToggleWishlist(int produitId)
    {
        var isAjax = string.Equals(Request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase) ||
                     Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);

        if (User.Identity?.IsAuthenticated != true)
        {
            if (isAjax)
            {
                return Json(new
                {
                    success = false,
                    requiresAuth = true,
                    loginUrl = Url.Action("Login", "Auth"),
                    message = "Connectez-vous pour enregistrer des favoris."
                });
            }

            TempData["Error"] = "Connectez-vous pour gérer vos favoris.";
            return RedirectToAction("Login", "Auth");
        }

        var result = await _wishlistService.ToggleAsync(GetUserId(), produitId);
        if (isAjax)
        {
            return Json(new
            {
                success = result.Success,
                isFavorite = result.Data?.IsFavorite ?? false,
                count = result.Data?.Count ?? 0,
                message = result.Message
            });
        }

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Wishlist));
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task RefreshAuthCookieNameAsync(Utilisateur user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Nom),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true, IssuedUtc = DateTimeOffset.UtcNow });
    }
}
