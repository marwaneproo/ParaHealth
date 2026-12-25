using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public class ClientInterne : Utilisateur
{
    [Required(ErrorMessage = "L'adresse est obligatoire.")]
    [StringLength(250)]
    [Display(Name = "Adresse")]
    public string Adresse { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Les points de fidélité doivent être positifs.")]
    [Display(Name = "Points de fidélité")]
    public int PointsFidelite { get; set; } = 0;

    [Display(Name = "Date d'inscription")]
    public DateOnly DateInscription { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public ICollection<Vente> Ventes { get; set; } = new List<Vente>();
    public ICollection<OffreFidelite> OffresFidelite { get; set; } = new List<OffreFidelite>();

    public override string RoleName => "ClientInterne";

    public int ConsulterPoints()
    {
        return PointsFidelite;
    }

    public void CrediterPoints(int pts)
    {
        if (pts > 0)
        {
            PointsFidelite += pts;
        }
    }

    public bool DebiterPoints(int pts)
    {
        if (pts <= 0 || PointsFidelite < pts)
        {
            return false;
        }

        PointsFidelite -= pts;
        return true;
    }
}
