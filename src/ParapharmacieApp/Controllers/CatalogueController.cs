using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;

namespace ParapharmacieApp.Controllers;

public class CatalogueController : Controller
{
    private readonly ParapharmacieDbContext _context;

    public CatalogueController(ParapharmacieDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? recherche, int? categorieId, bool enStockSeulement = false)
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
                p.Description.ToLower().Contains(term));
        }

        if (categorieId.HasValue)
        {
            query = query.Where(p => p.CategorieId == categorieId.Value);
        }

        if (enStockSeulement)
        {
            query = query.Where(p => p.QuantiteStock > 0);
        }

        ViewBag.Categories = await _context.Categories.OrderBy(c => c.Libelle).ToListAsync();
        ViewBag.Recherche = recherche;
        ViewBag.CategorieId = categorieId;
        ViewBag.EnStockSeulement = enStockSeulement;

        var produits = await query.OrderBy(p => p.Nom).ToListAsync();
        return View(produits);
    }

    public async Task<IActionResult> Details(int id)
    {
        var produit = await _context.Produits
            .Include(p => p.Categorie)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (produit == null)
        {
            return NotFound();
        }

        return View(produit);
    }
}
