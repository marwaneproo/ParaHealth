using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Models;

namespace ParapharmacieApp.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(ParapharmacieDbContext context, IPasswordHasher<Utilisateur> passwordHasher)
    {
        // Crée automatiquement le schéma SQL Server (tables TPT, index, contraintes) au premier démarrage.
        // Si vous utilisez ensuite EF Core Migrations, vous pouvez remplacer cette ligne par MigrateAsync().
        await context.Database.EnsureCreatedAsync();

        if (await context.Utilisateurs.AnyAsync())
        {
            return;
        }

        var today = DateOnly.FromDateTime(DateTime.Today);

        // 1. Gérant (Administrateur)
        var gerant = new Gerant
        {
            Nom = "Bennani",
            Prenom = "Karim",
            Email = "gerant@parapharmacie.ma",
            Telephone = "0661102030",
            EstActif = true,
            Matricule = "GER-001",
            DateEmbauche = today.AddYears(-3),
            NiveauAcces = "SuperAdmin"
        };
        gerant.MotDePasseHash = passwordHasher.HashPassword(gerant, "Admin@123");

        // 2. Vendeurs (Magasiniers)
        var vendeur1 = new Vendeur
        {
            Nom = "El Idrissi",
            Prenom = "Salma",
            Email = "vendeur@parapharmacie.ma",
            Telephone = "0662203040",
            EstActif = true,
            Matricule = "VEN-001",
            DateEmbauche = today.AddYears(-1)
        };
        vendeur1.MotDePasseHash = passwordHasher.HashPassword(vendeur1, "Vendeur@123");

        var vendeur2 = new Vendeur
        {
            Nom = "Tazi",
            Prenom = "Youssef",
            Email = "youssef.tazi@parapharmacie.ma",
            Telephone = "0663304050",
            EstActif = true,
            Matricule = "VEN-002",
            DateEmbauche = today.AddMonths(-6)
        };
        vendeur2.MotDePasseHash = passwordHasher.HashPassword(vendeur2, "Vendeur@123");

        // 3. Clients internes
        var client1 = new ClientInterne
        {
            Nom = "Amrani",
            Prenom = "Nadia",
            Email = "client@parapharmacie.ma",
            Telephone = "0670112233",
            EstActif = true,
            Adresse = "14 Avenue Mohammed V, Casablanca",
            PointsFidelite = 240,
            DateInscription = today.AddMonths(-10)
        };
        client1.MotDePasseHash = passwordHasher.HashPassword(client1, "Client@123");

        var client2 = new ClientInterne
        {
            Nom = "Chraibi",
            Prenom = "Omar",
            Email = "omar.chraibi@example.ma",
            Telephone = "0671445566",
            EstActif = true,
            Adresse = "28 Rue Jean Jaurès, Rabat",
            PointsFidelite = 110,
            DateInscription = today.AddMonths(-5)
        };
        client2.MotDePasseHash = passwordHasher.HashPassword(client2, "Client@123");

        var client3 = new ClientInterne
        {
            Nom = "Fassi",
            Prenom = "Imane",
            Email = "imane.fassi@example.ma",
            Telephone = "0672778899",
            EstActif = true,
            Adresse = "9 Boulevard d'Anfa, Casablanca",
            PointsFidelite = 45,
            DateInscription = today.AddMonths(-2)
        };
        client3.MotDePasseHash = passwordHasher.HashPassword(client3, "Client@123");

        context.Gerants.Add(gerant);
        context.Vendeurs.AddRange(vendeur1, vendeur2);
        context.ClientsInternes.AddRange(client1, client2, client3);
        await context.SaveChangesAsync();

        // 4. Offres de fidélité
        var offre1 = new OffreFidelite
        {
            Titre = "Remise Fidélité Printemps",
            Description = "10 % de remise sur l'ensemble des soins dermo-cosmétiques.",
            PourcentageRemise = 10m,
            PointsRequis = 100,
            DateDebut = today.AddDays(-15),
            DateFin = today.AddMonths(2)
        };

        var offre2 = new OffreFidelite
        {
            Titre = "Offre VIP Bien-être",
            Description = "20 % de remise pour les clients fidèles ayant au moins 200 points.",
            PourcentageRemise = 20m,
            PointsRequis = 200,
            DateDebut = today.AddDays(-10),
            DateFin = today.AddMonths(3)
        };

        var offre3 = new OffreFidelite
        {
            Titre = "Pack Vitamines Hiver",
            Description = "15 % de remise sur les compléments alimentaires.",
            PourcentageRemise = 15m,
            PointsRequis = 80,
            DateDebut = today.AddDays(-30),
            DateFin = today.AddDays(-2)
        };

        client1.OffresFidelite.Add(offre1);
        client1.OffresFidelite.Add(offre2);
        client2.OffresFidelite.Add(offre1);

        context.OffresFidelite.AddRange(offre1, offre2, offre3);

        // 5. Catégories
        var catDermo = new Categorie { Libelle = "Dermo-Cosmétique", Description = "Soins du visage, nettoyants et crèmes dermatologiques." };
        var catSolaire = new Categorie { Libelle = "Protection Solaire", Description = "Écrans solaires SPF30 à SPF50+, laits et après-soleil." };
        var catHygiene = new Categorie { Libelle = "Hygiène & Corps", Description = "Gels douche doux, déodorants et soins corporels." };
        var catBebe = new Categorie { Libelle = "Maman & Bébé", Description = "Soins pédiatriques, laits infantiles et lingettes." };
        var catComplements = new Categorie { Libelle = "Compléments Alimentaires", Description = "Vitamines, minéraux, immunité et bien-être." };

        context.Categories.AddRange(catDermo, catSolaire, catHygiene, catBebe, catComplements);
        await context.SaveChangesAsync();

        // 6. Produits
        var produits = new List<Produit>
        {
            new() { CategorieId = catDermo.Id, Reference = "PARA-001", CodeBarre = "3337875546430", NumeroLot = "LOT-2026-A1", Nom = "La Roche-Posay Effaclar Gel 400ml", Description = "Gel moussant purifiant pour peaux grasses et sensibles.", PrixAchat = 110m, PrixVente = 165m, QuantiteStock = 28, SeuilAlerte = 8, DateExpiration = today.AddMonths(18) },
            new() { CategorieId = catDermo.Id, Reference = "PARA-002", CodeBarre = "3337875684019", NumeroLot = "LOT-2026-A2", Nom = "CeraVe Baume Hydratant 454g", Description = "Baume hydratant aux 3 céramides essentiels pour peaux sèches.", PrixAchat = 135m, PrixVente = 195m, QuantiteStock = 16, SeuilAlerte = 6, DateExpiration = today.AddMonths(22) },
            new() { CategorieId = catDermo.Id, Reference = "PARA-003", CodeBarre = "3401399373222", NumeroLot = "LOT-2026-A3", Nom = "Bioderma Sensibio H2O 500ml", Description = "Eau micellaire démaquillante pour peaux sensibles.", PrixAchat = 95m, PrixVente = 140m, QuantiteStock = 4, SeuilAlerte = 10, DateExpiration = today.AddMonths(14) },
            new() { CategorieId = catSolaire.Id, Reference = "PARA-004", CodeBarre = "3337875797597", NumeroLot = "LOT-2026-S1", Nom = "Anthelios UVMune 400 SPF50+ 50ml", Description = "Fluide solaire invisible très haute protection.", PrixAchat = 125m, PrixVente = 185m, QuantiteStock = 3, SeuilAlerte = 8, DateExpiration = today.AddMonths(12) },
            new() { CategorieId = catSolaire.Id, Reference = "PARA-005", CodeBarre = "3282770149302", NumeroLot = "LOT-2026-S2", Nom = "Avène Eau Thermale Solaire SPF50+", Description = "Crème solaire teintée peaux sensibles sèches.", PrixAchat = 115m, PrixVente = 175m, QuantiteStock = 19, SeuilAlerte = 5, DateExpiration = today.AddDays(22) },
            new() { CategorieId = catHygiene.Id, Reference = "PARA-006", CodeBarre = "3401560213556", NumeroLot = "LOT-2026-H1", Nom = "Uriage Xémose Huile Lavante 1L", Description = "Huile lavante apaisante anti-grattage pour toute la famille.", PrixAchat = 105m, PrixVente = 158m, QuantiteStock = 12, SeuilAlerte = 5, DateExpiration = today.AddMonths(16) },
            new() { CategorieId = catHygiene.Id, Reference = "PARA-007", CodeBarre = "3337871314125", NumeroLot = "LOT-2026-H2", Nom = "Vichy Déodorant Anti-Transpirant 48h", Description = "Roll-on sans alcool pour peaux sensibles.", PrixAchat = 62m, PrixVente = 95m, QuantiteStock = 0, SeuilAlerte = 10, DateExpiration = today.AddMonths(20) },
            new() { CategorieId = catBebe.Id, Reference = "PARA-008", CodeBarre = "3504105035822", NumeroLot = "LOT-2026-B1", Nom = "Mustela Gel Lavant Doux 500ml", Description = "Gel lavant corps et cheveux à l'avocat bio.", PrixAchat = 75m, PrixVente = 115m, QuantiteStock = 24, SeuilAlerte = 6, DateExpiration = today.AddMonths(19) },
            new() { CategorieId = catBebe.Id, Reference = "PARA-009", CodeBarre = "3504105033903", NumeroLot = "LOT-2026-B2", Nom = "Mustela Crème Change 1-2-3 100ml", Description = "Prévient, soulage et répare les rougeurs du siège.", PrixAchat = 48m, PrixVente = 78m, QuantiteStock = 5, SeuilAlerte = 8, DateExpiration = today.AddMonths(15) },
            new() { CategorieId = catComplements.Id, Reference = "PARA-010", CodeBarre = "3596200011223", NumeroLot = "LOT-2026-C1", Nom = "Magnésium Marin + B6 (60 gélules)", Description = "Aide à réduire la fatigue et soutient le système nerveux.", PrixAchat = 55m, PrixVente = 89m, QuantiteStock = 30, SeuilAlerte = 8, DateExpiration = today.AddMonths(10) },
            new() { CategorieId = catComplements.Id, Reference = "PARA-011", CodeBarre = "3596200022334", NumeroLot = "LOT-2026-C2", Nom = "Vitamine D3 2000 UI (30ml)", Description = "Soutien immunitaire et capital osseux en gouttes.", PrixAchat = 42m, PrixVente = 72m, QuantiteStock = 21, SeuilAlerte = 6, DateExpiration = today.AddMonths(11) },
            new() { CategorieId = catComplements.Id, Reference = "PARA-012", CodeBarre = "3596200033445", NumeroLot = "LOT-2026-C3", Nom = "Oméga 3 EPA/DHA (90 capsules)", Description = "Acides gras essentiels pour la santé cardiovasculaire.", PrixAchat = 88m, PrixVente = 135m, QuantiteStock = 14, SeuilAlerte = 5, DateExpiration = today.AddDays(18) }
        };
        context.Produits.AddRange(produits);
        await context.SaveChangesAsync();

        // 7. Fournisseurs
        var f1 = new Fournisseur { Nom = "L'Oréal Dermocosmétique Maroc", Telephone = "0522304050", Email = "commandes@loreal-dermo.ma", Adresse = "Zone Industrielle Sidi Maarouf, Casablanca" };
        var f2 = new Fournisseur { Nom = "Laboratoires Pierre Fabre", Telephone = "0522405060", Email = "pro@pierrefabre.ma", Adresse = "Boulevard Massira Al Khadra, Casablanca" };
        var f3 = new Fournisseur { Nom = "NutriSanté Distribution", Telephone = "0537506070", Email = "appro@nutrisante.ma", Adresse = "Technopolis Sala Al Jadida, Rabat" };
        context.Fournisseurs.AddRange(f1, f2, f3);
        await context.SaveChangesAsync();

        // 8. Commandes fournisseurs
        var cmd1 = new CommandeFournisseur
        {
            FournisseurId = f1.Id,
            GerantId = gerant.Id,
            Reference = $"CMD-{DateTime.Today.Year}-001",
            DateCommande = today.AddDays(-5),
            DateReceptionPrevue = today.AddDays(2),
            Statut = StatutCommandeFournisseur.EnAttente,
            LignesCommande = new List<LigneCommandeFournisseur>
            {
                new() { ProduitId = produits[3].Id, QuantiteCommandee = 20, QuantiteRecue = 0, PrixUnitaireAchat = 125m },
                new() { ProduitId = produits[6].Id, QuantiteCommandee = 25, QuantiteRecue = 0, PrixUnitaireAchat = 62m }
            }
        };
        cmd1.CalculerTotal();

        var cmd2 = new CommandeFournisseur
        {
            FournisseurId = f2.Id,
            GerantId = gerant.Id,
            Reference = $"CMD-{DateTime.Today.Year}-002",
            DateCommande = today.AddDays(-14),
            DateReceptionPrevue = today.AddDays(-7),
            DateReceptionReelle = today.AddDays(-7),
            Statut = StatutCommandeFournisseur.Recue,
            LignesCommande = new List<LigneCommandeFournisseur>
            {
                new() { ProduitId = produits[2].Id, QuantiteCommandee = 15, QuantiteRecue = 15, PrixUnitaireAchat = 95m },
                new() { ProduitId = produits[7].Id, QuantiteCommandee = 12, QuantiteRecue = 12, PrixUnitaireAchat = 75m }
            }
        };
        cmd2.CalculerTotal();

        context.CommandesFournisseurs.AddRange(cmd1, cmd2);

        // 9. Ventes historiques et Factures
        var vente1 = new Vente
        {
            ClientId = client1.Id,
            VendeurId = vendeur1.Id,
            DateVente = DateTime.Now.AddDays(-6),
            Statut = StatutVente.Validee,
            LignesVente = new List<LigneVente>
            {
                new() { ProduitId = produits[0].Id, Quantite = 2, PrixUnitaire = 165m, RemisePourcentage = 10m },
                new() { ProduitId = produits[1].Id, Quantite = 1, PrixUnitaire = 195m, RemisePourcentage = 0m }
            }
        };
        vente1.CalculerTotal();
        var ht1 = Math.Round(vente1.MontantTotal / 1.20m, 2);
        vente1.Facture = new Facture
        {
            NumeroFacture = $"FAC-{DateTime.Today.Year}-0001",
            DateEmission = vente1.DateVente,
            MontantHT = ht1,
            TVA = Math.Round(vente1.MontantTotal - ht1, 2),
            MontantTTC = vente1.MontantTotal,
            ModePaiement = "Carte bancaire"
        };

        var vente2 = new Vente
        {
            ClientId = client2.Id,
            VendeurId = vendeur2.Id,
            DateVente = DateTime.Now.AddDays(-2),
            Statut = StatutVente.Validee,
            LignesVente = new List<LigneVente>
            {
                new() { ProduitId = produits[7].Id, Quantite = 2, PrixUnitaire = 115m, RemisePourcentage = 5m },
                new() { ProduitId = produits[9].Id, Quantite = 1, PrixUnitaire = 89m, RemisePourcentage = 0m }
            }
        };
        vente2.CalculerTotal();
        var ht2 = Math.Round(vente2.MontantTotal / 1.20m, 2);
        vente2.Facture = new Facture
        {
            NumeroFacture = $"FAC-{DateTime.Today.Year}-0002",
            DateEmission = vente2.DateVente,
            MontantHT = ht2,
            TVA = Math.Round(vente2.MontantTotal - ht2, 2),
            MontantTTC = vente2.MontantTotal,
            ModePaiement = "Espèces"
        };

        var vente3 = new Vente
        {
            ClientId = null, // client de passage
            VendeurId = vendeur1.Id,
            DateVente = DateTime.Now.AddHours(-5),
            Statut = StatutVente.Validee,
            LignesVente = new List<LigneVente>
            {
                new() { ProduitId = produits[10].Id, Quantite = 2, PrixUnitaire = 72m, RemisePourcentage = 0m }
            }
        };
        vente3.CalculerTotal();
        var ht3 = Math.Round(vente3.MontantTotal / 1.20m, 2);
        vente3.Facture = new Facture
        {
            NumeroFacture = $"FAC-{DateTime.Today.Year}-0003",
            DateEmission = vente3.DateVente,
            MontantHT = ht3,
            TVA = Math.Round(vente3.MontantTotal - ht3, 2),
            MontantTTC = vente3.MontantTotal,
            ModePaiement = "Espèces"
        };

        context.Ventes.AddRange(vente1, vente2, vente3);
        await context.SaveChangesAsync();
    }
}
