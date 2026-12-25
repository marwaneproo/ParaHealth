using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Controllers;

[Authorize(Roles = "Gerant")]
public class VendeursController : Controller
{
    private readonly ParapharmacieDbContext _context;
    private readonly IPasswordHasher<Utilisateur> _passwordHasher;

    public VendeursController(ParapharmacieDbContext context, IPasswordHasher<Utilisateur> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<IActionResult> Index()
    {
        var vendeurs = await _context.Vendeurs
            .Include(v => v.Ventes)
            .OrderBy(v => v.Nom)
            .ToListAsync();
        return View(vendeurs);
    }

    [HttpGet]
    public IActionResult Create() => View(new VendeurCreateViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VendeurCreateViewModel model)
    {
        if (await _context.Utilisateurs.AnyAsync(u => u.Email.ToLower() == model.Email.Trim().ToLower()))
        {
            ModelState.AddModelError(nameof(model.Email), "Cette adresse e-mail est déjà utilisée.");
        }
        if (await _context.Vendeurs.AnyAsync(v => v.Matricule.ToLower() == model.Matricule.Trim().ToLower()))
        {
            ModelState.AddModelError(nameof(model.Matricule), "Ce matricule existe déjà.");
        }

        if (!ModelState.IsValid) return View(model);

        var vendeur = new Vendeur
        {
            Nom = model.Nom.Trim(),
            Prenom = model.Prenom.Trim(),
            Email = model.Email.Trim(),
            Telephone = model.Telephone.Trim(),
            Matricule = model.Matricule.Trim().ToUpperInvariant(),
            DateEmbauche = model.DateEmbauche,
            EstActif = true
        };
        vendeur.MotDePasseHash = _passwordHasher.HashPassword(vendeur, model.MotDePasse);

        _context.Vendeurs.Add(vendeur);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Compte vendeur « {vendeur.NomComplet} » créé.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActif(int id)
    {
        var vendeur = await _context.Vendeurs.FindAsync(id);
        if (vendeur == null) return NotFound();

        if (vendeur is Gerant)
        {
            TempData["ErrorMessage"] = "Impossible de désactiver un compte gérant depuis cette page.";
            return RedirectToAction(nameof(Index));
        }

        vendeur.EstActif = !vendeur.EstActif;
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = vendeur.EstActif
            ? $"Compte de {vendeur.NomComplet} réactivé."
            : $"Compte de {vendeur.NomComplet} désactivé.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Rapports(DateOnly? dateDebut, DateOnly? dateFin)
    {
        var debut = dateDebut ?? DateOnly.FromDateTime(DateTime.Today.AddMonths(-1));
        var fin = dateFin ?? DateOnly.FromDateTime(DateTime.Today);

        var debutDt = debut.ToDateTime(TimeOnly.MinValue);
        var finDt = fin.ToDateTime(TimeOnly.MaxValue);

        var ventes = await _context.Ventes
            .Include(v => v.Client)
            .Include(v => v.Vendeur)
            .Include(v => v.Facture)
            .Include(v => v.LignesVente)
                .ThenInclude(l => l.Produit)
            .Where(v => v.DateVente >= debutDt && v.DateVente <= finDt)
            .OrderByDescending(v => v.DateVente)
            .ToListAsync();

        var validees = ventes.Where(v => v.Statut == StatutVente.Validee).ToList();

        var topProduits = validees
            .SelectMany(v => v.LignesVente)
            .GroupBy(l => l.Produit?.Nom ?? "Produit")
            .Select(g => new TopProduitStat
            {
                NomProduit = g.Key,
                QuantiteVendue = g.Sum(l => l.Quantite),
                ChiffreAffaires = g.Sum(l => l.CalculerSousTotal())
            })
            .OrderByDescending(x => x.ChiffreAffaires)
            .Take(8)
            .ToList();

        var vm = new RapportVentesViewModel
        {
            DateDebut = debut,
            DateFin = fin,
            TotalCA = validees.Sum(v => v.MontantTotal),
            TotalRemises = validees.Sum(v => v.RemiseTotale),
            TotalVentesValidees = validees.Count,
            TotalVentesAnnulees = ventes.Count(v => v.Statut != StatutVente.Validee),
            Ventes = ventes,
            TopProduits = topProduits
        };

        return View(vm);
    }
}
