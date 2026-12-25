using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Services;

public class VenteService : IVenteService
{
    private const decimal TauxTva = 0.20m;
    private readonly ParapharmacieDbContext _context;

    public VenteService(ParapharmacieDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string? Error, Vente? Vente)> EnregistrerVenteAsync(VenteCreateViewModel model, int vendeurId)
    {
        var lignesValides = model.Lignes
            .Where(l => l.ProduitId > 0 && l.Quantite > 0)
            .ToList();

        if (lignesValides.Count == 0)
        {
            return (false, "Veuillez ajouter au moins un produit à la vente.", null);
        }

        // Regroupe les lignes portant sur un même produit
        var produitIds = lignesValides.Select(l => l.ProduitId).Distinct().ToList();
        var produits = await _context.Produits
            .Where(p => produitIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        if (produits.Count != produitIds.Count)
        {
            return (false, "Un ou plusieurs produits sélectionnés n'existent plus.", null);
        }

        ClientInterne? client = null;
        if (model.ClientId.HasValue)
        {
            client = await _context.ClientsInternes
                .Include(c => c.OffresFidelite)
                .FirstOrDefaultAsync(c => c.Id == model.ClientId.Value);
            if (client == null)
            {
                return (false, "Le client sélectionné est introuvable.", null);
            }
        }

        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var vente = new Vente
            {
                ClientId = model.ClientId,
                VendeurId = vendeurId,
                DateVente = DateTime.Now,
                Statut = StatutVente.Validee
            };

            foreach (var ligneVm in lignesValides)
            {
                var produit = produits[ligneVm.ProduitId];
                if (ligneVm.RemisePourcentage is < 0 or > 100)
                {
                    return (false, $"La remise pour « {produit.Nom} » doit être comprise entre 0 % et 100 %.", null);
                }

                // Déduit le stock (lève InvalidOperationException si stock insuffisant)
                produit.AjusterStock(-ligneVm.Quantite);

                vente.LignesVente.Add(new LigneVente
                {
                    ProduitId = produit.Id,
                    Quantite = ligneVm.Quantite,
                    PrixUnitaire = produit.PrixVente,
                    RemisePourcentage = ligneVm.RemisePourcentage
                });
            }

            vente.CalculerTotal();

            // Génération automatique du numéro de facture
            var annee = DateTime.Today.Year;
            var countAnnee = await _context.Factures.CountAsync(f => f.DateEmission.Year == annee) + 1;
            var numeroFacture = $"FAC-{annee}-{countAnnee:0000}";

            // En cas de collision rare, suffixe unique
            while (await _context.Factures.AnyAsync(f => f.NumeroFacture == numeroFacture))
            {
                countAnnee++;
                numeroFacture = $"FAC-{annee}-{countAnnee:0000}";
            }

            var montantHT = Math.Round(vente.MontantTotal / (1m + TauxTva), 2);
            var tva = Math.Round(vente.MontantTotal - montantHT, 2);

            vente.Facture = new Facture
            {
                NumeroFacture = numeroFacture,
                DateEmission = vente.DateVente,
                MontantHT = montantHT,
                TVA = tva,
                MontantTTC = vente.MontantTotal,
                ModePaiement = string.IsNullOrWhiteSpace(model.ModePaiement) ? "Espèces" : model.ModePaiement
            };

            // Crédit des points de fidélité : 1 point par tranche de 10 DH TTC
            if (client != null)
            {
                var pointsGagnes = (int)Math.Floor(vente.MontantTotal / 10m);
                client.CrediterPoints(pointsGagnes);
            }

            _context.Ventes.Add(vente);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return (true, null, vente);
        }
        catch (InvalidOperationException ex)
        {
            await tx.RollbackAsync();
            return (false, ex.Message, null);
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            return (false, "Une erreur est survenue lors de l'enregistrement de la vente.", null);
        }
    }

    public async Task<(bool Success, string? Error)> AnnulerOuRetournerVenteAsync(int venteId, string nouveauStatut)
    {
        if (nouveauStatut != StatutVente.Annulee && nouveauStatut != StatutVente.Retournee)
        {
            return (false, "Statut d'annulation invalide.");
        }

        var vente = await _context.Ventes
            .Include(v => v.LignesVente)
                .ThenInclude(l => l.Produit)
            .Include(v => v.Client)
            .FirstOrDefaultAsync(v => v.Id == venteId);

        if (vente == null)
        {
            return (false, "Vente introuvable.");
        }

        if (vente.Statut != StatutVente.Validee)
        {
            return (false, "Cette vente a déjà été annulée ou retournée.");
        }

        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            vente.Statut = nouveauStatut;

            // Réintégration des quantités en stock
            foreach (var ligne in vente.LignesVente)
            {
                ligne.Produit?.AjusterStock(ligne.Quantite);
            }

            // Ajustement des points de fidélité (ne passe pas sous zéro)
            if (vente.Client != null)
            {
                var pointsARetirer = (int)Math.Floor(vente.MontantTotal / 10m);
                if (pointsARetirer > 0)
                {
                    vente.Client.PointsFidelite = Math.Max(0, vente.Client.PointsFidelite - pointsARetirer);
                }
            }

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, null);
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            return (false, "Impossible d'annuler ou de retourner la vente.");
        }
    }
}
