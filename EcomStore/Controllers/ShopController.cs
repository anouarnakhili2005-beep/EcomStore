using System.Security.Claims;
using EcomStore.Models;
using EcomStore.Services;
using EcomStore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcomStore.Controllers;

/// <summary>
/// Contrôleur principal de la boutique : accueil vitrine, catalogue filtré/paginé, fiches produits, avis, panier AJAX, checkout promo et factures.
/// </summary>
public class ShopController(
    IProductService productService,
    ICartService cartService,
    IOrderService orderService,
    IReviewService reviewService,
    IPromoService promoService,
    IAuthService authService) : Controller
{
    private readonly IProductService _productService = productService ?? throw new ArgumentNullException(nameof(productService));
    private readonly ICartService _cartService = cartService ?? throw new ArgumentNullException(nameof(cartService));
    private readonly IOrderService _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    private readonly IReviewService _reviewService = reviewService ?? throw new ArgumentNullException(nameof(reviewService));
    private readonly IPromoService _promoService = promoService ?? throw new ArgumentNullException(nameof(promoService));
    private readonly IAuthService _authService = authService ?? throw new ArgumentNullException(nameof(authService));

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserIdOrNull();
        var cart = await _cartService.GetCartSummaryAsync();
        var bannerPromo = await _promoService.GetFeaturedBannerPromoAsync();
        var model = await _productService.GetHomeDataAsync(userId, cart, bannerPromo);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Catalog(
        string? search = null,
        string? categorie = null,
        string? marque = null,
        decimal? prixMin = null,
        decimal? prixMax = null,
        bool enStock = false,
        bool enPromo = false,
        string? sort = "recent",
        int page = 1)
    {
        var userId = GetCurrentUserIdOrNull();
        var cart = await _cartService.GetCartSummaryAsync();
        var model = await _productService.GetCatalogAsync(
            search, categorie, marque, prixMin, prixMax, enStock, enPromo, sort, page, userId, cart);

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = GetCurrentUserIdOrNull();
        var model = await _productService.GetProductDetailsAsync(id, userId);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> SearchSuggest(string? q = null)
    {
        var items = await _productService.SearchSuggestionsAsync(q);
        return Json(new { items });
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AjouterAvis(ReviewFormViewModel model)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Veuillez remplir correctement votre avis.";
            return RedirectToAction(nameof(Details), new { id = model.ProduitId });
        }

        var result = await _reviewService.AddOrUpdateReviewAsync(userId, model);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = model.ProduitId });
    }

    [HttpGet]
    public async Task<IActionResult> Cart()
    {
        var cart = await _cartService.GetCartSummaryAsync();
        return View(cart);
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var cart = await _cartService.GetCartSummaryAsync();
        return Json(new { success = true, cart });
    }

    [HttpPost]
    public async Task<IActionResult> AjouterAuPanier(int produitId, int quantite = 1)
    {
        var result = await _cartService.AddItemAsync(produitId, quantite);

        if (IsAjaxRequest())
        {
            return Json(new { success = result.Success, message = result.Message, cart = result.Data });
        }

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        var referer = Request.Headers.Referer.ToString();
        if (!string.IsNullOrWhiteSpace(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var uri) && Url.IsLocalUrl(uri.PathAndQuery))
        {
            return LocalRedirect(uri.PathAndQuery);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> BuyNow(int produitId, int quantite = 1)
    {
        var result = await _cartService.AddItemAsync(produitId, quantite);
        if (!result.Success)
        {
            TempData["Error"] = result.Message;
            return RedirectToAction(nameof(Details), new { id = produitId });
        }

        return RedirectToAction(nameof(Checkout));
    }

    [HttpPost]
    public async Task<IActionResult> ModifierQuantite(int produitId, int delta)
    {
        var result = await _cartService.UpdateQuantityAsync(produitId, delta);

        if (IsAjaxRequest())
        {
            return Json(new { success = result.Success, message = result.Message, cart = result.Data });
        }

        if (!result.Success && !string.IsNullOrEmpty(result.Message))
        {
            TempData["Error"] = result.Message;
        }
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    public async Task<IActionResult> RetirerDuPanier(int produitId)
    {
        var result = await _cartService.RemoveItemAsync(produitId);

        if (IsAjaxRequest())
        {
            return Json(new { success = result.Success, message = result.Message, cart = result.Data });
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    public async Task<IActionResult> AppliquerCodePromo(string? code)
    {
        var cart = await _cartService.GetCartSummaryAsync();
        if (cart.Items.Count == 0)
        {
            return Json(new { valid = false, message = "Votre panier est vide." });
        }

        var eval = await _promoService.EvaluateAsync(code, cart.TotalAmount);
        var net = Math.Max(0m, cart.TotalAmount - eval.DiscountAmount);
        var shipping = net >= Commande.SeuilLivraisonGratuite ? 0m : Commande.FraisLivraisonStandard;

        return Json(new
        {
            valid = eval.IsValid,
            message = eval.Message,
            code = eval.Promo?.Code ?? string.Empty,
            discountAmount = eval.DiscountAmount,
            shippingFee = shipping,
            finalTotal = net + shipping
        });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = await _cartService.GetCartSummaryAsync();
        if (cart.Items.Count == 0)
        {
            TempData["Error"] = "Votre panier est vide. Ajoutez des articles avant de commander.";
            return RedirectToAction(nameof(Catalog));
        }

        var model = new CheckoutViewModel
        {
            Panier = cart
        };

        if (TryGetCurrentUserId(out var userId))
        {
            var user = await _authService.GetByIdAsync(userId);
            if (user is not null)
            {
                model.AdresseLivraison = user.AdresseParDefaut;
                model.Ville = string.IsNullOrWhiteSpace(user.VilleParDefaut) ? "Casablanca" : user.VilleParDefaut;
                model.Telephone = user.Telephone;
            }
        }

        return View(model);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = await _cartService.GetCartSummaryAsync();
        model.Panier = cart;

        if (cart.Items.Count == 0)
        {
            TempData["Error"] = "Votre panier est vide.";
            return RedirectToAction(nameof(Catalog));
        }

        if (!string.IsNullOrWhiteSpace(model.CodePromo))
        {
            var eval = await _promoService.EvaluateAsync(model.CodePromo, cart.TotalAmount);
            if (eval.IsValid)
            {
                model.RemiseEstimee = eval.DiscountAmount;
                model.PromoMessage = eval.Message;
            }
            else
            {
                ModelState.AddModelError(nameof(model.CodePromo), eval.Message);
            }
        }

        if (!CheckoutViewModel.ModesPaiement.Contains(model.ModePaiement, StringComparer.Ordinal))
        {
            ModelState.AddModelError(nameof(model.ModePaiement), "Mode de paiement non reconnu.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!TryGetCurrentUserId(out var userId))
        {
            return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(Checkout)) });
        }

        var result = await _orderService.CreateOrderFromCartAsync(userId, model);
        if (!result.Success || result.Data is null)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Impossible de finaliser votre commande.");
            model.Panier = await _cartService.GetCartSummaryAsync();
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(OrderConfirmation), new { id = result.Data.Id });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> OrderConfirmation(int id)
    {
        var commande = await _orderService.GetOrderByIdAsync(id);
        if (commande is null)
        {
            return NotFound();
        }

        // Protection anti-IDOR (OWASP A01)
        if (!TryGetCurrentUserId(out var userId) || (commande.UtilisateurId != userId && !User.IsInRole("Admin")))
        {
            return RedirectToAction("AccessDenied", "Auth");
        }

        return View(new OrderConfirmationViewModel
        {
            Commande = commande,
            IsAdminView = User.IsInRole("Admin") && commande.UtilisateurId != userId
        });
    }

    private bool IsAjaxRequest() =>
        string.Equals(Request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase) ||
        Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);

    private bool TryGetCurrentUserId(out int userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out userId);
    }

    private int? GetCurrentUserIdOrNull() =>
        TryGetCurrentUserId(out var id) ? id : null;
}
