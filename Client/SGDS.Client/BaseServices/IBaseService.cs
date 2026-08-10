
namespace SGDS.Client.BaseServices;

using MudBlazor;
using SGDS.Client.Services.Api.Generated;

using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

public interface IBaseService<TEntity, TCreateRequest, TUpdateRequest, TKey> 
    where TEntity : class
{
    Task<ICollection<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);
    Task<TKey> CreateAsync(TCreateRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(TKey id, TUpdateRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(TKey id, CancellationToken cancellationToken = default);
    
    Task<string> GetQrCodeAsync(TKey id, CancellationToken cancellationToken = default);
    Task<byte[]> GetBarcodeAsync(TKey id, CancellationToken cancellationToken = default);
    Task<byte[]> GetPdfReportAsync(TKey id, CancellationToken cancellationToken = default);
    Task SaveSignatureAsync(TKey id, string signatureBase64, CancellationToken cancellationToken = default);
    Task<bool> VerifyBiometricAsync(TKey id, string biometricData, CancellationToken cancellationToken = default);
}

public abstract class BaseService<TEntity, TCreateRequest, TUpdateRequest, TKey> : IBaseService<TEntity, TCreateRequest, TUpdateRequest, TKey>
    where TEntity : class
{
    protected readonly ISGDSApiClient _apiClient;

    protected BaseService(ISGDSApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public abstract Task<ICollection<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    public abstract Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);
    public abstract Task<TKey> CreateAsync(TCreateRequest request, CancellationToken cancellationToken = default);
    public abstract Task UpdateAsync(TKey id, TUpdateRequest request, CancellationToken cancellationToken = default);
    public abstract Task DeleteAsync(TKey id, CancellationToken cancellationToken = default);
    public abstract Task<string> GetQrCodeAsync(TKey id, CancellationToken cancellationToken = default);
    public abstract Task<byte[]> GetBarcodeAsync(TKey id, CancellationToken cancellationToken = default);
    public abstract Task<byte[]> GetPdfReportAsync(TKey id, CancellationToken cancellationToken = default);
    public abstract Task SaveSignatureAsync(TKey id, string signatureBase64, CancellationToken cancellationToken = default);
    public abstract Task<bool> VerifyBiometricAsync(TKey id, string biometricData, CancellationToken cancellationToken = default);

    protected async Task<GridData<TEntity>> GetPagedDataAsync(
        IEnumerable<TEntity> source, 
        GridState<TEntity> state, 
        string searchString, 
        Func<TEntity, string, bool> searchPredicate)
    {
        var list = source.ToList();

        var filtered = string.IsNullOrWhiteSpace(searchString) 
            ? list 
            : list.Where(x => searchPredicate(x, searchString)).ToList();

        var totalItems = filtered.Count;
        var pagedData = filtered.Skip(state.Page * state.PageSize).Take(state.PageSize).ToArray();

        return new GridData<TEntity>
        {
            Items = pagedData,
            TotalItems = totalItems
        };
    }
}