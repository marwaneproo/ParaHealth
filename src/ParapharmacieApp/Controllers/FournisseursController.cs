using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;

namespace ParapharmacieApp.Controllers;

[Authorize(Roles = "Gerant")]
public class FournisseursController : Controller
{
    private readonly ParapharmacieDbContext _context;

    public FournisseursController(ParapharmacieDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var fournisseurs = await _context.Fournisseurs
            .Include(f => f.Commandes)
            .OrderBy(f => f.Nom)
            .ToListAsync();
        return View(fournisseurs);
    }

    [HttpGet]
    public IActionResult Create() => View(new Fournisseur());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Fournisseur fournisseur)
    {
        if (!ModelState.IsValid) return View(fournisseur);

        _context.Fournisseurs.Add(fournisseur);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Fournisseur « {fournisseur.Nom} » ajouté.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var fournisseur = await _context.Fournisseurs.FindAsync(id);
        if (fournisseur == null) return NotFound();
        return View(fournisseur);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Fournisseur fournisseur)
    {
        if (id != fournisseur.Id) return BadRequest();
        if (!ModelState.IsValid) return View(fournisseur);

        _context.Update(fournisseur);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Fournisseur mis à jour.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var fournisseur = await _context.Fournisseurs
            .Include(f => f.Commandes)
            .FirstOrDefaultAsync(f => f.Id == id);
        if (fournisseur == null) return NotFound();

        if (fournisseur.Commandes.Any())
        {
            TempData["ErrorMessage"] = "Impossible de supprimer un fournisseur ayant des commandes associées.";
            return RedirectToAction(nameof(Index));
        }

        _context.Fournisseurs.Remove(fournisseur);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Fournisseur supprimé.";
        return RedirectToAction(nameof(Index));
    }
}
