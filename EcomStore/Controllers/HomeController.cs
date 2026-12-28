using System.Diagnostics;
using EcomStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcomStore.Controllers;

/// <summary>
/// Redirige la racine Home vers la boutique et gère la page d'erreur globale.
/// </summary>
public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Shop");

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
