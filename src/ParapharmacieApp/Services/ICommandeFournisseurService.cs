using ParapharmacieApp.Models;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Services;

public interface ICommandeFournisseurService
{
    Task<(bool Success, string? Error, CommandeFournisseur? Commande)> CreerCommandeAsync(CommandeCreateViewModel model, int gerantId);
    Task<(bool Success, string? Error)> ReceptionnerCommandeAsync(CommandeReceptionViewModel model);
}
