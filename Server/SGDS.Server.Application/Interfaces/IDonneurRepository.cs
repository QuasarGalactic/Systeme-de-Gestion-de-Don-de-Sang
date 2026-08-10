
namespace SGDS.Server.Application.Interfaces;

using System;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Server.Domain.Donation.Entities;

public interface IDonneurRepository : IRepository<Donneur, Guid>
{
    
}