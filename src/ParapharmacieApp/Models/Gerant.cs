using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public class Gerant : Vendeur
{
    [Required(ErrorMessage = "Le niveau d'accès est obligatoire.")]
    [StringLength(50)]
    [Display(Name = "Niveau d'accès")]
    public string NiveauAcces { get; set; } = "Administrateur";

    public ICollection<CommandeFournisseur> CommandesFournisseurs { get; set; } = new List<CommandeFournisseur>();

    public override string RoleName => "Gerant";

    /// <summary>
    /// Seuil maximal de remise (%) ou montant qu'un gérant peut valider directement.
    /// </summary>
    public decimal ValiderSeuilValidation()
    {
        return NiveauAcces.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase) ? 100m : 50m;
    }
}
