
namespace SGDS.Client.Features.CentrePrelevement.Services.Interface;

using System;
using SGDS.Client.BaseServices;
using SGDS.Shared.Features.CentrePrelevement.DTOs;
using SGDS.Shared.Features.CentrePrelevement.Requests;

public interface ICentrePrelevementService : IBaseService<CentrePrelevementDto, CreateCentrePrelevementRequest, UpdateCentrePrelevementRequest, Guid>
{
}