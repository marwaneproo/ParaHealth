using System.Globalization;
using System.Text;
using ParapharmacieApp.Models;

namespace ParapharmacieApp.Services;

/// <summary>
/// Générateur PDF 1.4 autonome en C# pur (sans dépendance native externe).
/// Produit de véritables fichiers PDF téléchargeables avec encodage WinAnsi pour les accents français.
/// </summary>
public class PdfInvoiceService : IPdfInvoiceService
{
    private static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");
    private static readonly Encoding PdfEncoding;

    static PdfInvoiceService()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        PdfEncoding = Encoding.GetEncoding(1252);
    }

    public byte[] GenererFacturePdf(Facture facture)
    {
        var vente = facture.Vente ?? throw new InvalidOperationException("La vente associée à la facture doit être chargée.");
        var cs = new StringBuilder();

        // En-tête visuel teal/bleu parapharmacie
        cs.AppendLine("0.05 0.43 0.43 rg");
        cs.AppendLine("0 760 595 82 re f");

        DrawText(cs, "F2", 20, 42, 804, "PARAPHARMACIE SANTE & BIEN-ETRE", 1, 1, 1);
        DrawText(cs, "F1", 9, 42, 786, "120 Boulevard d'Anfa, Casablanca  |  Tel : +212 522 00 11 22  |  contact@parapharmacie.ma", 0.88, 0.96, 0.96);

        var estAvoir = vente.Statut is StatutVente.Annulee or StatutVente.Retournee;
        var docTitre = estAvoir ? "AVOIR / FACTURE ANNULEE" : "FACTURE";
        DrawText(cs, "F2", 18, 395, 802, docTitre, 1, 1, 1);
        DrawText(cs, "F1", 10, 395, 784, $"N° : {facture.NumeroFacture}", 0.92, 0.98, 0.98);

        // Bloc Informations Facture & Client
        cs.AppendLine("0.96 0.98 0.98 rg");
        cs.AppendLine("40 648 245 92 re f");
        cs.AppendLine("310 648 245 92 re f");
        cs.AppendLine("0.82 0.88 0.88 RG 0.7 w");
        cs.AppendLine("40 648 245 92 re S");
        cs.AppendLine("310 648 245 92 re S");

        DrawText(cs, "F2", 10, 52, 722, "INFORMATIONS FACTURE", 0.05, 0.43, 0.43);
        DrawText(cs, "F1", 9.5, 52, 704, $"Date d'émission : {facture.DateEmission:dd/MM/yyyy HH:mm}", 0.15, 0.2, 0.24);
        DrawText(cs, "F1", 9.5, 52, 688, $"Vendeur : {vente.Vendeur?.NomComplet ?? "-"}", 0.15, 0.2, 0.24);
        DrawText(cs, "F1", 9.5, 52, 672, $"Mode de paiement : {facture.ModePaiement}", 0.15, 0.2, 0.24);
        DrawText(cs, "F1", 9.5, 52, 656, $"Statut vente : {LibelleStatut(vente.Statut)}", 0.15, 0.2, 0.24);

        DrawText(cs, "F2", 10, 322, 722, "CLIENT", 0.05, 0.43, 0.43);
        if (vente.Client != null)
        {
            DrawText(cs, "F2", 9.5, 322, 704, vente.Client.NomComplet, 0.15, 0.2, 0.24);
            DrawText(cs, "F1", 9.5, 322, 688, Truncate(vente.Client.Adresse, 40), 0.15, 0.2, 0.24);
            DrawText(cs, "F1", 9.5, 322, 672, $"Tél : {vente.Client.Telephone}", 0.15, 0.2, 0.24);
            DrawText(cs, "F1", 9.5, 322, 656, $"E-mail : {Truncate(vente.Client.Email, 34)}", 0.15, 0.2, 0.24);
        }
        else
        {
            DrawText(cs, "F1", 9.5, 322, 704, "Client de passage", 0.35, 0.4, 0.45);
            DrawText(cs, "F1", 9.5, 322, 688, "Sans compte fidélité associé", 0.35, 0.4, 0.45);
        }

        // En-tête tableau des lignes
        var tableTop = 616;
        cs.AppendLine("0.11 0.22 0.29 rg");
        cs.AppendLine($"40 {tableTop - 22} 515 24 re f");

        DrawText(cs, "F2", 9, 48, tableTop - 13, "PRODUIT", 1, 1, 1);
        DrawText(cs, "F2", 9, 275, tableTop - 13, "REF.", 1, 1, 1);
        DrawText(cs, "F2", 9, 340, tableTop - 13, "QTE", 1, 1, 1);
        DrawText(cs, "F2", 9, 385, tableTop - 13, "P.U. (DH)", 1, 1, 1);
        DrawText(cs, "F2", 9, 445, tableTop - 13, "REMISE", 1, 1, 1);
        DrawText(cs, "F2", 9, 495, tableTop - 13, "SOUS-TOTAL", 1, 1, 1);

        var y = tableTop - 42;
        var rowIndex = 0;
        foreach (var ligne in vente.LignesVente)
        {
            if (y < 180)
            {
                break; // Sécurité mise en page mono-page
            }

            if (rowIndex % 2 == 1)
            {
                cs.AppendLine("0.96 0.98 0.98 rg");
                cs.AppendLine($"40 {y - 6} 515 20 re f");
            }

            cs.AppendLine("0.88 0.91 0.92 RG 0.4 w");
            cs.AppendLine($"40 {y - 6} m 555 {y - 6} l S");

            var nom = ligne.Produit?.Nom ?? $"Produit #{ligne.ProduitId}";
            var refProd = ligne.Produit?.Reference ?? "-";
            DrawText(cs, "F1", 9, 48, y, Truncate(nom, 38), 0.15, 0.2, 0.24);
            DrawText(cs, "F1", 8.5, 275, y, Truncate(refProd, 12), 0.3, 0.35, 0.4);
            DrawText(cs, "F1", 9, 345, y, ligne.Quantite.ToString(Fr), 0.15, 0.2, 0.24);
            DrawText(cs, "F1", 9, 385, y, FormatMoney(ligne.PrixUnitaire), 0.15, 0.2, 0.24);
            DrawText(cs, "F1", 9, 448, y, $"{ligne.RemisePourcentage:0.##} %", 0.15, 0.2, 0.24);
            DrawText(cs, "F2", 9, 495, y, FormatMoney(ligne.CalculerSousTotal()), 0.1, 0.2, 0.24);

            y -= 22;
            rowIndex++;
        }

        // Bloc totaux
        var boxTop = Math.Min(y - 16, 260);
        cs.AppendLine("0.96 0.98 0.98 rg");
        cs.AppendLine($"335 {boxTop - 108} 220 108 re f");
        cs.AppendLine("0.75 0.84 0.84 RG 0.7 w");
        cs.AppendLine($"335 {boxTop - 108} 220 108 re S");

        DrawText(cs, "F1", 9.5, 348, boxTop - 22, "Montant brut :", 0.25, 0.3, 0.35);
        DrawText(cs, "F1", 9.5, 468, boxTop - 22, $"{FormatMoney(vente.MontantBrut)} DH", 0.15, 0.2, 0.24);

        DrawText(cs, "F1", 9.5, 348, boxTop - 40, "Remise totale :", 0.25, 0.3, 0.35);
        DrawText(cs, "F1", 9.5, 468, boxTop - 40, $"-{FormatMoney(vente.RemiseTotale)} DH", 0.72, 0.18, 0.18);

        DrawText(cs, "F1", 9.5, 348, boxTop - 58, "Total HT :", 0.25, 0.3, 0.35);
        DrawText(cs, "F1", 9.5, 468, boxTop - 58, $"{FormatMoney(facture.MontantHT)} DH", 0.15, 0.2, 0.24);

        DrawText(cs, "F1", 9.5, 348, boxTop - 76, "TVA (20%) :", 0.25, 0.3, 0.35);
        DrawText(cs, "F1", 9.5, 468, boxTop - 76, $"{FormatMoney(facture.TVA)} DH", 0.15, 0.2, 0.24);

        cs.AppendLine("0.05 0.43 0.43 rg");
        cs.AppendLine($"335 {boxTop - 108} 220 26 re f");
        DrawText(cs, "F2", 11, 348, boxTop - 99, "TOTAL TTC :", 1, 1, 1);
        DrawText(cs, "F2", 11, 456, boxTop - 99, $"{FormatMoney(facture.MontantTTC)} DH", 1, 1, 1);

        // Mention bas de page
        cs.AppendLine("0.82 0.88 0.88 RG 0.6 w");
        cs.AppendLine("40 72 m 555 72 l S");
        DrawText(cs, "F1", 8.5, 40, 56, "Merci pour votre confiance ! Les produits de parapharmacie sont ni repris ni échangés après ouverture.", 0.4, 0.45, 0.5);
        DrawText(cs, "F1", 8, 40, 42, "Document généré automatiquement par le Système de Gestion de Parapharmacie.", 0.5, 0.55, 0.6);

        return BuildPdfDocument(cs.ToString());
    }

    private static string LibelleStatut(string statut) => statut switch
    {
        StatutVente.Validee => "Validée",
        StatutVente.Annulee => "Annulée (Avoir)",
        StatutVente.Retournee => "Retournée (Avoir)",
        _ => statut
    };

    private static string FormatMoney(decimal value) => value.ToString("N2", Fr).Replace('\u00A0', ' ').Replace('\u202F', ' ');

    private static string Truncate(string input, int maxLength)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        return input.Length <= maxLength ? input : input[..(maxLength - 1)] + ".";
    }

    private static void DrawText(StringBuilder cs, string font, double size, double x, double y, string text, double r, double g, double b)
    {
        var escaped = EscapePdfString(text);
        cs.AppendLine(CultureInfo.InvariantCulture,
            $"BT /{font} {size:0.##} Tf {r:0.##} {g:0.##} {b:0.##} rg 1 0 0 1 {x:0.##} {y:0.##} Tm ({escaped}) Tj ET");
    }

    private static string EscapePdfString(string text)
    {
        var sb = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            if (ch == '\\') sb.Append(@"\\");
            else if (ch == '(') sb.Append(@"\(");
            else if (ch == ')') sb.Append(@"\)");
            else sb.Append(ch);
        }
        return sb.ToString();
    }

    private static byte[] BuildPdfDocument(string contentStream)
    {
        var contentBytes = PdfEncoding.GetBytes(contentStream);
        var objects = new List<byte[]>
        {
            PdfEncoding.GetBytes("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n"),
            PdfEncoding.GetBytes("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n"),
            PdfEncoding.GetBytes("3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R /F2 5 0 R >> >> /Contents 6 0 R >>\nendobj\n"),
            PdfEncoding.GetBytes("4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n"),
            PdfEncoding.GetBytes("5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>\nendobj\n"),
            CombineBytes(
                PdfEncoding.GetBytes($"6 0 obj\n<< /Length {contentBytes.Length} >>\nstream\n"),
                contentBytes,
                PdfEncoding.GetBytes("\nendstream\nendobj\n"))
        };

        using var ms = new MemoryStream();
        var header = Encoding.ASCII.GetBytes("%PDF-1.4\n%\xE2\xE3\xCF\xD3\n");
        ms.Write(header, 0, header.Length);

        var offsets = new List<long> { 0 };
        foreach (var obj in objects)
        {
            offsets.Add(ms.Position);
            ms.Write(obj, 0, obj.Length);
        }

        var xrefPosition = ms.Position;
        var xref = new StringBuilder();
        xref.AppendLine($"xref\n0 {objects.Count + 1}");
        xref.AppendLine("0000000000 65535 f ");
        for (int i = 1; i < offsets.Count; i++)
        {
            xref.AppendLine($"{offsets[i]:0000000000} 00000 n ");
        }
        xref.AppendLine("trailer");
        xref.AppendLine($"<< /Size {objects.Count + 1} /Root 1 0 R >>");
        xref.AppendLine("startxref");
        xref.AppendLine(xrefPosition.ToString(CultureInfo.InvariantCulture));
        xref.AppendLine("%%EOF");

        var trailerBytes = Encoding.ASCII.GetBytes(xref.ToString());
        ms.Write(trailerBytes, 0, trailerBytes.Length);
        return ms.ToArray();
    }

    private static byte[] CombineBytes(params byte[][] arrays)
    {
        var total = arrays.Sum(a => a.Length);
        var result = new byte[total];
        var offset = 0;
        foreach (var a in arrays)
        {
            Buffer.BlockCopy(a, 0, result, offset, a.Length);
            offset += a.Length;
        }
        return result;
    }
}
