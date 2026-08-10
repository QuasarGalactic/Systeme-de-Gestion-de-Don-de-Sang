
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.ValueObjects;

public class PartenaireConfiguration : IEntityTypeConfiguration<Partenaire>
{
    public void Configure(EntityTypeBuilder<Partenaire> builder)
    {
        // Nom de la table de base (Stratégie TPT)
        builder.ToTable("Partenaire");

        // Clé Primaire
        builder.HasKey(p => p.Id);

        // Value Converter pour le Value Object TypePartenaire
        builder.Property(p => p.TypePartenaire)
               .HasConversion(
                   type => type.Valeur,
                   valeur => TypePartenaire.Creer(valeur))
               .HasColumnName("TypePartenaire")
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(p => p.Telephone)
               .HasMaxLength(30)
               .IsRequired(false);

        builder.Property(p => p.Email)
               .HasMaxLength(100)
               .IsRequired(false);

        builder.Property(p => p.Adresse)
               .HasMaxLength(200)
               .IsRequired(false);

        builder.Property(p => p.EstActif)
               .IsRequired()
               .HasDefaultValue(true);

        // --- RELATIONS 1:1 (COMPOSITION) ---
        // Expliciter les navigations inverses permet d'éviter la création des colonnes fantômes PartenaireId1

        builder.HasOne(p => p.Demandeur)
               .WithOne(d => d.Partenaire)
               .HasForeignKey<Demandeur>(d => d.PartenaireId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Donneur)
               .WithOne(d => d.Partenaire)
               .HasForeignKey<Donneur>(d => d.PartenaireId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}