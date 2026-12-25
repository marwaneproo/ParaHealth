using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public class Produit
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La catégorie est obligatoire.")]
    [Display(Name = "Catégorie")]
    public int CategorieId { get; set; }

    public Categorie? Categorie { get; set; }

    [Required(ErrorMessage = "La référence est obligatoire.")]
    [StringLength(60)]
    [Display(Name = "Référence")]
    public string Reference { get; set; } = string.Empty;

    [StringLength(60)]
    [Display(Name = "Code-barres")]
    public string CodeBarre { get; set; } = string.Empty;

    [StringLength(60)]
    [Display(Name = "Numéro de lot")]
    public string? NumeroLot { get; set; }

    [Required(ErrorMessage = "Le nom du produit est obligatoire.")]
    [StringLength(150)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [StringLength(600)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "Le prix d'achat doit être supérieur à 0.")]
    [Display(Name = "Prix d'achat (DH)")]
    public decimal PrixAchat { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Le prix de vente doit être supérieur à 0.")]
    [Display(Name = "Prix de vente (DH)")]
    public decimal PrixVente { get; set; }

    [Range(0, 1000000, ErrorMessage = "La quantité en stock doit être positive ou nulle.")]
    [Display(Name = "Quantité en stock")]
    public int QuantiteStock { get; set; }

    [Range(0, 100000, ErrorMessage = "Le seuil d'alerte doit être positif ou nul.")]
    [Display(Name = "Seuil d'alerte")]
    public int SeuilAlerte { get; set; } = 10;

    [Required(ErrorMessage = "La date d'expiration est obligatoire.")]
    [Display(Name = "Date d'expiration")]
    public DateOnly DateExpiration { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddYears(1));

    public ICollection<LigneVente> LignesVente { get; set; } = new List<LigneVente>();
    public ICollection<LigneCommandeFournisseur> LignesCommandeFournisseur { get; set; } = new List<LigneCommandeFournisseur>();

    public bool EstEnRupture()
    {
        return QuantiteStock <= SeuilAlerte;
    }

    public bool EstExpire()
    {
        return DateExpiration < DateOnly.FromDateTime(DateTime.Today);
    }

    public bool EstProchePeremption(int jours = 30)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return DateExpiration >= today && DateExpiration <= today.AddDays(jours);
    }

    public void AjusterStock(int delta)
    {
        var nouveauStock = QuantiteStock + delta;
        if (nouveauStock < 0)
        {
            throw new InvalidOperationException($"Stock insuffisant pour le produit « {Nom} » (disponible : {QuantiteStock}).");
        }

        QuantiteStock = nouveauStock;
    }
}
