using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Controllers;

[Authorize(Roles = "Gerant")]
public class OffresFideliteController : Controller
{
    private readonly ParapharmacieDbContext _context;

    public OffresFideliteController(ParapharmacieDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var offres = await _context.OffresFidelite
            .Include(o => o.Clients)
            .OrderByDescending(o => o.DateFin)
            .ToListAsync();
        return View(offres);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Clients = await _context.ClientsInternes.OrderBy(c => c.Nom).ToListAsync();
        return View(new OffreFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OffreFormViewModel vm)
    {
        if (vm.Offre.DateFin < vm.Offre.DateDebut)
        {
            ModelState.AddModelError("Offre.DateFin", "La date de fin doit être postérieure ou égale à la date de début.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Clients = await _context.ClientsInternes.OrderBy(c => c.Nom).ToListAsync();
            return View(vm);
        }

        if (vm.SelectedClientIds.Any())
        {
            var clients = await _context.ClientsInternes
                .Where(c => vm.SelectedClientIds.Contains(c.Id))
                .ToListAsync();
            foreach (var c in clients) vm.Offre.Clients.Add(c);
        }

        _context.OffresFidelite.Add(vm.Offre);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Offre « {vm.Offre.Titre} » créée.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var offre = await _context.OffresFidelite
            .Include(o => o.Clients)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (offre == null) return NotFound();

        ViewBag.Clients = await _context.ClientsInternes.OrderBy(c => c.Nom).ToListAsync();
        return View(new OffreFormViewModel
        {
            Offre = offre,
            SelectedClientIds = offre.Clients.Select(c => c.Id).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OffreFormViewModel vm)
    {
        if (id != vm.Offre.Id) return BadRequest();
        if (vm.Offre.DateFin < vm.Offre.DateDebut)
        {
            ModelState.AddModelError("Offre.DateFin", "La date de fin doit être postérieure ou égale à la date de début.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Clients = await _context.ClientsInternes.OrderBy(c => c.Nom).ToListAsync();
            return View(vm);
        }

        var offre = await _context.OffresFidelite
            .Include(o => o.Clients)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (offre == null) return NotFound();

        offre.Titre = vm.Offre.Titre;
        offre.Description = vm.Offre.Description;
        offre.PourcentageRemise = vm.Offre.PourcentageRemise;
        offre.PointsRequis = vm.Offre.PointsRequis;
        offre.DateDebut = vm.Offre.DateDebut;
        offre.DateFin = vm.Offre.DateFin;

        offre.Clients.Clear();
        if (vm.SelectedClientIds.Any())
        {
            var clients = await _context.ClientsInternes
                .Where(c => vm.SelectedClientIds.Contains(c.Id))
                .ToListAsync();
            foreach (var c in clients) offre.Clients.Add(c);
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Offre de fidélité mise à jour.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var offre = await _context.OffresFidelite.FindAsync(id);
        if (offre == null) return NotFound();

        _context.OffresFidelite.Remove(offre);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Offre supprimée.";
        return RedirectToAction(nameof(Index));
    }
}
