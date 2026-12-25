using Microsoft.EntityFrameworkCore;
using ParapharmacieApp.Models;

namespace ParapharmacieApp.Data;

public class ParapharmacieDbContext : DbContext
{
    public ParapharmacieDbContext(DbContextOptions<ParapharmacieDbContext> options)
        : base(options)
    {
    }

    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Vendeur> Vendeurs => Set<Vendeur>();
    public DbSet<Gerant> Gerants => Set<Gerant>();
    public DbSet<ClientInterne> ClientsInternes => Set<ClientInterne>();
    public DbSet<OffreFidelite> OffresFidelite => Set<OffreFidelite>();
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Produit> Produits => Set<Produit>();
    public DbSet<Vente> Ventes => Set<Vente>();
    public DbSet<LigneVente> LignesVente => Set<LigneVente>();
    public DbSet<Facture> Factures => Set<Facture>();
    public DbSet<Fournisseur> Fournisseurs => Set<Fournisseur>();
    public DbSet<CommandeFournisseur> CommandesFournisseurs => Set<CommandeFournisseur>();
    public DbSet<LigneCommandeFournisseur> LignesCommandeFournisseur => Set<LigneCommandeFournisseur>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Héritage TPT (Table-Per-Type) fidèle au diagramme de classes UML
        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.ToTable("Utilisateurs");
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Nom).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Prenom).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(150).IsRequired();
            entity.Property(u => u.MotDePasseHash).HasMaxLength(500).IsRequired();
            entity.Property(u => u.Telephone).HasMaxLength(30);
            entity.Ignore(u => u.NomComplet);
            entity.Ignore(u => u.RoleName);
        });

        modelBuilder.Entity<Vendeur>(entity =>
        {
            entity.ToTable("Vendeurs");
            entity.Property(v => v.Matricule).HasMaxLength(50).IsRequired();
            entity.HasIndex(v => v.Matricule).IsUnique();
        });

        modelBuilder.Entity<Gerant>(entity =>
        {
            entity.ToTable("Gerants");
            entity.Property(g => g.NiveauAcces).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<ClientInterne>(entity =>
        {
            entity.ToTable("ClientsInternes");
            entity.Property(c => c.Adresse).HasMaxLength(250).IsRequired();
        });

        // Relation N..N : ClientInterne <-> OffreFidelite ("bénéficie")
        modelBuilder.Entity<ClientInterne>()
            .HasMany(c => c.OffresFidelite)
            .WithMany(o => o.Clients)
            .UsingEntity<Dictionary<string, object>>(
                "ClientOffreFidelite",
                r => r.HasOne<OffreFidelite>().WithMany().HasForeignKey("OffreFideliteId").OnDelete(DeleteBehavior.Cascade),
                l => l.HasOne<ClientInterne>().WithMany().HasForeignKey("ClientInterneId").OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("ClientInterneId", "OffreFideliteId");
                    j.ToTable("ClientOffreFidelite");
                });

        modelBuilder.Entity<OffreFidelite>(entity =>
        {
            entity.ToTable("OffresFidelite");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Titre).HasMaxLength(150).IsRequired();
            entity.Property(o => o.Description).HasMaxLength(500);
            entity.Property(o => o.PourcentageRemise).HasPrecision(5, 2);
        });

        modelBuilder.Entity<Categorie>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Libelle).HasMaxLength(120).IsRequired();
            entity.HasIndex(c => c.Libelle).IsUnique();
            entity.Property(c => c.Description).HasMaxLength(400);
        });

        modelBuilder.Entity<Produit>(entity =>
        {
            entity.ToTable("Produits");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Reference).HasMaxLength(60).IsRequired();
            entity.HasIndex(p => p.Reference).IsUnique();
            entity.Property(p => p.CodeBarre).HasMaxLength(60);
            entity.Property(p => p.NumeroLot).HasMaxLength(60);
            entity.Property(p => p.Nom).HasMaxLength(150).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(600);
            entity.Property(p => p.PrixAchat).HasPrecision(18, 2);
            entity.Property(p => p.PrixVente).HasPrecision(18, 2);

            entity.HasOne(p => p.Categorie)
                .WithMany(c => c.Produits)
                .HasForeignKey(p => p.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Vente>(entity =>
        {
            entity.ToTable("Ventes");
            entity.HasKey(v => v.Id);
            entity.Property(v => v.MontantBrut).HasPrecision(18, 2);
            entity.Property(v => v.RemiseTotale).HasPrecision(18, 2);
            entity.Property(v => v.MontantTotal).HasPrecision(18, 2);
            entity.Property(v => v.Statut).HasMaxLength(40).IsRequired();

            // DeleteBehavior.Restrict évite les chemins de cascade multiples en SQL Server avec TPT
            entity.HasOne(v => v.Client)
                .WithMany(c => c.Ventes)
                .HasForeignKey(v => v.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(v => v.Vendeur)
                .WithMany(ve => ve.Ventes)
                .HasForeignKey(v => v.VendeurId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LigneVente>(entity =>
        {
            entity.ToTable("LignesVente");
            entity.HasKey(l => l.Id);
            entity.Property(l => l.PrixUnitaire).HasPrecision(18, 2);
            entity.Property(l => l.RemisePourcentage).HasPrecision(5, 2);

            entity.HasOne(l => l.Vente)
                .WithMany(v => v.LignesVente)
                .HasForeignKey(l => l.VenteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.Produit)
                .WithMany(p => p.LignesVente)
                .HasForeignKey(l => l.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Facture>(entity =>
        {
            entity.ToTable("Factures");
            entity.HasKey(f => f.Id);
            entity.Property(f => f.NumeroFacture).HasMaxLength(50).IsRequired();
            entity.HasIndex(f => f.NumeroFacture).IsUnique();
            entity.HasIndex(f => f.VenteId).IsUnique();
            entity.Property(f => f.MontantHT).HasPrecision(18, 2);
            entity.Property(f => f.TVA).HasPrecision(18, 2);
            entity.Property(f => f.MontantTTC).HasPrecision(18, 2);
            entity.Property(f => f.ModePaiement).HasMaxLength(50).IsRequired();

            entity.HasOne(f => f.Vente)
                .WithOne(v => v.Facture)
                .HasForeignKey<Facture>(f => f.VenteId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Fournisseur>(entity =>
        {
            entity.ToTable("Fournisseurs");
            entity.HasKey(f => f.Id);
            entity.Property(f => f.Nom).HasMaxLength(150).IsRequired();
            entity.Property(f => f.Telephone).HasMaxLength(30).IsRequired();
            entity.Property(f => f.Email).HasMaxLength(150).IsRequired();
            entity.Property(f => f.Adresse).HasMaxLength(250).IsRequired();
        });

        modelBuilder.Entity<CommandeFournisseur>(entity =>
        {
            entity.ToTable("CommandesFournisseurs");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Reference).HasMaxLength(60).IsRequired();
            entity.HasIndex(c => c.Reference).IsUnique();
            entity.Property(c => c.Statut).HasMaxLength(40).IsRequired();
            entity.Property(c => c.MontantTotal).HasPrecision(18, 2);

            entity.HasOne(c => c.Fournisseur)
                .WithMany(f => f.Commandes)
                .HasForeignKey(c => c.FournisseurId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Gerant)
                .WithMany(g => g.CommandesFournisseurs)
                .HasForeignKey(c => c.GerantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LigneCommandeFournisseur>(entity =>
        {
            entity.ToTable("LignesCommandeFournisseur");
            entity.HasKey(l => l.Id);
            entity.Property(l => l.PrixUnitaireAchat).HasPrecision(18, 2);

            entity.HasOne(l => l.CommandeFournisseur)
                .WithMany(c => c.LignesCommande)
                .HasForeignKey(l => l.CommandeFournisseurId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.Produit)
                .WithMany(p => p.LignesCommandeFournisseur)
                .HasForeignKey(l => l.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
