
namespace SGDS.Server.Application.Interfaces;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.ValueObjects;

/// <summary>
/// Contrat de persistance spécifique aux opérations métier sur les demandes de sang.
/// </summary>
/// 

/*
public interface IDemandeRepository : IRepository<Demande, Guid>
{
    
    Task<IReadOnlyList<Demande>> GetByDemandeurIdAsync(
        Guid demandeurId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Demande>> GetByGroupeSanguinAsync(
        GroupeSanguin groupe,
        CancellationToken cancellationToken = default);

        
}
*/