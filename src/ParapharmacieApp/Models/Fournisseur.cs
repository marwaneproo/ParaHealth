using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public class Fournisseur
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du fournisseur est obligatoire.")]
    [StringLength(150)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [StringLength(30)]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'e-mail est obligatoire.")]
    [EmailAddress(ErrorMessage = "Format d'e-mail invalide.")]
    [StringLength(150)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse est obligatoire.")]
    [StringLength(250)]
    [Display(Name = "Adresse")]
    public string Adresse { get; set; } = string.Empty;

    public ICollection<CommandeFournisseur> Commandes { get; set; } = new List<CommandeFournisseur>();
}
