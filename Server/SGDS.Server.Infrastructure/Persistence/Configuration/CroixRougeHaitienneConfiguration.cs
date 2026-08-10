
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Server.Domain.Donation.Entities;

public class CroixRougeHaitienneConfiguration : IEntityTypeConfiguration<CroixRougeHaitienne>
{
    public void Configure(EntityTypeBuilder<CroixRougeHaitienne> builder)
    {
        builder.ToTable("CroixRougeHaitienne");

        builder.HasKey(crh => crh.Id);

        builder.Property(crh => crh.NomSite)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(crh => crh.CodeCentre)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(crh => crh.Departement)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(crh => crh.EstActif)
               .IsRequired()
               .HasDefaultValue(true);

        // --- COMPOSITION : Relation 1-à-N vers CentrePrelevement ---
        builder.HasMany(crh => crh.CentresPrelevement)
               .WithOne(ct => ct.CroixRougeHaitienne)
               .HasForeignKey(ct => ct.CroixRougeHaitienneId)
               .OnDelete(DeleteBehavior.Cascade);

        // Binding du backing field privé '_centresPrelevement' pour EF Core
        builder.Metadata
               .FindNavigation(nameof(CroixRougeHaitienne.CentresPrelevement))?
               .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}