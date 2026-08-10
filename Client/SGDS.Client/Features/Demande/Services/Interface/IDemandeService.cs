
namespace SGDS.Client.Features.Demande.Services.Interface;

using System;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Client.BaseServices;
using SGDS.Shared.Features.Demande.DTOs;
using SGDS.Shared.Features.Demande.Requests;
using SGDS.Shared.Features.Demande.Responses;

public interface IDemandeService : IBaseService<DemandeDto, CreateDemandeRequest, UpdateDemandeRequest, Guid>
{
}