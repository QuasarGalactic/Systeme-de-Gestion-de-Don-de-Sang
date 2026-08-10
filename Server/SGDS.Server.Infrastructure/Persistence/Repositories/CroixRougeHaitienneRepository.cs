
namespace SGDS.Server.Infrastructure.Persistence.Repositories;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Application.Interfaces;

using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Prelevement.Entities;


public class CroixRougeHaitienneRepository : Repository<CroixRougeHaitienne, Guid>, ICroixRougeHaitienneRepository
{
    public CroixRougeHaitienneRepository(IApplicationDbContext context) : base(context)
    {
        
    }

}