
namespace SGDS.Server.Infrastructure.Persistence.Repositories;

using System;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Domain.Identite.Entities;

public class PartenaireRepository : Repository<Partenaire, Guid>, IPartenaireRepository
{
    public PartenaireRepository(IApplicationDbContext context) : base(context)
    {
    }
}