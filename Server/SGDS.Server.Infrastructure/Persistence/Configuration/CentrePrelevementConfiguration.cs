
namespace SGDS.Server.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.ValueObjects;

public class CentrePrelevementConfiguration : IEntityTypeConfiguration<CentrePrelevement>
{
    public void Configure(EntityTypeBuilder<CentrePrelevement> builder) 
    {
        // Nom de la table (au singulier)
        builder.ToTable("CentrePrelevement");

        // Clé Primaire
        builder.HasKey(ct => ct.Id);

        // Propriétés simples
        builder.Property(ct => ct.NomCentrePrelevement)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(ct => ct.EstActif)
               .IsRequired()
               .HasDefaultValue(true);

        // --- MAPPING DU VALUE OBJECT CoordonneesContact ---
        builder.OwnsOne(ct => ct.Contact, contactBuilder =>
        {
            contactBuilder.Property(c => c.Telephone)
                          .HasColumnName("Telephone")
                          .HasMaxLength(30)
                          .IsRequired(false);

            contactBuilder.Property(c => c.Email)
                          .HasColumnName("Email")
                          .HasMaxLength(100)
                          .IsRequired(false);

            contactBuilder.Property(c => c.Adresse)
                          .HasColumnName("Adresse")
                          .HasMaxLength(200)
                          .IsRequired(false);
        });

        // Charger systématiquement le Value Object Contact lors des requêtes
        builder.Navigation(ct => ct.Contact)
               .IsRequired(false);

        // --- MAPPING DES VALUE OBJECTS (Value Converters) ---
        builder.Property(ct => ct.CodeCentrePrelevement)
               .HasConversion(
                   code => code.Valeur,
                   valeur => CodeCentrePrelevement.Creer(valeur))
               .HasColumnName("CodeCentrePrelevement")
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(ct => ct.TypeCentre)
               .HasConversion(
                   type => type.Valeur,
                   valeur => TypeCentrePrelevement.Creer(valeur))
               .HasColumnName("TypeCentrePrelevement")
               .IsRequired()
               .HasMaxLength(20);

        // Index d'unicité sur le code du centre
        builder.HasIndex(ct => ct.CodeCentrePrelevement)
               .IsUnique();

        // --- COMPOSITION : Relation enfant avec CroixRougeHaitienne ---
        builder.Property(ct => ct.CroixRougeHaitienneId)
               .IsRequired();

        builder.HasOne(ct => ct.CroixRougeHaitienne)
               .WithMany(crh => crh.CentresPrelevement)
               .HasForeignKey(ct => ct.CroixRougeHaitienneId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);

       builder.Navigation(ct => ct.Contact)
       .IsRequired();
       
    }
}