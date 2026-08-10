
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.ValueObjects;

public class PersonneConfiguration : IEntityTypeConfiguration<Personne>
{
    public void Configure(EntityTypeBuilder<Personne> builder)
    {
        // Spécifie la création d'une table dédiée pour Personne (Stratégie TPT)
        builder.ToTable("Personne");

        builder.Property(p => p.Nom)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(p => p.Prenom)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(p => p.Cin)
               .HasMaxLength(20)
               .IsRequired(false);

        builder.Property(p => p.Nif)
               .HasMaxLength(20)
               .IsRequired(false);

        // --- ValueConverter pour Genre (Value Object <-> string) ---
        builder.Property(p => p.Genre)
               .HasConversion(
                   g => g.Value,                                // En BDD : enregistre "M" ou "F"
                   v => Genre.FromString(v))                    // Depuis la BDD : réhydrate le Value Object
               .HasMaxLength(20)
               .IsRequired();

        // --- ValueConverter pour GroupeSanguin (Value Object <-> string) ---
        builder.Property(p => p.GroupeSanguin)
               .HasConversion(
                   g => g != null ? g.Code : null,              // En BDD : enregistre "O+", "A-", etc.
                   v => string.IsNullOrWhiteSpace(v) ? null : GroupeSanguin.FromCode(v))
               .HasMaxLength(5)
               .IsRequired(false);

        builder.Property(p => p.LieuNaissance)
               .HasMaxLength(150)
               .IsRequired(false);

        builder.Property(p => p.DateNaissance)
               .IsRequired();

        // Index d'optimisation
        builder.HasIndex(p => p.Cin);
        builder.HasIndex(p => p.Nif);
    }
}