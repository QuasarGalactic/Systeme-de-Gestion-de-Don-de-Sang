/*
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SGDS.Server.Domain.Transfusion.Entities;

using SGDS.Shared.ValueObjects;

public sealed class DemandeConfiguration : IEntityTypeConfiguration<Demande>
{
    public void Configure(EntityTypeBuilder<Demande> builder)
    {
        builder.ToTable("demande");

        builder.HasKey(d => d.Id);

        builder.HasOne(d => d.Demandeur)
            .WithMany()
            .HasForeignKey(d => d.DemandeurId)
            .HasConstraintName("FK_Demande_Demandeur")
            .OnDelete(DeleteBehavior.Restrict);

        var groupeConverter = new ValueConverter<GroupeSanguin, string>(
            groupe => groupe.Code,
            code => GroupeSanguin.FromCode(code));

        var groupeComparer = new ValueComparer<GroupeSanguin>(
            (g1, g2) => g1 != null && g2 != null && g1.Code == g2.Code,
            g => g.Code.GetHashCode(),
            g => GroupeSanguin.FromCode(g.Code));

        builder.Property(d => d.GroupeSanguin)
            .HasConversion(groupeConverter)
            .Metadata.SetValueComparer(groupeComparer);

        builder.Property(d => d.GroupeSanguin)
            .HasColumnName("groupe_sanguin")
            .HasMaxLength(5)
            .IsRequired();

        builder.Property(d => d.Statut)
            .HasConversion(
                statut => statut.Value,
                value => StatutDemande.FromValue(value))
            .HasColumnName("statut")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.Quantite)
            .HasColumnName("quantite")
            .IsRequired();

        builder.Property(d => d.EstUrgent)
            .HasColumnName("est_urgent")
            .IsRequired();

        builder.Property(d => d.DateSoumission)
            .HasColumnName("date_soumission")
            .IsRequired();

        builder.HasMany(d => d.ProduitSanguins)
            .WithOne()
            .HasForeignKey(p => p.DemandeId)
            .HasConstraintName("FK_ProduitSanguinDemande_Demande")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(d => d.ProduitSanguins)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(d => d.DemandeurId)
            .HasDatabaseName("IX_demande_demandeur_id");

        builder.HasIndex(d => d.DateSoumission)
            .HasDatabaseName("IX_demande_date_soumission");

        builder.HasIndex(d => d.GroupeSanguin)
            .HasDatabaseName("IX_demande_groupe_sanguin");
    }
}

*/