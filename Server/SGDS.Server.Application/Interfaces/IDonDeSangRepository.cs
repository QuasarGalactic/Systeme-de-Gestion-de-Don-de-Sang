
namespace SGDS.Server.Application.Common.Interfaces;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Server.Domain.Donation.Entities;

public interface IDonDeSangRepository : IRepository<DonDeSang, Guid>
{
    
}