/*
namespace SGDS.Server.Infrastructure.Persistence.Repositories;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Domain.Transfusion.Entities;
using SGDS.Shared.ValueObjects;

public class DemandeRepository : Repository<Demande, Guid>, IDemandeRepository
{
    public DemandeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Demande>> GetByDemandeurIdAsync(
        Guid demandeurId, 
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(d => d.DemandeurId == demandeurId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Demande>> GetByGroupeSanguinAsync(
        GroupeSanguin groupe, 
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(d => d.GroupeSanguin == groupe)
            .ToListAsync(cancellationToken);
    }
}

*/