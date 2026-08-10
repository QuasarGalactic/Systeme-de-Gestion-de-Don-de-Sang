
namespace SGDS.Shared.Features.Common;

public record PagedRequestDto(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    string? SortColumn = null,
    bool SortDescending = false
);