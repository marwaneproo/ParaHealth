using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Controllers;

public class HomeController : Controller
{
    private readonly ParapharmacieDbContext _context;

    public HomeController(ParapharmacieDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToAction("Index", "Catalogue");
        }

        if (User.IsInRole("ClientInterne"))
        {
            return RedirectToAction("Index", "EspaceClient");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var limitPeremption = today.AddDays(30);
        var debutMois = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        var ventesValidees = await _context.Ventes
            .Include(v => v.Client)
            .Include(v => v.Vendeur)
            .Include(v => v.Facture)
            .Where(v => v.Statut == StatutVente.Validee)
            .OrderByDescending(v => v.DateVente)
            .ToListAsync();

        var produits = await _context.Produits
            .Include(p => p.Categorie)
            .ToListAsync();

        var topProduits = await _context.LignesVente
            .Include(l => l.Produit)
            .Include(l => l.Vente)
            .Where(l => l.Vente != null && l.Vente.Statut == StatutVente.Validee)
            .GroupBy(l => l.Produit != null ? l.Produit.Nom : "Produit")
            .Select(g => new TopProduitStat
            {
                NomProduit = g.Key,
                QuantiteVendue = g.Sum(x => x.Quantite),
                ChiffreAffaires = g.Sum(x => x.Quantite * x.PrixUnitaire * (1m - x.RemisePourcentage / 100m))
            })
            .OrderByDescending(x => x.QuantiteVendue)
            .Take(5)
            .ToListAsync();

        var vm = new DashboardViewModel
        {
            ChiffreAffairesTotal = ventesValidees.Sum(v => v.MontantTotal),
            ChiffreAffairesMois = ventesValidees.Where(v => v.DateVente >= debutMois).Sum(v => v.MontantTotal),
            NombreVentesValidees = ventesValidees.Count,
            NombreProduits = produits.Count,
            ProduitsAlerte = produits.Where(p => p.EstEnRupture()).OrderBy(p => p.QuantiteStock).Take(6).ToList(),
            NombreProduitsAlerte = produits.Count(p => p.EstEnRupture()),
            ProduitsProchePeremption = produits.Where(p => p.DateExpiration <= limitPeremption).OrderBy(p => p.DateExpiration).Take(6).ToList(),
            NombreProduitsProchePeremption = produits.Count(p => p.DateExpiration <= limitPeremption),
            NombreClients = await _context.ClientsInternes.CountAsync(),
            NombreCommandesEnAttente = await _context.CommandesFournisseurs.CountAsync(c => c.Statut == StatutCommandeFournisseur.EnAttente || c.Statut == StatutCommandeFournisseur.Partielle),
            VentesRecentes = ventesValidees.Take(6).ToList(),
            TopProduits = topProduits
        };

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
