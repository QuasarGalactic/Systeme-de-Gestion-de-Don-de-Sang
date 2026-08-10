
namespace SGDS.Server.Application.Common.Models;

using MediatR;
using SGDS.Server.Domain.Common.Models;

public abstract record PagedQuery<TResponse> : IRequest<PagedResult<TResponse>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? SortColumn { get; set; }
    public bool SortDescending { get; set; }
}