
namespace SGDS.Server.Application.Common.Interfaces;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.ValueObjects;

public interface IProduitSanguinRepository : IRepository<ProduitSanguin, Guid>
{
    
}