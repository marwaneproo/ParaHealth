using ParapharmacieApp.Models;

namespace ParapharmacieApp.ViewModels;

public class OffreFormViewModel
{
    public OffreFidelite Offre { get; set; } = new();
    public List<int> SelectedClientIds { get; set; } = new();
}

public class ClientEspaceViewModel
{
    public ClientInterne Client { get; set; } = null!;
    public List<Vente> HistoriqueVentes { get; set; } = new();
    public List<OffreFidelite> OffresPersonnalisees { get; set; } = new();
    public List<OffreFidelite> AutresOffresActives { get; set; } = new();
}
