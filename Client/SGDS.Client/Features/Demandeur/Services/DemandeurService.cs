/*
namespace SGDS.Client.Features.Demandeur.Services;

using SGDS.Client.BaseServices;
using Microsoft.AspNetCore.WebUtilities;
using System.Net.Http.Json;
using SGDS.Shared.Features;
using SGDS.Shared.Pagination;
using SGDS.Shared.Responses;
using SGDS.Shared.Request.Demandeur;
using MudBlazor;

public class DemandeurService 
    : BaseService<DemandeurDto, CreateDemandeurRequest, UpdateDemandeurRequest>, 
      IDemandeurService
{
    public DemandeurService(HttpClient httpClient) 
        : base(httpClient, "api/demandeurs")
    {
    }

    public async Task<GridData<DemandeurDto>> GetPagedDemandeurAsync(
        GridState<DemandeurDto> state,
        string searchString,
        CancellationToken token = default)
    {
        var sortDefinition = 
            state.SortDefinitions.FirstOrDefault();

        var queryParams = new Dictionary<string, string?>
        {
            ["page"] = 
                state.Page.ToString(),

            ["pageSize"] = 
                state.PageSize.ToString(),

            ["searchTerm"] = 
                searchString,

            ["sortLabel"] = 
                sortDefinition?.SortBy,

            ["sortDescending"] = 
                sortDefinition?.Descending.ToString()
        };

        var queryString = 
            QueryHelpers.AddQueryString(
                $"{Endpoint}/paged",
                queryParams);

        var response = 
            await HttpClient
                .GetFromJsonAsync<PagedResult<DemandeurDto>>(
                    queryString,
                    token);

        if (response is not null)
        {
            return new GridData<DemandeurDto>
            {
                Items = response.Items,
                TotalItems = response.TotalCount
            };
        }

        return new GridData<DemandeurDto>
        {
            Items = Enumerable.Empty<DemandeurDto>(),
            TotalItems = 0
        };
    }
}

*/