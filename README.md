# ParaHealth - Système de Gestion d'une Parapharmacie

Application web complète développée en **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core (Code First)** et **Microsoft SQL Server**, conçue fidèlement à partir du Cahier des Charges, du Diagramme de Cas d'Utilisation et du Diagramme de Classes UML.
[![Architecture diagram ](https://gitdiagram.com/marwaneproo/parahealth/diagram.png)](https://gitdiagram.com/marwaneproo/parahealth?utm_source=readme&utm_medium=picture)


![Architecture ParaHealth](./Architecture/parasante_architecture_a_z-details.jpg)

## Prérequis

- **.NET SDK** : `.NET 10.0` (testé avec `10.0.401`)
- **IDE** : Microsoft Visual Studio 2022 (17.12+ / 2026) ou Visual Studio Code
- **Base de données** : Microsoft SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) ou SQL Server Express / Standard

## Démarrage rapide (2 étapes)

> **Bonne nouvelle** : L'application crée automatiquement le schéma SQL Server (`EnsureCreatedAsync`) et initialise les données de démonstration au premier lancement (`DbInitializer.InitializeAsync`).

### Option A — Depuis Visual Studio
1. Ouvrez `ParapharmacieApp.sln`.
2. Appuyez sur **F5** (ou **Ctrl+F5**) pour lancer l'application. La base de données `ParapharmacieDb` sera créée et peuplée automatiquement.

### Option B — Depuis le terminal
```powershell
cd src/ParapharmacieApp
dotnet run
```
*(Optionnel — si vous préférez gérer les évolutions via EF Core Migrations sur votre poste : remplacez `EnsureCreatedAsync()` par `MigrateAsync()` dans `Data/DbInitializer.cs`, puis exécutez `dotnet ef migrations add InitialCreate` et `dotnet ef database update`.)*

Accédez ensuite à : `http://localhost:5210` (ou `https://localhost:7210`).

## Comptes de démonstration pré-configurés

| Rôle | E-mail | Mot de passe |
|---|---|---|
| **Gérant (Administrateur)** | `gerant@parapharmacie.ma` | `Admin@123` |
| **Vendeur (Magasinier)** | `vendeur@parapharmacie.ma` | `Vendeur@123` |
| **Client interne** | `client@parapharmacie.ma` | `Client@123` |

## Architecture du projet

```text
ParapharmacieApp/
├── ParapharmacieApp.sln
├── src/
│   └── ParapharmacieApp/
│       ├── Controllers/     # 12 contrôleurs MVC mappés aux cas d'utilisation
│       ├── Data/            # ParapharmacieDbContext (TPT) et DbInitializer
│       ├── Migrations/      # Migrations EF Core Code First SQL Server
│       ├── Models/          # 13 entités UML + ErrorViewModel
│       ├── Services/        # VenteService, CommandeFournisseurService, PdfInvoiceService
│       ├── ViewModels/      # Modèles dédiés aux formulaires et tableaux de bord
│       ├── Views/           # Vues Razor responsives (Bootstrap 5)
│       ├── wwwroot/         # CSS/JS personnalisés
│       ├── appsettings.json # Chaîne de connexion SQL Server configurable
│       └── Program.cs
├── README.md
├── DATABASE_SETUP.md
└── .gitignore
```

## Matrice de traçabilité (UML -> Code)

| Cas d'utilisation / Exigence | Classe(s) du domaine | Contrôleur | Base de données (SQL Server) |
|---|---|---|---|
| S'authentifier | `Utilisateur`, `Vendeur`, `Gerant`, `ClientInterne` | `AccountController` | `Utilisateurs`, `Vendeurs`, `Gerants`, `ClientsInternes` (TPT) |
| Gérer les produits (réf, lot, péremption) | `Produit` | `ProduitsController` | `Produits` |
| Gérer les catégories de produits | `Categorie` | `CategoriesController` | `Categories` |
| Suivre les niveaux de stock (alerte / seuil) | `Produit` | `ProduitsController`, `HomeController` | `Produits` |
| Enregistrer une vente + remise | `Vente`, `LigneVente`, `Produit` | `VentesController` | `Ventes`, `LignesVente` |
| Générer une facture (PDF) | `Facture` | `VentesController` (`FacturePdf`) | `Factures` |
| Annuler / retourner une vente (avoir) | `Vente`, `LigneVente`, `Produit` | `VentesController` (`Annuler`, `Retourner`) | `Ventes`, `Produits` |
| Enregistrer / gérer les clients | `ClientInterne` | `ClientsController` | `ClientsInternes` |
| Gérer les fournisseurs | `Fournisseur` | `FournisseursController` | `Fournisseurs` |
| Passer et suivre les commandes fournisseurs | `CommandeFournisseur`, `LigneCommandeFournisseur` | `CommandesFournisseursController` | `CommandesFournisseurs`, `LignesCommandeFournisseur` |
| Réceptionner les commandes fournisseurs | `CommandeFournisseur`, `LigneCommandeFournisseur`, `Produit` | `CommandesFournisseursController` (`Receptionner`) | `CommandesFournisseurs`, `Produits` |
| Gérer programme fidélité & offres | `OffreFidelite`, `ClientInterne` | `OffresFideliteController` | `OffresFidelite`, `ClientOffreFidelite` |
| Gérer comptes vendeurs & rapports / ventes | `Vendeur`, `Gerant`, `Vente` | `VendeursController` | `Vendeurs`, `Ventes` |
| Consulter catalogue (Client interne / public) | `Produit`, `Categorie` | `CatalogueController` | `Produits`, `Categories` |
| Consulter historique achats & points/offres | `ClientInterne`, `Vente`, `OffreFidelite` | `EspaceClientController` | `ClientsInternes`, `Ventes`, `OffresFidelite` |

## Fonctionnalités clés

- **Héritage UML TPT** fidèle en SQL Server (`Utilisateurs` → `Vendeurs` → `Gerants` et `ClientsInternes`).
- **Sécurité** : Cookie Authentication, hachage PBKDF2 (`PasswordHasher<Utilisateur>`), protection CSRF (`[ValidateAntiForgeryToken]`), autorisation par rôle (`Gerant`, `Vendeur`, `ClientInterne`).
- **Factures & Avoirs PDF réels** : générés dynamiquement en C# pur (`PdfInvoiceService`) avec support des accents français.
- **Transactions atomiques** pour les ventes, annulations/retours et réceptions partielles ou totales de commandes fournisseurs.
- **Interface moderne en français** avec Bootstrap 5, barre latérale responsive, KPIs et alertes visuelles (stock bas, rupture, péremption ≤ 30 j).
