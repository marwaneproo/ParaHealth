using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;

namespace ParapharmacieApp.Controllers;

[Authorize(Roles = "Vendeur,Gerant")]
public class ClientsController : Controller
{
    private readonly ParapharmacieDbContext _context;
    private readonly IPasswordHasher<Utilisateur> _passwordHasher;

    public ClientsController(ParapharmacieDbContext context, IPasswordHasher<Utilisateur> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<IActionResult> Index(string? recherche)
    {
        var query = _context.ClientsInternes
            .Include(c => c.Ventes)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var term = recherche.Trim().ToLower();
            query = query.Where(c =>
                c.Nom.ToLower().Contains(term) ||
                c.Prenom.ToLower().Contains(term) ||
                c.Email.ToLower().Contains(term) ||
                c.Telephone.Contains(term));
        }

        ViewBag.Recherche = recherche;
        var clients = await query.OrderBy(c => c.Nom).ToListAsync();
        return View(clients);
    }

    public async Task<IActionResult> Details(int id)
    {
        var client = await _context.ClientsInternes
            .Include(c => c.Ventes)
                .ThenInclude(v => v.Facture)
            .Include(c => c.Ventes)
                .ThenInclude(v => v.LignesVente)
            .Include(c => c.OffresFidelite)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (client == null) return NotFound();
        return View(client);
    }

    [HttpGet]
    public IActionResult Create() => View(new ClientInterne());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClientInterne client, string? motDePasseInitial)
    {
        // Le hash sera généré côté serveur
        ModelState.Remove(nameof(client.MotDePasseHash));

        if (await _context.Utilisateurs.AnyAsync(u => u.Email.ToLower() == client.Email.Trim().ToLower()))
        {
            ModelState.AddModelError(nameof(client.Email), "Cette adresse e-mail est déjà enregistrée.");
        }

        if (!ModelState.IsValid) return View(client);

        var mdp = string.IsNullOrWhiteSpace(motDePasseInitial) ? "Client@123" : motDePasseInitial;
        client.Email = client.Email.Trim();
        client.DateInscription = DateOnly.FromDateTime(DateTime.Today);
        client.MotDePasseHash = _passwordHasher.HashPassword(client, mdp);

        _context.ClientsInternes.Add(client);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Client « {client.NomComplet} » enregistré.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = await _context.ClientsInternes.FindAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ClientInterne model)
    {
        if (id != model.Id) return BadRequest();
        ModelState.Remove(nameof(model.MotDePasseHash));

        if (await _context.Utilisateurs.AnyAsync(u => u.Email.ToLower() == model.Email.Trim().ToLower() && u.Id != id))
        {
            ModelState.AddModelError(nameof(model.Email), "Cette adresse e-mail est déjà utilisée.");
        }

        if (!ModelState.IsValid) return View(model);

        var client = await _context.ClientsInternes.FindAsync(id);
        if (client == null) return NotFound();

        client.Nom = model.Nom.Trim();
        client.Prenom = model.Prenom.Trim();
        client.Email = model.Email.Trim();
        client.Telephone = model.Telephone.Trim();
        client.Adresse = model.Adresse.Trim();
        client.PointsFidelite = model.PointsFidelite;
        client.EstActif = model.EstActif;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Informations client mises à jour.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrediterPoints(int id, int points)
    {
        var client = await _context.ClientsInternes.FindAsync(id);
        if (client == null) return NotFound();

        client.CrediterPoints(points);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"{points} points ajoutés au compte de {client.NomComplet}.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
