using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public class Categorie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le libellé de la catégorie est obligatoire.")]
    [StringLength(120)]
    [Display(Name = "Libellé")]
    public string Libelle { get; set; } = string.Empty;

    [StringLength(400)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    public ICollection<Produit> Produits { get; set; } = new List<Produit>();
}
