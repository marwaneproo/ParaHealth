using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;

namespace ParapharmacieApp.Controllers;

[Authorize(Roles = "Vendeur,Gerant")]
public class CategoriesController : Controller
{
    private readonly ParapharmacieDbContext _context;

    public CategoriesController(ParapharmacieDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories
            .Include(c => c.Produits)
            .OrderBy(c => c.Libelle)
            .ToListAsync();
        return View(categories);
    }

    [HttpGet]
    public IActionResult Create() => View(new Categorie());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Categorie categorie)
    {
        if (await _context.Categories.AnyAsync(c => c.Libelle.ToLower() == categorie.Libelle.Trim().ToLower()))
        {
            ModelState.AddModelError(nameof(categorie.Libelle), "Cette catégorie existe déjà.");
        }

        if (!ModelState.IsValid) return View(categorie);

        categorie.Libelle = categorie.Libelle.Trim();
        _context.Categories.Add(categorie);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Catégorie « {categorie.Libelle} » créée.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var categorie = await _context.Categories.FindAsync(id);
        if (categorie == null) return NotFound();
        return View(categorie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Categorie categorie)
    {
        if (id != categorie.Id) return BadRequest();
        if (await _context.Categories.AnyAsync(c => c.Libelle.ToLower() == categorie.Libelle.Trim().ToLower() && c.Id != id))
        {
            ModelState.AddModelError(nameof(categorie.Libelle), "Ce libellé est déjà utilisé.");
        }

        if (!ModelState.IsValid) return View(categorie);

        _context.Update(categorie);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Catégorie mise à jour.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var categorie = await _context.Categories
            .Include(c => c.Produits)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (categorie == null) return NotFound();

        if (categorie.Produits.Any())
        {
            TempData["ErrorMessage"] = "Impossible de supprimer une catégorie contenant des produits.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(categorie);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Catégorie supprimée.";
        return RedirectToAction(nameof(Index));
    }
}
