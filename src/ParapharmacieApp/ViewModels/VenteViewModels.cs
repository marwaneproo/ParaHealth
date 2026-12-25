using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.ViewModels;

public class VenteCreateViewModel
{
    [Display(Name = "Client interne (optionnel)")]
    public int? ClientId { get; set; }

    [Required]
    [Display(Name = "Mode de paiement")]
    public string ModePaiement { get; set; } = "Espèces";

    public List<LigneVenteInputViewModel> Lignes { get; set; } = new() { new() };
}

public class LigneVenteInputViewModel
{
    public int ProduitId { get; set; }
    public int Quantite { get; set; } = 1;
    public decimal RemisePourcentage { get; set; } = 0m;
}
