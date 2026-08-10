
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.ValueObjects;

public class AnalyseMedicaleConfiguration : IEntityTypeConfiguration<AnalyseMedicale>
{
    public void Configure(EntityTypeBuilder<AnalyseMedicale> builder)
    {
        builder.ToTable("AnalyseMedicale");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.CodeAnalyse)
            .HasMaxLength(50)
            .IsRequired();

        // Conversion fluide entre TypeAnalyse (VO) et string en base de données
        builder.Property(a => a.TypeAnalyse)
            .HasConversion(
                v => v.Valeur,               // Sauvegarde de la chaîne dans la colonne
                v => TypeAnalyse.Creer(v))   // Reconstruction de l'objet à la lecture
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.EstConforme)
            .IsRequired();

        builder.Property(a => a.DateAnalyse)
            .IsRequired();

        builder.Property(a => a.Remarques)
            .HasMaxLength(500);

        // Composition avec PocheSang (Cascade Delete)
        builder.HasOne(a => a.PocheSang)
            .WithMany(p => p.AnalysesMedicales)
            .HasForeignKey(a => a.PocheSangId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => a.CodeAnalyse)
            .IsUnique();

        builder.HasIndex(a => a.PocheSangId);
    }
}