# Configuration de la base de données SQL Server

L'application utilise **Microsoft SQL Server** avec **Entity Framework Core Code First**.

## 1. Chaîne de connexion par défaut

Dans `src/ParapharmacieApp/appsettings.json` :

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ParapharmacieDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true;"
}
```

### Exemples d'adaptation

- **SQL Server Express** :
  ```json
  "Server=.\\SQLEXPRESS;Database=ParapharmacieDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true;"
  ```
- **SQL Server avec authentification SQL** :
  ```json
  "Server=localhost;Database=ParapharmacieDb;User Id=sa;Password=VotreMotDePasse;TrustServerCertificate=True;MultipleActiveResultSets=true;"
  ```

## 2. Création et mise à jour de la base

### Automatique (recommandé)
Au premier démarrage (`dotnet run` ou **F5** dans Visual Studio), `DbInitializer.InitializeAsync` appelle `context.Database.EnsureCreatedAsync()` pour créer immédiatement toutes les tables SQL Server, les contraintes et les index, puis insère les données initiales si la base est vide.

### Optionnel : Passer à EF Core Migrations
Les paquets `Microsoft.EntityFrameworkCore.Design` et `Microsoft.EntityFrameworkCore.Tools` sont déjà configurés dans `ParapharmacieApp.csproj`. Sur un poste sans restriction Application Control, vous pouvez créer une migration initiale avec :

```powershell
cd src/ParapharmacieApp
dotnet ef migrations add InitialCreate
dotnet ef database update
```
*(Pensez à supprimer d'abord l'ancienne base `ParapharmacieDb` créée via `EnsureCreatedAsync()` et à remplacer `EnsureCreatedAsync()` par `MigrateAsync()` dans `Data/DbInitializer.cs`.)*

## 3. Tables créées (modèle TPT fidèle au diagramme UML)

- `Utilisateurs` (classe abstraite de base)
- `Vendeurs` (hérite de `Utilisateurs`, FK/PK `Id`)
- `Gerants` (hérite de `Vendeurs`, FK/PK `Id`)
- `ClientsInternes` (hérite de `Utilisateurs`, FK/PK `Id`)
- `OffresFidelite`
- `ClientOffreFidelite` (table de jointure N..N)
- `Categories`
- `Produits` (index unique sur `Reference`, précision `decimal(18,2)`)
- `Ventes`
- `LignesVente`
- `Factures` (relation 1..1 unique avec `Ventes`, index unique sur `NumeroFacture`)
- `Fournisseurs`
- `CommandesFournisseurs` (index unique sur `Reference`)
- `LignesCommandeFournisseur`
