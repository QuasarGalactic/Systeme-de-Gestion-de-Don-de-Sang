
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.ValueObjects;


public class DonDeSangConfiguration : IEntityTypeConfiguration<DonDeSang>
{
    public void Configure(EntityTypeBuilder<DonDeSang> builder)
    {
        // Nom de la table au singulier
        builder.ToTable("DonDeSang");

        // Clé Primaire
        builder.HasKey(d => d.Id);

        // Propriétés scalaires
        builder.Property(d => d.DateDon)
               .IsRequired();

        builder.Property(d => d.QuantitePreleveeMl)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        // Value Converter utilisant FromValue pour StatutDonDeSang
        builder.Property(d => d.Statut)
               .HasConversion(
                   s => s.Value,
                   code => StatutDonDeSang.FromValue(code))
               .HasColumnName("Statut")
               .IsRequired()
               .HasMaxLength(50);

        // --- RELATION N:1 AVEC DONNEUR ---
        builder.Property(d => d.DonneurId)
               .IsRequired();

        builder.HasOne(d => d.Donneur)
               .WithMany(donneur => donneur.HistoriqueDonDeSang)
               .HasForeignKey(d => d.DonneurId)
               .OnDelete(DeleteBehavior.Restrict);

        // --- RELATION N:1 AVEC CENTRE DE TRANSFUSION ---
        builder.Property(d => d.CentrePrelevementId)
               .IsRequired();

        builder.HasOne(d => d.CentrePrelevement)
               .WithMany()
               .HasForeignKey(d => d.CentrePrelevementId)
               .OnDelete(DeleteBehavior.Restrict);

        // --- RELATION 1:1 AVEC POCHE DE SANG ---
        builder.HasOne(d => d.PocheSang)
               .WithOne(p => p.DonDeSang)
               .HasForeignKey<PocheSang>(p => p.DonDeSangId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}