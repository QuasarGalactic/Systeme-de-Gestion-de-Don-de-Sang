/*
namespace SGDS.Client.Features.Demande.Services;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Client.BaseServices;
using SGDS.Shared.Features.Demande.DTOs;
using SGDS.Shared.Features.Demande.Requests;
using SGDS.Shared.Features.Demande.Responses;
using SGDS.Client.Features.Demande.Services.Interface;
using SGDS.Client.Services.Api.Generated;

public sealed class DemandeService : BaseService<DemandeDto, CreateDemandeRequest, UpdateDemandeRequest, Guid>, IDemandeService
{
    private readonly ISGDSApiClient _demandeApiClient;

    public DemandeService(ISGDSApiClient apiClient) : base(apiClient)
    {
        _demandeApiClient = apiClient;
    }

    public override async Task<ICollection<DemandeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await _demandeApiClient.Demande_GetAllAsync(cancellationToken);
        return result ?? new List<DemandeDto>();
    }

    public override async Task<DemandeDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _demandeApiClient.Demande_GetByIdAsync(id, cancellationToken);
        return result ?? throw new KeyNotFoundException($"Demande avec l'ID {id} introuvable.");
    }

    public override async Task<Guid> CreateAsync(CreateDemandeRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _demandeApiClient.Demande_CreateAsync(request, cancellationToken);
        return result.Id;
    }

    public override async Task UpdateAsync(Guid id, UpdateDemandeRequest request, CancellationToken cancellationToken = default)
    {
        await _demandeApiClient.Demande_UpdateAsync(id, request, cancellationToken);
    }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _demandeApiClient.Demande_DeleteAsync(id, cancellationToken);
    }

    public override Task<string> GetQrCodeAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(string.Empty);
    public override Task<byte[]> GetBarcodeAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(Array.Empty<byte>());
    public override Task<byte[]> GetPdfReportAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(Array.Empty<byte>());
    public override Task SaveSignatureAsync(Guid id, string signatureBase64, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public override Task<bool> VerifyBiometricAsync(Guid id, string biometricData, CancellationToken cancellationToken = default) => Task.FromResult(false);
}

*/