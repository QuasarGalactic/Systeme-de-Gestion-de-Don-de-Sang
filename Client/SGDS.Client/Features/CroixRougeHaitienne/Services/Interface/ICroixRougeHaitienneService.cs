
namespace SGDS.Client.Features.CroixRougeHaitienne.Services.Interface;

using System;
using SGDS.Client.BaseServices;
using SGDS.Shared.Features.CroixRougeHaitienne.DTOs;
using SGDS.Shared.Features.CroixRougeHaitienne.Requests;

public interface ICroixRougeHaitienneService : IBaseService<CroixRougeHaitienneDto, CreateCroixRougeHaitienneRequest, UpdateCroixRougeHaitienneRequest, Guid>
{
}