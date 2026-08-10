
namespace SGDS.Server.Application.Interfaces;

using System;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Server.Domain.Prelevement.Entities;

public interface ICentrePrelevementRepository : IRepository<CentrePrelevement, Guid>
{
    
}