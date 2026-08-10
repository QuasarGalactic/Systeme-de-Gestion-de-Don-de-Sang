
namespace SGDS.Client.Features.CroixRougeHaitienne.Services;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Client.BaseServices;
using SGDS.Shared.Features.CroixRougeHaitienne.DTOs;
using SGDS.Shared.Features.CroixRougeHaitienne.Requests;
using SGDS.Client.Features.CroixRougeHaitienne.Services.Interface;
using SGDS.Client.Services.Api.Generated;

public sealed class CroixRougeHaitienneService : BaseService<CroixRougeHaitienneDto, CreateCroixRougeHaitienneRequest, UpdateCroixRougeHaitienneRequest, Guid>, ICroixRougeHaitienneService
{
    private readonly ISGDSApiClient _croixRougeHaitienneApiClient;

    public CroixRougeHaitienneService(ISGDSApiClient apiClient) : base(apiClient)
    {
        _croixRougeHaitienneApiClient = apiClient;
    }

    public override async Task<ICollection<CroixRougeHaitienneDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await _croixRougeHaitienneApiClient.CroixRougeHaitienne_GetAllAsync(cancellationToken);
        return result ?? new List<CroixRougeHaitienneDto>();
    }

    public override async Task<CroixRougeHaitienneDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _croixRougeHaitienneApiClient.CroixRougeHaitienne_GetByIdAsync(id, cancellationToken);
        return result ?? throw new KeyNotFoundException($"Centre CroixRougeHaitienne avec l'ID {id} introuvable.");
    }

    public override async Task<Guid> CreateAsync(CreateCroixRougeHaitienneRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _croixRougeHaitienneApiClient.CroixRougeHaitienne_CreateAsync(request, cancellationToken);
        return result.Id;
    }

    public override async Task UpdateAsync(Guid id, UpdateCroixRougeHaitienneRequest request, CancellationToken cancellationToken = default)
    {
        await _croixRougeHaitienneApiClient.CroixRougeHaitienne_UpdateAsync(id, request, cancellationToken);
    }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _croixRougeHaitienneApiClient.CroixRougeHaitienne_DeleteAsync(id, cancellationToken);
    }

    public override Task<string> GetQrCodeAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(string.Empty);
    public override Task<byte[]> GetBarcodeAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(Array.Empty<byte>());
    public override Task<byte[]> GetPdfReportAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(Array.Empty<byte>());
    public override Task SaveSignatureAsync(Guid id, string signatureBase64, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public override Task<bool> VerifyBiometricAsync(Guid id, string biometricData, CancellationToken cancellationToken = default) => Task.FromResult(false);
}