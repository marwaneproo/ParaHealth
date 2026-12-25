using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public class LigneVente
{
    public int Id { get; set; }

    [Required]
    public int VenteId { get; set; }

    public Vente? Vente { get; set; }

    [Required]
    [Display(Name = "Produit")]
    public int ProduitId { get; set; }

    public Produit? Produit { get; set; }

    [Range(1, 100000, ErrorMessage = "La quantité doit être au moins 1.")]
    [Display(Name = "Quantité")]
    public int Quantite { get; set; }

    [Range(0.01, 1000000)]
    [Display(Name = "Prix unitaire (DH)")]
    public decimal PrixUnitaire { get; set; }

    [Range(0, 100, ErrorMessage = "La remise doit être comprise entre 0 % et 100 %.")]
    [Display(Name = "Remise (%)")]
    public decimal RemisePourcentage { get; set; }

    public decimal CalculerSousTotal()
    {
        var brut = Quantite * PrixUnitaire;
        var remise = brut * (RemisePourcentage / 100m);
        return Math.Round(brut - remise, 2);
    }
}
