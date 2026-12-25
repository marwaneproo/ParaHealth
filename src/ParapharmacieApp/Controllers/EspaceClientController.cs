using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Controllers;

[Authorize(Roles = "ClientInterne")]
public class EspaceClientController : Controller
{
    private readonly ParapharmacieDbContext _context;

    public EspaceClientController(ParapharmacieDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vm = await BuildViewModelAsync();
        if (vm == null) return Challenge();
        return View(vm);
    }

    public async Task<IActionResult> Historique()
    {
        var vm = await BuildViewModelAsync();
        if (vm == null) return Challenge();
        return View(vm);
    }

    public async Task<IActionResult> Fidelite()
    {
        var vm = await BuildViewModelAsync();
        if (vm == null) return Challenge();
        return View(vm);
    }

    private async Task<ClientEspaceViewModel?> BuildViewModelAsync()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var clientId)) return null;

        var client = await _context.ClientsInternes
            .Include(c => c.OffresFidelite)
            .FirstOrDefaultAsync(c => c.Id == clientId);
        if (client == null) return null;

        var historique = await _context.Ventes
            .Include(v => v.Facture)
            .Include(v => v.LignesVente)
                .ThenInclude(l => l.Produit)
            .Where(v => v.ClientId == clientId)
            .OrderByDescending(v => v.DateVente)
            .ToListAsync();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var personalIds = client.OffresFidelite.Select(o => o.Id).ToHashSet();

        var autresActives = await _context.OffresFidelite
            .Where(o => o.DateDebut <= today && o.DateFin >= today && !personalIds.Contains(o.Id))
            .OrderBy(o => o.PointsRequis)
            .ToListAsync();

        return new ClientEspaceViewModel
        {
            Client = client,
            HistoriqueVentes = historique,
            OffresPersonnalisees = client.OffresFidelite.Where(o => o.EstValide(today)).ToList(),
            AutresOffresActives = autresActives
        };
    }
}
