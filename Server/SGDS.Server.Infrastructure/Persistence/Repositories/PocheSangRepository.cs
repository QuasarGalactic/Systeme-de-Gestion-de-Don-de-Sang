
namespace SGDS.Server.Infrastructure.Persistence.Repositories;

using System;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Prelevement.Entities;

public class PocheSangRepository : Repository<PocheSang, Guid>, IPocheSangRepository
{
    public PocheSangRepository(IApplicationDbContext context) : base(context)
    {
    }
}