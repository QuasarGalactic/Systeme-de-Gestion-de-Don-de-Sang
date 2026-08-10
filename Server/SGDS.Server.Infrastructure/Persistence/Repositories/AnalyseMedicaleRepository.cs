
namespace SGDS.Server.Infrastructure.Persistence.Repositories;

using System;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Domain.Prelevement.Entities;

public class AnalyseMedicaleRepository : Repository<AnalyseMedicale, Guid>, IAnalyseMedicaleRepository
{
    public AnalyseMedicaleRepository(IApplicationDbContext context) : base(context)
    {
    }
}