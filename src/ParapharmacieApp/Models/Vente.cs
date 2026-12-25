using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public static class StatutVente
{
    public const string Validee = "Validee";
    public const string Annulee = "Annulee";
    public const string Retournee = "Retournee";
}

public class Vente
{
    public int Id { get; set; }

    [Display(Name = "Client")]
    public int? ClientId { get; set; }

    public ClientInterne? Client { get; set; }

    [Required]
    [Display(Name = "Vendeur")]
    public int VendeurId { get; set; }

    public Vendeur? Vendeur { get; set; }

    [Display(Name = "Date de vente")]
    public DateTime DateVente { get; set; } = DateTime.Now;

    [Display(Name = "Montant brut (DH)")]
    public decimal MontantBrut { get; set; }

    [Display(Name = "Remise totale (DH)")]
    public decimal RemiseTotale { get; set; }

    [Display(Name = "Montant total (DH)")]
    public decimal MontantTotal { get; set; }

    [Required]
    [StringLength(40)]
    [Display(Name = "Statut")]
    public string Statut { get; set; } = StatutVente.Validee;

    public ICollection<LigneVente> LignesVente { get; set; } = new List<LigneVente>();
    public Facture? Facture { get; set; }

    public decimal CalculerTotal()
    {
        MontantBrut = Math.Round(LignesVente.Sum(l => l.Quantite * l.PrixUnitaire), 2);
        var net = Math.Round(LignesVente.Sum(l => l.CalculerSousTotal()), 2);
        RemiseTotale = Math.Round(MontantBrut - net, 2);
        MontantTotal = net;
        return MontantTotal;
    }
}
