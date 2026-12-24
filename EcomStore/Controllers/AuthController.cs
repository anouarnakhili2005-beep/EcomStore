using EcomStore.Data;
using EcomStore.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EcomStore.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string motDePasse)
        {
            var hash = DbInitializer.HashPassword(motDePasse ?? "");
            var user = _context.Utilisateurs.FirstOrDefault(u => u.Email == email && u.MotDePasseHash == hash);

            if (user == null)
            {
                ViewBag.Error = "Email ou mot de passe incorrect.";
                return View();
            }

            await ConnecterUtilisateur(user);

            if (user.Role == "Admin")
                return RedirectToAction("Index", "Admin");

            return RedirectToAction("Index", "Shop");
        }

        [HttpPost]
        public async Task<IActionResult> Register(string nom, string email, string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(motDePasse))
            {
                ViewBag.Error = "Veuillez remplir tous les champs.";
                return View("Login");
            }

            if (_context.Utilisateurs.Any(u => u.Email == email))
            {
                ViewBag.Error = "Cet email est déjà utilisé.";
                return View("Login");
            }

            var nouvelUtilisateur = new Utilisateur
            {
                Nom = nom,
                Email = email,
                MotDePasseHash = DbInitializer.HashPassword(motDePasse),
                Role = "Client"
            };

            _context.Utilisateurs.Add(nouvelUtilisateur);
            await _context.SaveChangesAsync();

            await ConnecterUtilisateur(nouvelUtilisateur);
            return RedirectToAction("Index", "Shop");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Shop");
        }

        private async Task ConnecterUtilisateur(Utilisateur user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Nom),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }
    }
}