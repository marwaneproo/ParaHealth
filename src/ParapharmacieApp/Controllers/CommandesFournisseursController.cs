using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;
using ParapharmacieApp.Services;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Controllers;

[Authorize(Roles = "Vendeur,Gerant")]
public class CommandesFournisseursController : Controller
{
    private readonly ParapharmacieDbContext _context;
    private readonly ICommandeFournisseurService _commandeService;

    public CommandesFournisseursController(
        ParapharmacieDbContext context,
        ICommandeFournisseurService commandeService)
    {
        _context = context;
        _commandeService = commandeService;
    }

    public async Task<IActionResult> Index(string? statut)
    {
        var query = _context.CommandesFournisseurs
            .Include(c => c.Fournisseur)
            .Include(c => c.Gerant)
            .Include(c => c.LignesCommande)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(statut))
        {
            query = query.Where(c => c.Statut == statut);
        }

        ViewBag.Statut = statut;
        var commandes = await query.OrderByDescending(c => c.DateCommande).ThenByDescending(c => c.Id).ToListAsync();
        return View(commandes);
    }

    public async Task<IActionResult> Details(int id)
    {
        var commande = await _context.CommandesFournisseurs
            .Include(c => c.Fournisseur)
            .Include(c => c.Gerant)
            .Include(c => c.LignesCommande)
                .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (commande == null) return NotFound();
        return View(commande);
    }

    [Authorize(Roles = "Gerant")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateCreateViewBagAsync();
        return View(new CommandeCreateViewModel());
    }

    [Authorize(Roles = "Gerant")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CommandeCreateViewModel model)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var gerantId))
        {
            return Challenge();
        }

        var (success, error, commande) = await _commandeService.CreerCommandeAsync(model, gerantId);
        if (!success || commande == null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Erreur lors de la création de la commande.");
            await PopulateCreateViewBagAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = $"Commande fournisseur {commande.Reference} créée avec succès.";
        return RedirectToAction(nameof(Details), new { id = commande.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Receptionner(int id)
    {
        var commande = await _context.CommandesFournisseurs
            .Include(c => c.Fournisseur)
            .Include(c => c.LignesCommande)
                .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (commande == null) return NotFound();
        if (commande.Statut is StatutCommandeFournisseur.Recue or StatutCommandeFournisseur.Annulee)
        {
            TempData["ErrorMessage"] = "Cette commande ne peut plus être réceptionnée.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var vm = new CommandeReceptionViewModel
        {
            CommandeId = commande.Id,
            Reference = commande.Reference,
            FournisseurNom = commande.Fournisseur?.Nom ?? "-",
            Lignes = commande.LignesCommande.Select(l => new LigneReceptionItemViewModel
            {
                LigneId = l.Id,
                ProduitNom = l.Produit?.Nom ?? "-",
                ProduitReference = l.Produit?.Reference ?? "-",
                QuantiteCommandee = l.QuantiteCommandee,
                QuantiteDejaRecue = l.QuantiteRecue,
                QuantiteARecevoir = Math.Max(0, l.QuantiteCommandee - l.QuantiteRecue)
            }).ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Receptionner(CommandeReceptionViewModel model)
    {
        var (success, error) = await _commandeService.ReceptionnerCommandeAsync(model);
        if (!success)
        {
            TempData["ErrorMessage"] = error;
            return RedirectToAction(nameof(Receptionner), new { id = model.CommandeId });
        }

        TempData["SuccessMessage"] = "Réception enregistrée et niveaux de stock mis à jour automatiquement.";
        return RedirectToAction(nameof(Details), new { id = model.CommandeId });
    }

    [Authorize(Roles = "Gerant")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Annuler(int id)
    {
        var commande = await _context.CommandesFournisseurs.FindAsync(id);
        if (commande == null) return NotFound();

        if (commande.Statut == StatutCommandeFournisseur.Recue)
        {
            TempData["ErrorMessage"] = "Impossible d'annuler une commande déjà entièrement réceptionnée.";
            return RedirectToAction(nameof(Details), new { id });
        }

        commande.Statut = StatutCommandeFournisseur.Annulee;
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Commande {commande.Reference} annulée.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateCreateViewBagAsync()
    {
        ViewBag.Fournisseurs = await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync();
        ViewBag.Produits = await _context.Produits.OrderBy(p => p.Nom).ToListAsync();
    }
}
