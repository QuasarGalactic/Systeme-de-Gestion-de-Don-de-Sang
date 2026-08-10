
namespace SGDS.Server.Infrastructure.Persistence.Repositories;

using System;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Domain.Identite.Entities;

public class OrganisationRepository : Repository<Organisation, Guid>, IOrganisationRepository
{
    public OrganisationRepository(IApplicationDbContext context) : base(context)
    {
    }
}