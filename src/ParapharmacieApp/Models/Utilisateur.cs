using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public abstract class Utilisateur
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
    [EmailAddress(ErrorMessage = "Format d'e-mail invalide.")]
    [StringLength(150)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string MotDePasseHash { get; set; } = string.Empty;

    [StringLength(30)]
    [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    [Display(Name = "Actif")]
    public bool EstActif { get; set; } = true;

    public string NomComplet => $"{Prenom} {Nom}".Trim();

    public virtual string RoleName => "Utilisateur";

    public bool SeConnecter()
    {
        return EstActif;
    }

    public void SeDeconnecter()
    {
        // La déconnexion effective est gérée par le service d'authentification (Cookie Auth).
    }
}
