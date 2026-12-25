using ParapharmacieApp.Models;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Services;

public interface IVenteService
{
    Task<(bool Success, string? Error, Vente? Vente)> EnregistrerVenteAsync(VenteCreateViewModel model, int vendeurId);
    Task<(bool Success, string? Error)> AnnulerOuRetournerVenteAsync(int venteId, string nouveauStatut);
}
