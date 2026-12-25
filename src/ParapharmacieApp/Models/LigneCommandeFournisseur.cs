using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public class LigneCommandeFournisseur
{
    public int Id { get; set; }

    [Required]
    public int CommandeFournisseurId { get; set; }

    public CommandeFournisseur? CommandeFournisseur { get; set; }

    [Required]
    [Display(Name = "Produit")]
    public int ProduitId { get; set; }

    public Produit? Produit { get; set; }

    [Range(1, 100000, ErrorMessage = "La quantité commandée doit être au moins 1.")]
    [Display(Name = "Quantité commandée")]
    public int QuantiteCommandee { get; set; }

    [Range(0, 100000, ErrorMessage = "La quantité reçue doit être positive ou nulle.")]
    [Display(Name = "Quantité reçue")]
    public int QuantiteRecue { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Le prix unitaire d'achat doit être supérieur à 0.")]
    [Display(Name = "Prix unitaire d'achat (DH)")]
    public decimal PrixUnitaireAchat { get; set; }

    public decimal CalculerSousTotal()
    {
        return Math.Round(QuantiteCommandee * PrixUnitaireAchat, 2);
    }
}
