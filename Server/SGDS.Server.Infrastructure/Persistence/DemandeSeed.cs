/*
namespace SGDS.Server.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using SGDS.Server.Domain.Transfusion.Entities;
using SGDS.Server.Domain.Identite.Entities;

using SGDS.Shared.ValueObjects;


public static class DemandeSeed
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {

        if (await context.Demande.AnyAsync())
            return;



        var demandeurs = new List<Demandeur>();


        // =====================================
        // 50 Personnes demandeurs
        // =====================================

        for (int i = 1; i <= 50; i++)
        {

            var personne = new Personne(

                nom: $"Nom{i}",

                prenom: $"Prenom{i}",

                email:
                    $"personne.demandeur{i}@sgds.ht",

                adresse:
                    $"Rue {i}, Port-au-Prince",

                telephone:
                    $"50937000{i:000}",


                dateNaissance:
                    DateTime.SpecifyKind(
                        new DateTime(
                            1980,
                            1,
                            (i % 28) + 1),
                        DateTimeKind.Utc),


                lieuNaissance:
                    "Haïti",


                genre:
                    i % 2 == 0
                    ? Genre.Feminin
                    : Genre.Masculin,


                cin:
                    $"CIN-{i:0000}",


                nif:
                    null
            );



            personne.DevenirDemandeur(
                $"DEM-P-{i:0000}"
            );



            context.Partenaire.Add(personne);



            demandeurs.Add(
                personne.ProfilDemandeur!
            );
        }





        // =====================================
        // 50 Organisations demandeurs
        // =====================================

        for (int i = 1; i <= 50; i++)
        {

            var organisation =
                new Organisation(

                    designation:
                        $"Centre Médical {i}",


                    email:
                        $"organisation.demandeur{i}@sgds.ht",


                    adresse:
                        $"Zone Industrielle {i}",


                    telephone:
                        $"50938000{i:000}",


                    sigle:
                        $"CM{i:000}",


                    numeroFiscal:
                        $"NF-{i:0000}",


                    typeOrganisation:
                        i % 3 == 0
                        ? TypeOrganisation.Clinique
                        : TypeOrganisation.Hopital
                );



            organisation.DevenirDemandeur(
                $"DEM-O-{i:0000}"
            );



            context.Partenaire.Add(
                organisation);



            demandeurs.Add(
                organisation.ProfilDemandeur!
            );
        }




        // Sauvegarde partenaires + rôles
        await context.SaveChangesAsync();





        // =====================================
        // Création de 1000 demandes
        // =====================================


        var groupes =
            new[]
            {
                "A+",
                "A-",
                "B+",
                "B-",
                "AB+",
                "AB-",
                "O+",
                "O-"
            };



        var random =
            new Random();



        for (int i = 1; i <= 1999; i++)
        {

            var demandeur =
                demandeurs[
                    random.Next(
                        demandeurs.Count)
                ];



            var groupe =
                new GroupeSanguin(
                    groupes[
                        random.Next(
                            groupes.Length)
                    ]);



            var demande =
                demandeur.CreerDemande(

                    groupe,

                    quantite:
                        random.Next(1, 10),

                    estUrgent:
                        random.Next(0, 100) < 20
                );



            context.Demande.Add(demande);
        }




        await context.SaveChangesAsync();

    }
}

*/