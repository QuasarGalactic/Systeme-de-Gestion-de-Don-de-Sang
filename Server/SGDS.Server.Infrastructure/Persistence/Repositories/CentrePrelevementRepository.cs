
namespace SGDS.Server.Infrastructure.Persistence.Repositories;

using System;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Domain.Prelevement.Entities;

public class CentrePrelevementRepository : Repository<CentrePrelevement, Guid>, ICentrePrelevementRepository
{
    public CentrePrelevementRepository(IApplicationDbContext context) : base(context)
    {
    }
}