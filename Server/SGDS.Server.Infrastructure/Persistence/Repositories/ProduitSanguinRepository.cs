
namespace SGDS.Server.Infrastructure.Persistence.Repositories;

using System;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Prelevement.Entities;

public class ProduitSanguinRepository : Repository<ProduitSanguin, Guid>, IProduitSanguinRepository
{
    public ProduitSanguinRepository(IApplicationDbContext context) : base(context)
    {
    }
}