using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;

namespace ParapharmacieApp.Controllers;

[Authorize(Roles = "Vendeur,Gerant")]
public class ProduitsController : Controller
{
    private readonly ParapharmacieDbContext _context;

    public ProduitsController(ParapharmacieDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? recherche, int? categorieId, string? filtre)
    {
        var query = _context.Produits
            .Include(p => p.Categorie)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var term = recherche.Trim().ToLower();
            query = query.Where(p =>
                p.Nom.ToLower().Contains(term) ||
                p.Reference.ToLower().Contains(term) ||
                (p.NumeroLot != null && p.NumeroLot.ToLower().Contains(term)) ||
                p.CodeBarre.ToLower().Contains(term));
        }

        if (categorieId.HasValue)
        {
            query = query.Where(p => p.CategorieId == categorieId.Value);
        }

        if (filtre == "alerte")
        {
            query = query.Where(p => p.QuantiteStock <= p.SeuilAlerte);
        }
        else if (filtre == "rupture")
        {
            query = query.Where(p => p.QuantiteStock == 0);
        }
        else if (filtre == "peremption")
        {
            var limit = DateOnly.FromDateTime(DateTime.Today.AddDays(30));
            query = query.Where(p => p.DateExpiration <= limit);
        }

        ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.Libelle).ToListAsync(), "Id", "Libelle", categorieId);
        ViewBag.Recherche = recherche;
        ViewBag.Filtre = filtre;

        var produits = await query.OrderBy(p => p.Nom).ToListAsync();
        return View(produits);
    }

    public async Task<IActionResult> Alertes()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var limit = today.AddDays(30);

        var tous = await _context.Produits
            .Include(p => p.Categorie)
            .ToListAsync();

        ViewBag.ProduitsRuptureOuSeuil = tous.Where(p => p.EstEnRupture()).OrderBy(p => p.QuantiteStock).ToList();
        ViewBag.ProduitsPeremption = tous.Where(p => p.DateExpiration <= limit).OrderBy(p => p.DateExpiration).ToList();
        return View();
    }

    public async Task<IActionResult> Details(int id)
    {
        var produit = await _context.Produits
            .Include(p => p.Categorie)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (produit == null) return NotFound();
        return View(produit);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.CategorieId = new SelectList(await _context.Categories.OrderBy(c => c.Libelle).ToListAsync(), "Id", "Libelle");
        return View(new Produit());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Produit produit)
    {
        if (await _context.Produits.AnyAsync(p => p.Reference == produit.Reference.Trim()))
        {
            ModelState.AddModelError(nameof(produit.Reference), "Cette référence existe déjà.");
        }

        if (produit.PrixVente < produit.PrixAchat)
        {
            ModelState.AddModelError(nameof(produit.PrixVente), "Le prix de vente ne peut pas être inférieur au prix d'achat.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.CategorieId = new SelectList(await _context.Categories.OrderBy(c => c.Libelle).ToListAsync(), "Id", "Libelle", produit.CategorieId);
            return View(produit);
        }

        produit.Reference = produit.Reference.Trim();
        _context.Produits.Add(produit);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Produit « {produit.Nom} » ajouté avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit == null) return NotFound();
        ViewBag.CategorieId = new SelectList(await _context.Categories.OrderBy(c => c.Libelle).ToListAsync(), "Id", "Libelle", produit.CategorieId);
        return View(produit);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Produit produit)
    {
        if (id != produit.Id) return BadRequest();

        if (await _context.Produits.AnyAsync(p => p.Reference == produit.Reference.Trim() && p.Id != id))
        {
            ModelState.AddModelError(nameof(produit.Reference), "Cette référence est déjà utilisée par un autre produit.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.CategorieId = new SelectList(await _context.Categories.OrderBy(c => c.Libelle).ToListAsync(), "Id", "Libelle", produit.CategorieId);
            return View(produit);
        }

        _context.Update(produit);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Produit « {produit.Nom} » mis à jour.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AjusterStock(int id, int delta)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit == null) return NotFound();

        try
        {
            produit.AjusterStock(delta);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Stock de « {produit.Nom} » ajusté ({produit.QuantiteStock} unités).";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var produit = await _context.Produits
            .Include(p => p.LignesVente)
            .Include(p => p.LignesCommandeFournisseur)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (produit == null) return NotFound();

        if (produit.LignesVente.Any() || produit.LignesCommandeFournisseur.Any())
        {
            TempData["ErrorMessage"] = "Impossible de supprimer ce produit car il est lié à des ventes ou des commandes fournisseurs.";
            return RedirectToAction(nameof(Index));
        }

        _context.Produits.Remove(produit);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Produit supprimé.";
        return RedirectToAction(nameof(Index));
    }
}
