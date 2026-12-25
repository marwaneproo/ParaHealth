using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public class OffreFidelite
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [StringLength(150)]
    [Display(Name = "Titre de l'offre")]
    public string Titre { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 100, ErrorMessage = "La remise doit être comprise entre 0,01 % et 100 %.")]
    [Display(Name = "Remise (%)")]
    public decimal PourcentageRemise { get; set; }

    [Range(0, 100000, ErrorMessage = "Les points requis doivent être positifs ou nuls.")]
    [Display(Name = "Points requis")]
    public int PointsRequis { get; set; }

    [Required(ErrorMessage = "La date de début est obligatoire.")]
    [Display(Name = "Date de début")]
    public DateOnly DateDebut { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "La date de fin est obligatoire.")]
    [Display(Name = "Date de fin")]
    public DateOnly DateFin { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(1));

    public ICollection<ClientInterne> Clients { get; set; } = new List<ClientInterne>();

    public bool EstValide(DateOnly date)
    {
        return date >= DateDebut && date <= DateFin;
    }
}
