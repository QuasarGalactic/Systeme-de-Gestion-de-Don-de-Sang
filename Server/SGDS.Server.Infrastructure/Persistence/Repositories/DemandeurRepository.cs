
namespace SGDS.Server.Infrastructure.Persistence.Repositories;

using System;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Domain.Identite.Entities;

public class DemandeurRepository : Repository<Demandeur, Guid>, IDemandeurRepository
{
    public DemandeurRepository(IApplicationDbContext context) : base(context)
    {
    }
}