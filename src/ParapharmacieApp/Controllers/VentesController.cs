using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;
using ParapharmacieApp.Services;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Controllers;

[Authorize]
public class VentesController : Controller
{
    private readonly ParapharmacieDbContext _context;
    private readonly IVenteService _venteService;
    private readonly IPdfInvoiceService _pdfService;

    public VentesController(
        ParapharmacieDbContext context,
        IVenteService venteService,
        IPdfInvoiceService pdfService)
    {
        _context = context;
        _venteService = venteService;
        _pdfService = pdfService;
    }

    [Authorize(Roles = "Vendeur,Gerant")]
    public async Task<IActionResult> Index(string? statut, DateOnly? dateDebut, DateOnly? dateFin)
    {
        var query = _context.Ventes
            .Include(v => v.Client)
            .Include(v => v.Vendeur)
            .Include(v => v.Facture)
            .Include(v => v.LignesVente)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(statut))
        {
            query = query.Where(v => v.Statut == statut);
        }

        if (dateDebut.HasValue)
        {
            var debut = dateDebut.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(v => v.DateVente >= debut);
        }

        if (dateFin.HasValue)
        {
            var fin = dateFin.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(v => v.DateVente <= fin);
        }

        ViewBag.Statut = statut;
        ViewBag.DateDebut = dateDebut?.ToString("yyyy-MM-dd");
        ViewBag.DateFin = dateFin?.ToString("yyyy-MM-dd");

        var ventes = await query.OrderByDescending(v => v.DateVente).ToListAsync();
        return View(ventes);
    }

    [Authorize(Roles = "Vendeur,Gerant")]
    public async Task<IActionResult> Details(int id)
    {
        var vente = await _context.Ventes
            .Include(v => v.Client)
            .Include(v => v.Vendeur)
            .Include(v => v.Facture)
            .Include(v => v.LignesVente)
                .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vente == null) return NotFound();
        return View(vente);
    }

    [Authorize(Roles = "Vendeur,Gerant")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateCreateViewBagAsync();
        return View(new VenteCreateViewModel());
    }

    [Authorize(Roles = "Vendeur,Gerant")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VenteCreateViewModel model)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var vendeurId))
        {
            return Challenge();
        }

        var (success, error, vente) = await _venteService.EnregistrerVenteAsync(model, vendeurId);
        if (!success || vente == null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Impossible d'enregistrer la vente.");
            await PopulateCreateViewBagAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = $"Vente #{vente.Id} enregistrée et facture {vente.Facture?.NumeroFacture} générée.";
        return RedirectToAction(nameof(Details), new { id = vente.Id });
    }

    [Authorize(Roles = "Vendeur,Gerant")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Annuler(int id)
    {
        var (success, error) = await _venteService.AnnulerOuRetournerVenteAsync(id, StatutVente.Annulee);
        if (success)
            TempData["SuccessMessage"] = "Vente annulée : le stock a été réintégré et l'avoir est disponible en PDF.";
        else
            TempData["ErrorMessage"] = error;

        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Vendeur,Gerant")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Retourner(int id)
    {
        var (success, error) = await _venteService.AnnulerOuRetournerVenteAsync(id, StatutVente.Retournee);
        if (success)
            TempData["SuccessMessage"] = "Retour enregistré : le stock a été réintégré et l'avoir est disponible en PDF.";
        else
            TempData["ErrorMessage"] = error;

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> FacturePdf(int id)
    {
        var vente = await _context.Ventes
            .Include(v => v.Client)
            .Include(v => v.Vendeur)
            .Include(v => v.Facture)
            .Include(v => v.LignesVente)
                .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vente == null || vente.Facture == null)
        {
            return NotFound();
        }

        // Un client interne ne peut télécharger que ses propres factures
        if (User.IsInRole("ClientInterne"))
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var clientId) || vente.ClientId != clientId)
            {
                return Forbid();
            }
        }

        vente.Facture.Vente = vente;
        var bytes = vente.Facture.GenererPdfBytes(_pdfService.GenererFacturePdf);
        return File(bytes, "application/pdf", $"{vente.Facture.NumeroFacture}.pdf");
    }

    private async Task PopulateCreateViewBagAsync()
    {
        ViewBag.Clients = await _context.ClientsInternes
            .Where(c => c.EstActif)
            .OrderBy(c => c.Nom)
            .ToListAsync();

        ViewBag.Produits = await _context.Produits
            .Include(p => p.Categorie)
            .Where(p => p.QuantiteStock > 0)
            .OrderBy(p => p.Nom)
            .ToListAsync();
    }
}
