
namespace SGDS.Client.Extensions;

using MudBlazor;
using SGDS.Shared.Features.Common.Responses;


public static class GridDataExtensions
{

    public static GridData<T> ToGridData<T>(
        this PagedResult<T> result)
    {
        return new GridData<T>
        {
            Items = result.Items,
            TotalItems = result.TotalCount
        };
    }

}
