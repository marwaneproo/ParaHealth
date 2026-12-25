using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.ViewModels;

public class CommandeCreateViewModel
{
    [Required(ErrorMessage = "Veuillez sélectionner un fournisseur.")]
    [Display(Name = "Fournisseur")]
    public int FournisseurId { get; set; }

    [Required(ErrorMessage = "La date de réception prévue est obligatoire.")]
    [Display(Name = "Date de réception prévue")]
    public DateOnly DateReceptionPrevue { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(7));

    public List<LigneCommandeInputViewModel> Lignes { get; set; } = new() { new() };
}

public class LigneCommandeInputViewModel
{
    public int ProduitId { get; set; }
    public int QuantiteCommandee { get; set; } = 10;
    public decimal PrixUnitaireAchat { get; set; } = 0m;
}

public class CommandeReceptionViewModel
{
    public int CommandeId { get; set; }
    public string Reference { get; set; } = string.Empty;
    public string FournisseurNom { get; set; } = string.Empty;
    public List<LigneReceptionItemViewModel> Lignes { get; set; } = new();
}

public class LigneReceptionItemViewModel
{
    public int LigneId { get; set; }
    public string ProduitNom { get; set; } = string.Empty;
    public string ProduitReference { get; set; } = string.Empty;
    public int QuantiteCommandee { get; set; }
    public int QuantiteDejaRecue { get; set; }
    public int QuantiteARecevoir { get; set; }
}
