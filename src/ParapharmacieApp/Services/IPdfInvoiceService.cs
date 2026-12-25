using ParapharmacieApp.Models;

namespace ParapharmacieApp.Services;

public interface IPdfInvoiceService
{
    byte[] GenererFacturePdf(Facture facture);
}
