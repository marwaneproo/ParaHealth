using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public static class StatutCommandeFournisseur
{
    public const string EnAttente = "EnAttente";
    public const string Partielle = "Partielle";
    public const string Recue = "Recue";
    public const string Annulee = "Annulee";
}

public class CommandeFournisseur
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le fournisseur est obligatoire.")]
    [Display(Name = "Fournisseur")]
    public int FournisseurId { get; set; }

    public Fournisseur? Fournisseur { get; set; }

    [Required]
    [Display(Name = "Gérant")]
    public int GerantId { get; set; }

    public Gerant? Gerant { get; set; }

    [Required]
    [StringLength(60)]
    [Display(Name = "Référence")]
    public string Reference { get; set; } = string.Empty;

    [Display(Name = "Date de commande")]
    public DateOnly DateCommande { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "La date de réception prévue est obligatoire.")]
    [Display(Name = "Réception prévue")]
    public DateOnly DateReceptionPrevue { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(7));

    [Display(Name = "Réception réelle")]
    public DateOnly? DateReceptionReelle { get; set; }

    [Required]
    [StringLength(40)]
    [Display(Name = "Statut")]
    public string Statut { get; set; } = StatutCommandeFournisseur.EnAttente;

    [Display(Name = "Montant total (DH)")]
    public decimal MontantTotal { get; set; }

    public ICollection<LigneCommandeFournisseur> LignesCommande { get; set; } = new List<LigneCommandeFournisseur>();

    public decimal CalculerTotal()
    {
        MontantTotal = Math.Round(LignesCommande.Sum(l => l.CalculerSousTotal()), 2);
        return MontantTotal;
    }
}
