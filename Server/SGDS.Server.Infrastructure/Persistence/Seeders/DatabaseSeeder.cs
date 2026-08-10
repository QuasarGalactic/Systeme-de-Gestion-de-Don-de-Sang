/*
namespace SGDS.Server.Infrastructure.Persistence.Seeders;

using Microsoft.EntityFrameworkCore;

using SGDS.Server.Domain.Identite.Entities;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Transfusion.Entities;

using SGDS.Shared.ValueObjects;


public sealed class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;


    public DatabaseSeeder(
        ApplicationDbContext context)
    {
        _context = context;
    }



    public async Task SeedAsync()
    {
        await _context.Database
            .MigrateAsync();



        if (await _context.Partenaire.AnyAsync())
            return;



        // =====================================
        // Croix Rouge Haïtienne
        // =====================================

        var croixRouge =
            new CroixRougeHaitienne(
                "Port-au-Prince");



        await _context.CroixRougeHaitienne
            .AddAsync(croixRouge);



        // =====================================
        // Commune
        // =====================================

        var commune =
            new Commune(
                "Port-au-Prince",
                "Ouest");



        // =====================================
        // Centre Prélèvement
        // =====================================

        var centre =
            new CentrePrelevement(
                croixRouge.Id,
                "Centre National",
                "Rue Capois",
                "Port-au-Prince",
                commune,
                "50940000000",
                "contact@sgds.ht",
                TypeCentrePrelevement.Fixe);



        croixRouge
            .AjouterCentrePrelevement(centre);



        await _context.CentrePrelevement
            .AddAsync(centre);



        await _context.SaveChangesAsync();



        await SeedPartenairesAsync(croixRouge);



        await SeedDemandesAsync();

    }







    private async Task SeedPartenairesAsync(
        CroixRougeHaitienne croixRouge)
    {

        var partenaires =
            new List<Partenaire>();


        var demandeurs =
            new List<Demandeur>();


        Random random = new();



        for(int i = 1; i <= 2500; i++)
        {

            Partenaire partenaire;



            if(i % 3 == 0)
            {
                // ==========================
                // Organisation
                // ==========================

                partenaire =
                    new Organisation(
                        $"Organisation {i}",
                        $"Rue Organisation {i}",
                        $"organisation{i}@sgds.ht",
                        "50940000000",
                        $"ORG-{i}",
                        $"NIF-{i}",
                        TypeOrganisation.Hopital);
            }
            else
            {
                // ==========================
                // Personne physique
                // ==========================

                partenaire =
                    new Personne(
                        $"Nom{i}",
                        $"Prenom{i}",
                        $"Rue {i}",
                        "50940000000",
                        $"personne{i}@sgds.ht",
                        new DateTime(
                            1990,
                            1,
                            1),
                        "Port-au-Prince",
                        Genre.Masculin,
                        $"CIN-{i}",
                        $"NIF-{i}");
            }



            croixRouge
                .AjouterPartenaire(partenaire);



            partenaires.Add(partenaire);



            // ================================
            // 40% deviennent demandeurs
            // ================================

            if(random.Next(100) < 40)
            {

                var demandeur =
                    new Demandeur(
                        partenaire.Id,
                        $"MAT-{i}");


                demandeurs.Add(demandeur);

            }

        }



        await _context.Partenaire
            .AddRangeAsync(partenaires);



        await _context.Demandeur
            .AddRangeAsync(demandeurs);



        await _context.SaveChangesAsync();

    }








    private async Task SeedDemandesAsync()
    {

        var demandeurs =
            await _context.Demandeur
                .ToListAsync();



        if(!demandeurs.Any())
            return;



        Random random = new();



        var groupes =
            GroupeSanguin.Liste
                .Select(code =>
                    new GroupeSanguin(code))
                .ToList();



        var demandes =
            new List<Demande>();



        for(int i = 1; i <= 5000; i++)
        {

            var demandeur =
                demandeurs[
                    random.Next(
                        demandeurs.Count)
                ];



            var groupe =
                groupes[
                    random.Next(
                        groupes.Count)
                ];



            var demande =
                new Demande(
                    demandeur.Id,
                    groupe,
                    random.Next(1, 6),
                    random.Next(100) < 15);



            demandes.Add(demande);

        }



        await _context.Demande
            .AddRangeAsync(demandes);



        await _context.SaveChangesAsync();

    }

}

*/