
namespace SGDS.Client.Features.CentrePrelevement.Services;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Client.BaseServices;
using SGDS.Shared.Features.CentrePrelevement.DTOs;
using SGDS.Shared.Features.CentrePrelevement.Requests;
using SGDS.Client.Features.CentrePrelevement.Services.Interface;
using SGDS.Client.Services.Api.Generated;

public sealed class CentrePrelevementService : BaseService<CentrePrelevementDto, CreateCentrePrelevementRequest, UpdateCentrePrelevementRequest, Guid>, ICentrePrelevementService
{
    private readonly ISGDSApiClient _centreTransfusionApiClient;

    public CentrePrelevementService(ISGDSApiClient apiClient) : base(apiClient)
    {
        _centreTransfusionApiClient = apiClient;
    }

    public override async Task<ICollection<CentrePrelevementDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await _centreTransfusionApiClient.CentrePrelevement_GetAllAsync(cancellationToken);
        return result ?? new List<CentrePrelevementDto>();
    }

    public override async Task<CentrePrelevementDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _centreTransfusionApiClient.CentrePrelevement_GetByIdAsync(id, cancellationToken);
        return result ?? throw new KeyNotFoundException($"CentrePrelevement avec l'ID {id} introuvable.");
    }

    public override async Task<Guid> CreateAsync(CreateCentrePrelevementRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _centreTransfusionApiClient.CentrePrelevement_CreateAsync(request, cancellationToken);
        return result.Id;
    }

    public override async Task UpdateAsync(Guid id, UpdateCentrePrelevementRequest request, CancellationToken cancellationToken = default)
    {
        await _centreTransfusionApiClient.CentrePrelevement_UpdateAsync(id, request, cancellationToken);
    }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _centreTransfusionApiClient.CentrePrelevement_DeleteAsync(id, cancellationToken);
    }

    public override Task<string> GetQrCodeAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(string.Empty);
    public override Task<byte[]> GetBarcodeAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(Array.Empty<byte>());
    public override Task<byte[]> GetPdfReportAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(Array.Empty<byte>());
    public override Task SaveSignatureAsync(Guid id, string signatureBase64, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public override Task<bool> VerifyBiometricAsync(Guid id, string biometricData, CancellationToken cancellationToken = default) => Task.FromResult(false);
}