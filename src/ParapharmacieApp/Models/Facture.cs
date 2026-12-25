using System.ComponentModel.DataAnnotations;

namespace ParapharmacieApp.Models;

public class Facture
{
    public int Id { get; set; }

    [Required]
    public int VenteId { get; set; }

    public Vente? Vente { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "N° Facture")]
    public string NumeroFacture { get; set; } = string.Empty;

    [Display(Name = "Date d'émission")]
    public DateTime DateEmission { get; set; } = DateTime.Now;

    [Display(Name = "Montant HT (DH)")]
    public decimal MontantHT { get; set; }

    [Display(Name = "TVA (DH)")]
    public decimal TVA { get; set; }

    [Display(Name = "Montant TTC (DH)")]
    public decimal MontantTTC { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Mode de paiement")]
    public string ModePaiement { get; set; } = "Espèces";

    /// <summary>
    /// Méthode métier conforme au diagramme de classes.
    /// La génération PDF complète est exécutée par PdfInvoiceService.
    /// </summary>
    public byte[] GenererPdfBytes(Func<Facture, byte[]> pdfRenderer)
    {
        return pdfRenderer(this);
    }
}
