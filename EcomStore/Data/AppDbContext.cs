using EcomStore.Models;
using Microsoft.EntityFrameworkCore;

namespace EcomStore.Data;

/// <summary>
/// Contexte Entity Framework Core normalisé (8 entités) de la plateforme TechStore.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Produit> Produits => Set<Produit>();
    public DbSet<Commande> Commandes => Set<Commande>();
    public DbSet<LigneCommande> LignesCommandes => Set<LigneCommande>();
    public DbSet<Avis> Avis => Set<Avis>();
    public DbSet<Favori> Favoris => Set<Favori>();
    public DbSet<CodePromo> CodesPromo => Set<CodePromo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Nom).HasMaxLength(120).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(200).IsRequired();
            entity.Property(u => u.MotDePasseHash).HasMaxLength(500).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(30).IsRequired();
            entity.Property(u => u.Telephone).HasMaxLength(30);
            entity.Property(u => u.AdresseParDefaut).HasMaxLength(250);
            entity.Property(u => u.VilleParDefaut).HasMaxLength(80);
        });

        modelBuilder.Entity<Categorie>(entity =>
        {
            entity.HasIndex(c => c.Slug).IsUnique();
            entity.HasIndex(c => c.Nom).IsUnique();
            entity.Property(c => c.Nom).HasMaxLength(80).IsRequired();
            entity.Property(c => c.Slug).HasMaxLength(100).IsRequired();
            entity.Property(c => c.Description).HasMaxLength(260);
            entity.Property(c => c.Icone).HasMaxLength(40);
        });

        modelBuilder.Entity<Produit>(entity =>
        {
            entity.HasIndex(p => p.Sku).IsUnique();
            entity.HasIndex(p => p.CategorieId);
            entity.HasIndex(p => p.EstEnVedette);
            entity.Property(p => p.Sku).HasMaxLength(40).IsRequired();
            entity.Property(p => p.Nom).HasMaxLength(160).IsRequired();
            entity.Property(p => p.Slug).HasMaxLength(180);
            entity.Property(p => p.Marque).HasMaxLength(80).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(1500);
            entity.Property(p => p.Specifications).HasMaxLength(2500);
            entity.Property(p => p.ImageUrl).HasMaxLength(500);
            entity.Property(p => p.ImageGalerie).HasMaxLength(1500);
            entity.Property(p => p.Prix).HasPrecision(18, 2);
            entity.Property(p => p.PrixAncien).HasPrecision(18, 2);

            entity.HasOne(p => p.Categorie)
                .WithMany(c => c.Produits)
                .HasForeignKey(p => p.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CodePromo>(entity =>
        {
            entity.HasIndex(p => p.Code).IsUnique();
            entity.Property(p => p.Code).HasMaxLength(32).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(200);
            entity.Property(p => p.MontantMinimum).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Commande>(entity =>
        {
            entity.HasIndex(c => c.Reference).IsUnique();
            entity.HasIndex(c => c.DateCommande);
            entity.Property(c => c.Reference).HasMaxLength(32).IsRequired();
            entity.Property(c => c.Statut).HasMaxLength(30).IsRequired();
            entity.Property(c => c.SousTotal).HasPrecision(18, 2);
            entity.Property(c => c.Remise).HasPrecision(18, 2);
            entity.Property(c => c.FraisLivraison).HasPrecision(18, 2);
            entity.Property(c => c.Total).HasPrecision(18, 2);
            entity.Property(c => c.CodePromoUtilise).HasMaxLength(32);
            entity.Property(c => c.AdresseLivraison).HasMaxLength(250);
            entity.Property(c => c.Ville).HasMaxLength(80);
            entity.Property(c => c.Telephone).HasMaxLength(30);
            entity.Property(c => c.ModePaiement).HasMaxLength(60);
            entity.Property(c => c.NotesClient).HasMaxLength(400);

            entity.HasOne(c => c.Utilisateur)
                .WithMany(u => u.Commandes)
                .HasForeignKey(c => c.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.CodePromo)
                .WithMany()
                .HasForeignKey(c => c.CodePromoId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<LigneCommande>(entity =>
        {
            entity.Property(l => l.PrixUnitaire).HasPrecision(18, 2);

            entity.HasOne(l => l.Commande)
                .WithMany(c => c.Lignes)
                .HasForeignKey(l => l.CommandeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.Produit)
                .WithMany()
                .HasForeignKey(l => l.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Avis>(entity =>
        {
            entity.HasIndex(a => a.ProduitId);
            entity.Property(a => a.Titre).HasMaxLength(120).IsRequired();
            entity.Property(a => a.Commentaire).HasMaxLength(1000).IsRequired();

            entity.HasOne(a => a.Produit)
                .WithMany(p => p.Avis)
                .HasForeignKey(a => a.ProduitId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.Utilisateur)
                .WithMany(u => u.Avis)
                .HasForeignKey(a => a.UtilisateurId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Favori>(entity =>
        {
            entity.HasIndex(f => new { f.UtilisateurId, f.ProduitId }).IsUnique();

            entity.HasOne(f => f.Utilisateur)
                .WithMany(u => u.Favoris)
                .HasForeignKey(f => f.UtilisateurId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(f => f.Produit)
                .WithMany()
                .HasForeignKey(f => f.ProduitId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
