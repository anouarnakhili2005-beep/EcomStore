using EcomStore.Models;
using EcomStore.Services;
using EcomStore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcomStore.Controllers;

/// <summary>
/// Back-office d'administration multi-pages : Analytiques Chart.js, Produits, Catégories, Commandes + Export CSV, Clients, Codes Promo et Avis.
/// </summary>
[Authorize(Roles = "Admin")]
public class AdminController(
    IProductService productService,
    ICategoryService categoryService,
    IOrderService orderService,
    IPromoService promoService,
    IReviewService reviewService) : Controller
{
    private readonly IProductService _productService = productService ?? throw new ArgumentNullException(nameof(productService));
    private readonly ICategoryService _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
    private readonly IOrderService _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    private readonly IPromoService _promoService = promoService ?? throw new ArgumentNullException(nameof(promoService));
    private readonly IReviewService _reviewService = reviewService ?? throw new ArgumentNullException(nameof(reviewService));

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _orderService.GetAdminOverviewAsync();
        ViewData["NbEnAttente"] = model.NbEnAttente;
        return View(model);
    }

    // =========================================================================
    // PRODUITS
    // =========================================================================

    [HttpGet]
    public async Task<IActionResult> Products(
        string? search = null,
        int? categorieId = null,
        string? stockFilter = null,
        bool promoOnly = false)
    {
        await PopulatePendingOrdersBadgeAsync();
        var model = new AdminProductsViewModel
        {
            Produits = await _productService.GetAdminProductsAsync(search, categorieId, stockFilter, promoOnly),
            Categories = await _categoryService.GetAllAsync(),
            Search = search?.Trim(),
            CategorieId = categorieId,
            StockFilter = stockFilter,
            PromoOnly = promoOnly
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> AjouterProduit(ProductFormViewModel model, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ExtractFirstError("Données produit invalides.");
            return RedirectToAction(nameof(Products));
        }

        var result = await _productService.CreateAsync(model, imageFile);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    public async Task<IActionResult> ModifierProduit(ProductFormViewModel model, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ExtractFirstError("Données produit invalides.");
            return RedirectToAction(nameof(Products));
        }

        var result = await _productService.UpdateAsync(model, imageFile);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    public async Task<IActionResult> SupprimerProduit(int id)
    {
        var result = await _productService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Products));
    }

    // =========================================================================
    // CATÉGORIES
    // =========================================================================

    [HttpGet]
    public async Task<IActionResult> Categories()
    {
        await PopulatePendingOrdersBadgeAsync();
        var cards = await _categoryService.GetCategoryCardsAsync();
        return View(new AdminCategoriesViewModel { Categories = cards });
    }

    [HttpPost]
    public async Task<IActionResult> AjouterCategorie(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ExtractFirstError("Nom de catégorie invalide.");
            return RedirectToAction(nameof(Categories));
        }

        var result = await _categoryService.CreateAsync(model);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    public async Task<IActionResult> ModifierCategorie(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ExtractFirstError("Données catégorie invalides.");
            return RedirectToAction(nameof(Categories));
        }

        var result = await _categoryService.UpdateAsync(model);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    public async Task<IActionResult> SupprimerCategorie(int id)
    {
        var result = await _categoryService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Categories));
    }

    // =========================================================================
    // COMMANDES & EXPORT CSV
    // =========================================================================

    [HttpGet]
    public async Task<IActionResult> Orders(string? status = null, string? search = null)
    {
        var all = await _orderService.GetAllOrdersAsync();
        var filtered = await _orderService.GetAllOrdersAsync(status, search);
        var pending = all.Count(c => c.Statut == OrderStatuses.EnAttente);
        ViewData["NbEnAttente"] = pending;

        return View(new AdminOrdersViewModel
        {
            Commandes = filtered,
            StatusFilter = status,
            Search = search?.Trim(),
            NbEnAttente = pending
        });
    }

    [HttpPost]
    public async Task<IActionResult> ChangerStatut(int commandeId, string statut, string? statusFilter = null, string? search = null)
    {
        var result = await _orderService.UpdateStatusAsync(commandeId, statut);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Orders), new { status = statusFilter, search });
    }

    [HttpGet]
    public async Task<IActionResult> ExportOrdersCsv(string? status = null)
    {
        var bytes = await _orderService.ExportOrdersCsvAsync(status);
        var fileName = $"kova-commandes-{DateTime.Now:yyyyMMdd-HHmm}.csv";
        return File(bytes, "text/csv; charset=utf-8", fileName);
    }

    // =========================================================================
    // CLIENTS
    // =========================================================================

    [HttpGet]
    public async Task<IActionResult> Customers(string? search = null)
    {
        await PopulatePendingOrdersBadgeAsync();
        var clients = await _orderService.GetCustomerSummariesAsync(search);
        return View(new AdminCustomersViewModel
        {
            Clients = clients,
            Search = search?.Trim()
        });
    }

    // =========================================================================
    // CODES PROMO
    // =========================================================================

    [HttpGet]
    public async Task<IActionResult> Promos()
    {
        await PopulatePendingOrdersBadgeAsync();
        var promos = await _promoService.GetAllAsync();
        return View(new AdminPromosViewModel { Promos = promos });
    }

    [HttpPost]
    public async Task<IActionResult> AjouterPromo(PromoFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ExtractFirstError("Données code promo invalides.");
            return RedirectToAction(nameof(Promos));
        }

        var result = await _promoService.CreateAsync(model);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Promos));
    }

    [HttpPost]
    public async Task<IActionResult> TogglePromo(int id)
    {
        var result = await _promoService.ToggleActiveAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Promos));
    }

    [HttpPost]
    public async Task<IActionResult> SupprimerPromo(int id)
    {
        var result = await _promoService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Promos));
    }

    // =========================================================================
    // AVIS CLIENTS
    // =========================================================================

    [HttpGet]
    public async Task<IActionResult> Reviews()
    {
        await PopulatePendingOrdersBadgeAsync();
        var avis = await _reviewService.GetAllReviewsAsync();
        return View(new AdminReviewsViewModel { Avis = avis });
    }

    [HttpPost]
    public async Task<IActionResult> SupprimerAvis(int id)
    {
        var result = await _reviewService.DeleteReviewAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Reviews));
    }

    private async Task PopulatePendingOrdersBadgeAsync()
    {
        var orders = await _orderService.GetAllOrdersAsync(OrderStatuses.EnAttente);
        ViewData["NbEnAttente"] = orders.Count;
    }

    private string ExtractFirstError(string fallback) =>
        ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m)) ?? fallback;
}
