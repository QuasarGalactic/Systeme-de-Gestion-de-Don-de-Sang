
namespace SGDS.Server.Infrastructure.Persistence.Repositories;

using System;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Domain.Donation.Entities;

public class DonDeSangRepository : Repository<DonDeSang, Guid>, IDonDeSangRepository
{
    public DonDeSangRepository(IApplicationDbContext context) : base(context)
    {
    }
}