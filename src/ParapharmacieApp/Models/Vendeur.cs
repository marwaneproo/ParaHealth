using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public class Vendeur : Utilisateur
{
    [Required(ErrorMessage = "Le matricule est obligatoire.")]
    [StringLength(50)]
    [Display(Name = "Matricule")]
    public string Matricule { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date d'embauche est obligatoire.")]
    [Display(Name = "Date d'embauche")]
    public DateOnly DateEmbauche { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public ICollection<Vente> Ventes { get; set; } = new List<Vente>();

    public override string RoleName => "Vendeur";

    public bool EstActifCaisse()
    {
        return EstActif && DateEmbauche <= DateOnly.FromDateTime(DateTime.Today);
    }
}
