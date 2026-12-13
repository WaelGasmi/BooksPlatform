using MediaLib.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Data;

public sealed class MediaLibDbContext(DbContextOptions<MediaLibDbContext> options)
    : IdentityDbContext<Utilisateur>(options)
{
    public DbSet<Livre> Livres => Set<Livre>();
    public DbSet<Auteur> Auteurs => Set<Auteur>();
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Emprunt> Emprunts => Set<Emprunt>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Livre>(e =>
        {
            e.Property(x => x.Titre).HasMaxLength(250).IsRequired();
            e.Property(x => x.ISBN).HasMaxLength(20).IsRequired();
            e.Property(x => x.Resume).HasMaxLength(4000);
            e.Property(x => x.CouvertureUrl).HasMaxLength(1000);
            e.HasIndex(x => x.ISBN).IsUnique();

            e.HasOne(x => x.Auteur)
                .WithMany(a => a.Livres)
                .HasForeignKey(x => x.AuteurId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Categorie)
                .WithMany(c => c.Livres)
                .HasForeignKey(x => x.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Auteur>(e =>
        {
            e.Property(x => x.Nom).HasMaxLength(120).IsRequired();
            e.Property(x => x.Prenom).HasMaxLength(120).IsRequired();
            e.Property(x => x.Biographie).HasMaxLength(3000);
        });

        builder.Entity<Categorie>(e =>
        {
            e.Property(x => x.Libelle).HasMaxLength(120).IsRequired();
            e.HasIndex(x => x.Libelle).IsUnique();
        });

        builder.Entity<Emprunt>(e =>
        {
            e.HasOne(x => x.Livre)
                .WithMany(l => l.Emprunts)
                .HasForeignKey(x => x.LivreId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Utilisateur)
                .WithMany(u => u.Emprunts)
                .HasForeignKey(x => x.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.UtilisateurId, x.DateRetourEffective });
            e.HasIndex(x => new { x.LivreId, x.DateRetourEffective });
        });

        builder.Entity<RefreshToken>(e =>
        {
            e.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
            e.HasIndex(x => x.TokenHash).IsUnique();
            e.HasOne(x => x.Utilisateur)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(x => x.UtilisateurId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
