
namespace SGDS.Server.Application.Interfaces;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Server.Domain.Donation.Entities;

public interface IAnalyseMedicaleRepository : IRepository<AnalyseMedicale, Guid>
{
    
}