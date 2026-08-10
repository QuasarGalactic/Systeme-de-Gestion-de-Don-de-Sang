#!/bin/bash

echo "Correction pagination repositories restante..."

# 1. Corriger DonneurRepository
DONNEUR="Server/SGDS.Server.Infrastructure/Persistence/Repositories/DonneurRepository.cs"

if [ -f "$DONNEUR" ]; then
    sed -i 's/Task<PagedListResponse<Donneur>>/Task<PagedResult<Donneur>>/g' "$DONNEUR"
    sed -i 's/PagedListResponse<Donneur>/PagedResult<Donneur>/g' "$DONNEUR"

    sed -i '/using SGDS.Shared.Models;/d' "$DONNEUR"

    grep -q "SGDS.Shared.Features.Common.Responses" "$DONNEUR" || \
    sed -i '/namespace/a\\\nusing SGDS.Shared.Features.Common.Responses;' "$DONNEUR"

    echo "OK : DonneurRepository.cs"
fi


# 2. Ajouter namespace PagedResult dans DemandeRepository
DEMANDE="Server/SGDS.Server.Infrastructure/Persistence/Repositories/DemandeRepository.cs"

if [ -f "$DEMANDE" ]; then

    grep -q "SGDS.Shared.Features.Common.Responses" "$DEMANDE" || \
    sed -i '/namespace/a\\\nusing SGDS.Shared.Features.Common.Responses;' "$DEMANDE"

    echo "OK namespace DemandeRepository.cs"
fi


# 3. Vérification présence GetPagedAsync
if ! grep -q "GetPagedAsync" "$DEMANDE"; then

cat >> "$DEMANDE" <<'EOF'


// Pagination avancée des demandes
public async Task<PagedResult<Demande>> GetPagedAsync(
    int pageNumber,
    int pageSize,
    string? search,
    string? groupeSanguin,
    bool urgentOnly,
    CancellationToken cancellationToken = default)
{
    var query = DbSet.AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(d =>
            d.Id.ToString().Contains(search));
    }

    if (!string.IsNullOrWhiteSpace(groupeSanguin))
    {
        query = query.Where(d =>
            d.GroupeSanguin.ToString() == groupeSanguin);
    }

    if (urgentOnly)
    {
        query = query.Where(d => d.EstUrgent);
    }

    var totalCount = await query.CountAsync(cancellationToken);

    var items = await query
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync(cancellationToken);


    return new PagedResult<Demande>(
        items,
        totalCount,
        pageNumber,
        pageSize);
}

EOF

echo "OK : GetPagedAsync ajouté"
fi


echo "Nettoyage..."

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

echo "Build..."

dotnet build
