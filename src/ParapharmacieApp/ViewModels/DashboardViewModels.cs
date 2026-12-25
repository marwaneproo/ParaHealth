using ParapharmacieApp.Models;

namespace ParapharmacieApp.ViewModels;

public class DashboardViewModel
{
    public decimal ChiffreAffairesTotal { get; set; }
    public decimal ChiffreAffairesMois { get; set; }
    public int NombreVentesValidees { get; set; }
    public int NombreProduits { get; set; }
    public int NombreProduitsAlerte { get; set; }
    public int NombreProduitsProchePeremption { get; set; }
    public int NombreClients { get; set; }
    public int NombreCommandesEnAttente { get; set; }
    public List<Produit> ProduitsAlerte { get; set; } = new();
    public List<Produit> ProduitsProchePeremption { get; set; } = new();
    public List<Vente> VentesRecentes { get; set; } = new();
    public List<TopProduitStat> TopProduits { get; set; } = new();
}

public class TopProduitStat
{
    public string NomProduit { get; set; } = string.Empty;
    public int QuantiteVendue { get; set; }
    public decimal ChiffreAffaires { get; set; }
}

public class RapportVentesViewModel
{
    public DateOnly DateDebut { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(-1));
    public DateOnly DateFin { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public decimal TotalCA { get; set; }
    public decimal TotalRemises { get; set; }
    public int TotalVentesValidees { get; set; }
    public int TotalVentesAnnulees { get; set; }
    public List<Vente> Ventes { get; set; } = new();
    public List<TopProduitStat> TopProduits { get; set; } = new();
}
