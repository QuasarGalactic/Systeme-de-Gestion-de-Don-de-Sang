
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.ValueObjects;

public class OrganisationConfiguration : IEntityTypeConfiguration<Organisation>
{
    public void Configure(EntityTypeBuilder<Organisation> builder)
    {
        // Active la table dédiée "Organisation" pour la stratégie TPT
        builder.ToTable("Organisation");

        builder.Property(o => o.NomOrganisation)
               .IsRequired()
               .HasMaxLength(150);
       
       // Value Converter pour le Value Object TypeOrganisation
       builder.Property(o => o.TypeOrganisation)
               .HasConversion(
                   t => t.Value,
                   v => TypeOrganisation.FromString(v))
               .HasColumnName("TypeOrganisation")
               .IsRequired()
               .HasMaxLength(30);

        builder.Property(o => o.Nif)
               .HasMaxLength(20)
               .IsRequired(false);

        builder.Property(o => o.Sigle)
               .HasMaxLength(20)
               .IsRequired(false);

        builder.Property(o => o.NomResponsable)
               .HasMaxLength(150)
               .IsRequired(false);

        // Index pour accélérer les recherches par NIF
        builder.HasIndex(o => o.Nif);
    }
}