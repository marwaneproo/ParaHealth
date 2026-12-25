using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Controllers;

public class AccountController : Controller
{
    private readonly ParapharmacieDbContext _context;
    private readonly IPasswordHasher<Utilisateur> _passwordHasher;

    public AccountController(ParapharmacieDbContext context, IPasswordHasher<Utilisateur> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        var utilisateur = await _context.Utilisateurs
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email);

        if (utilisateur == null || !utilisateur.SeConnecter())
        {
            ModelState.AddModelError(string.Empty, "Identifiants invalides ou compte désactivé.");
            return View(model);
        }

        var verification = _passwordHasher.VerifyHashedPassword(utilisateur, utilisateur.MotDePasseHash, model.MotDePasse);
        if (verification == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Identifiants invalides ou compte désactivé.");
            return View(model);
        }

        var role = utilisateur switch
        {
            Gerant => "Gerant",
            Vendeur => "Vendeur",
            ClientInterne => "ClientInterne",
            _ => "Utilisateur"
        };

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
            new(ClaimTypes.Name, utilisateur.NomComplet),
            new(ClaimTypes.Email, utilisateur.Email),
            new(ClaimTypes.Role, role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var properties = new AuthenticationProperties
        {
            IsPersistent = model.SeSouvenirDeMoi,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            properties);

        TempData["SuccessMessage"] = $"Bienvenue, {utilisateur.Prenom} !";

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return role == "ClientInterne"
            ? RedirectToAction("Index", "EspaceClient")
            : RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        return View(new RegisterClientViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterClientViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        if (await _context.Utilisateurs.AnyAsync(u => u.Email.ToLower() == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Cette adresse e-mail est déjà utilisée.");
            return View(model);
        }

        var client = new ClientInterne
        {
            Nom = model.Nom.Trim(),
            Prenom = model.Prenom.Trim(),
            Email = model.Email.Trim(),
            Telephone = model.Telephone.Trim(),
            Adresse = model.Adresse.Trim(),
            PointsFidelite = 0,
            DateInscription = DateOnly.FromDateTime(DateTime.Today),
            EstActif = true
        };
        client.MotDePasseHash = _passwordHasher.HashPassword(client, model.MotDePasse);

        _context.ClientsInternes.Add(client);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Votre compte client a été créé avec succès. Vous pouvez maintenant vous connecter.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["SuccessMessage"] = "Vous avez été déconnecté.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
