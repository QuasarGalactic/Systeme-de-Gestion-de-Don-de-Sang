/*
namespace SGDS.Server.Application.Interfaces;

using System;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Server.Domain.Logistique.Entities;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Transfusion.Entities;


public interface IRendezVousRepository : IRepository<RendezVous>
{
    // Méthode spécifique pour le Use Case UC-01-A
    Task<int> CountByCreneauAsync(Guid centreId, DateTime dateHeure, CancellationToken cancellationToken);

    // Méthode pour le Use Case de création de don
    Task<RendezVous?> GetByPlanificationIdAsync(Guid planificationId, CancellationToken cancellationToken);

    // Si UpdateAsync n'est pas dans IRepository<T>, il doit être déclaré ici 
    // pour être accessible dans les Handlers.
    Task UpdateAsync(RendezVous rendezVous, CancellationToken cancellationToken);
}
*/