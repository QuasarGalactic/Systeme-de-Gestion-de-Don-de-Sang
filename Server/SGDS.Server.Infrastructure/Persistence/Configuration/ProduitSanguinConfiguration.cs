
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.ValueObjects;

public class ProduitSanguinConfiguration : IEntityTypeConfiguration<ProduitSanguin>
{
    public void Configure(EntityTypeBuilder<ProduitSanguin> builder)
    {
        // Nom de la table au singulier
        builder.ToTable("ProduitSanguin");

        // Clé Primaire
        builder.HasKey(ps => ps.Id);

        // Code Produit (Unique)
        builder.Property(ps => ps.CodeProduit)
               .IsRequired()
               .HasMaxLength(100);

        builder.HasIndex(ps => ps.CodeProduit)
               .IsUnique();

        // Value Converter pour TypeProduitSanguin (using Value / FromString)
        builder.Property(ps => ps.TypeProduit)
               .HasConversion(
                   t => t.Value,
                   valeur => TypeProduitSanguin.FromString(valeur))
               .HasColumnName("TypeProduit")
               .IsRequired()
               .HasMaxLength(50);

        // Value Converter pour GroupeSanguin hérité de PocheSang (using Code / FromCode)
        builder.Property(ps => ps.GroupeSanguin)
               .HasConversion(
                   g => g.Code,
                   code => GroupeSanguin.FromCode(code))
               .HasColumnName("GroupeSanguin")
               .IsRequired()
               .HasMaxLength(10);

        // Dates de péremption et préparation
        builder.Property(ps => ps.DatePreparation)
               .IsRequired();

        builder.Property(ps => ps.DateExpiration)
               .IsRequired();

        // Indexation FEFO (First Expired, First Out)
        builder.HasIndex(ps => ps.DateExpiration);

        // --- RELATION EN COMPOSITION DEPUIS POCHESANG ---
        builder.Property(ps => ps.PocheSangId)
               .IsRequired();

        builder.HasOne(ps => ps.PocheSang)
               .WithMany(p => p.ProduitsSanguins) // Fix: Alignement sur la propriété au pluriel
               .HasForeignKey(ps => ps.PocheSangId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}