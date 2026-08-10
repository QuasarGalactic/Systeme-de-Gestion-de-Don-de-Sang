#!/bin/bash

FILE="Server/SGDS.Server.Domain/Common/Models/PagedResult.cs"

cat > $FILE <<'EOF'
namespace SGDS.Server.Domain.Common.Models;

public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; }
    public int TotalCount { get; }
    public int PageNumber { get; }
    public int PageSize { get; }

    public int TotalPages =>
        (int)Math.Ceiling(TotalCount / (double)PageSize);

    public PagedResult(
        IReadOnlyList<T> items,
        int totalCount,
        int pageNumber,
        int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }
}
EOF

echo "PagedResult interne restauré"
