
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.ValueObjects;

public class DonneurConfiguration : IEntityTypeConfiguration<Donneur>
{
    public void Configure(EntityTypeBuilder<Donneur> builder)
    {
        // Nom de la table
        builder.ToTable("Donneur");

        // Clé Primaire
        builder.HasKey(d => d.Id);

        // Code unique du donneur
        builder.Property(d => d.CodeDonneur)
               .IsRequired()
               .HasMaxLength(50);

        builder.HasIndex(d => d.CodeDonneur)
               .IsUnique();

        // Value Converter pour le Value Object GroupeSanguin
        builder.Property(d => d.GroupeSanguin)
               .HasConversion(
                   g => g.Code,
                   code => GroupeSanguin.FromCode(code))
               .HasColumnName("GroupeSanguin")
               .IsRequired()
               .HasMaxLength(5);

        builder.Property(d => d.EstEligible)
               .IsRequired()
               .HasDefaultValue(true);

        builder.Property(d => d.DateDernierDon)
               .IsRequired(false);

        // --- RELATION 1:1 EN COMPOSITION AVEC PARTENAIRE ---
        builder.Property(d => d.PartenaireId)
               .IsRequired();

        // Index d'unicité sur la FK pour expliciter la contrainte 1:1 en BDD
        builder.HasIndex(d => d.PartenaireId)
               .IsUnique();

        builder.HasOne(d => d.Partenaire)
               .WithOne() // Ou .WithOne(p => p.Donneur) si la navigation inverse existe dans Partenaire
               .HasForeignKey<Donneur>(d => d.PartenaireId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade); // Suppression en cascade (Composition)

        // --- RELATION 1:N VERS HISTORIQUE DON DE SANG ---
        builder.HasMany(d => d.HistoriqueDonDeSang)
               .WithOne(don => don.Donneur)
               .HasForeignKey(don => don.DonneurId)
               .OnDelete(DeleteBehavior.Restrict);

        // Map le backing field privé _historiqueDonDeSang pour respecter l'encapsulation DDD
        builder.Navigation(d => d.HistoriqueDonDeSang)
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}