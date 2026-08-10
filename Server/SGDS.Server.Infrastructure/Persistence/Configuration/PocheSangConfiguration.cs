
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.ValueObjects;

public class PocheSangConfiguration : IEntityTypeConfiguration<PocheSang>
{
    public void Configure(EntityTypeBuilder<PocheSang> builder)
    {
        // Nom de la table au singulier
        builder.ToTable("PocheSang");

        // Clé Primaire
        builder.HasKey(p => p.Id);

        // Numéro de poche (Unique)
        builder.Property(p => p.NumeroPoche)
               .IsRequired()
               .HasMaxLength(50);

        builder.HasIndex(p => p.NumeroPoche)
               .IsUnique();

        // Conversion du Value Object GroupeSanguin
        builder.Property(p => p.GroupeSanguin)
               .HasConversion(
                   g => g.Code,
                   code => GroupeSanguin.FromCode(code))
               .HasColumnName("GroupeSanguin")
               .IsRequired()
               .HasMaxLength(10);

        // Conversion du Value Object StatutPoche
        builder.Property(p => p.Statut)
               .HasConversion(
                   s => s.Value,
                   valeur => StatutPoche.FromValue(valeur))
               .HasColumnName("Statut")
               .IsRequired()
               .HasMaxLength(50);

        // --- RELATION 1:1 AVEC DON DE SANG ---
        builder.Property(p => p.DonDeSangId)
               .IsRequired();

        builder.HasIndex(p => p.DonDeSangId)
               .IsUnique();

        builder.HasOne(p => p.DonDeSang)
               .WithOne(d => d.PocheSang)
               .HasForeignKey<PocheSang>(p => p.DonDeSangId)
               .OnDelete(DeleteBehavior.Cascade);

        // --- RELATION EN COMPOSITION (1:N) VERS PRODUIT SANGUIN ---
        builder.HasMany(p => p.ProduitsSanguins)
               .WithOne(ps => ps.PocheSang)
               .HasForeignKey(ps => ps.PocheSangId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);

        // Accès via le champ privé _produitsSanguins pour respecter l'encapsulation DDD
        builder.Navigation(p => p.ProduitsSanguins)
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}