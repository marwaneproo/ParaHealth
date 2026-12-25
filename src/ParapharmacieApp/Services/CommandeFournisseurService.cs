using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Data;
using ParapharmacieApp.Models;
using ParapharmacieApp.ViewModels;

namespace ParapharmacieApp.Services;

public class CommandeFournisseurService : ICommandeFournisseurService
{
    private readonly ParapharmacieDbContext _context;

    public CommandeFournisseurService(ParapharmacieDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string? Error, CommandeFournisseur? Commande)> CreerCommandeAsync(CommandeCreateViewModel model, int gerantId)
    {
        var lignesValides = model.Lignes
            .Where(l => l.ProduitId > 0 && l.QuantiteCommandee > 0 && l.PrixUnitaireAchat > 0)
            .ToList();

        if (lignesValides.Count == 0)
        {
            return (false, "Veuillez ajouter au moins une ligne de commande valide.", null);
        }

        var fournisseurExiste = await _context.Fournisseurs.AnyAsync(f => f.Id == model.FournisseurId);
        if (!fournisseurExiste)
        {
            return (false, "Le fournisseur sélectionné est introuvable.", null);
        }

        var annee = DateTime.Today.Year;
        var count = await _context.CommandesFournisseurs.CountAsync(c => c.DateCommande.Year == annee) + 1;
        var reference = $"CMD-{annee}-{count:000}";
        while (await _context.CommandesFournisseurs.AnyAsync(c => c.Reference == reference))
        {
            count++;
            reference = $"CMD-{annee}-{count:000}";
        }

        var commande = new CommandeFournisseur
        {
            FournisseurId = model.FournisseurId,
            GerantId = gerantId,
            Reference = reference,
            DateCommande = DateOnly.FromDateTime(DateTime.Today),
            DateReceptionPrevue = model.DateReceptionPrevue,
            Statut = StatutCommandeFournisseur.EnAttente
        };

        foreach (var l in lignesValides)
        {
            commande.LignesCommande.Add(new LigneCommandeFournisseur
            {
                ProduitId = l.ProduitId,
                QuantiteCommandee = l.QuantiteCommandee,
                QuantiteRecue = 0,
                PrixUnitaireAchat = l.PrixUnitaireAchat
            });
        }

        commande.CalculerTotal();

        _context.CommandesFournisseurs.Add(commande);
        await _context.SaveChangesAsync();

        return (true, null, commande);
    }

    public async Task<(bool Success, string? Error)> ReceptionnerCommandeAsync(CommandeReceptionViewModel model)
    {
        var commande = await _context.CommandesFournisseurs
            .Include(c => c.LignesCommande)
                .ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.Id == model.CommandeId);

        if (commande == null)
        {
            return (false, "Commande fournisseur introuvable.");
        }

        if (commande.Statut == StatutCommandeFournisseur.Recue || commande.Statut == StatutCommandeFournisseur.Annulee)
        {
            return (false, "Cette commande ne peut plus être réceptionnée.");
        }

        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var auMoinsUneReception = false;
            foreach (var ligneVm in model.Lignes)
            {
                var ligne = commande.LignesCommande.FirstOrDefault(l => l.Id == ligneVm.LigneId);
                if (ligne == null || ligneVm.QuantiteARecevoir <= 0)
                {
                    continue;
                }

                var restant = ligne.QuantiteCommandee - ligne.QuantiteRecue;
                if (ligneVm.QuantiteARecevoir > restant)
                {
                    return (false, $"Quantité reçue trop élevée pour « {ligne.Produit?.Nom} » (restant : {restant}).");
                }

                ligne.QuantiteRecue += ligneVm.QuantiteARecevoir;
                ligne.Produit?.AjusterStock(ligneVm.QuantiteARecevoir);
                auMoinsUneReception = true;
            }

            if (!auMoinsUneReception)
            {
                return (false, "Veuillez saisir au moins une quantité reçue supérieure à 0.");
            }

            var toutRecu = commande.LignesCommande.All(l => l.QuantiteRecue >= l.QuantiteCommandee);
            commande.Statut = toutRecu ? StatutCommandeFournisseur.Recue : StatutCommandeFournisseur.Partielle;
            if (toutRecu)
            {
                commande.DateReceptionReelle = DateOnly.FromDateTime(DateTime.Today);
            }

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, null);
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            return (false, "Erreur lors de la réception de la commande.");
        }
    }
}
