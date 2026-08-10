
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Identite.Entities;

public class DemandeurConfiguration : IEntityTypeConfiguration<Demandeur>
{
    public void Configure(EntityTypeBuilder<Demandeur> builder)
    {
        // Nom de la table
        builder.ToTable("Demandeur");

        // Clé Primaire
        builder.HasKey(d => d.Id);

        // Code unique du demandeur
        builder.Property(d => d.CodeDemandeur)
               .IsRequired()
               .HasMaxLength(50);

        builder.HasIndex(d => d.CodeDemandeur)
               .IsUnique();

        builder.Property(d => d.RaisonDemande)
               .HasMaxLength(250)
               .IsRequired(false);

        builder.Property(d => d.EstPrioritaire)
               .IsRequired()
               .HasDefaultValue(false);

        // --- RELATION 1:1 EN COMPOSITION AVEC PARTENAIRE ---
        builder.Property(d => d.PartenaireId)
               .IsRequired();

        // Index d'unicité sur la FK pour expliciter la contrainte 1:1 au niveau BDD
        builder.HasIndex(d => d.PartenaireId)
               .IsUnique();

        builder.HasOne(d => d.Partenaire)
               .WithOne() // Ou .WithOne(p => p.Demandeur) si la navigation inverse existe dans Partenaire
               .HasForeignKey<Demandeur>(d => d.PartenaireId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade); // Suppression en cascade (Composition)
    }
}