#!/bin/bash

set -e

FILE="Server/SGDS.Server.Infrastructure/Persistence/Repositories/DemandeRepository.cs"

echo "Correction structure DemandeRepository..."

# Sauvegarde
cp "$FILE" "$FILE.bak"

python3 <<'PY'
from pathlib import Path

file = Path("Server/SGDS.Server.Infrastructure/Persistence/Repositories/DemandeRepository.cs")

content = file.read_text()

# Supprime les accolades excédentaires avant la fin
content = content.replace("\n}\n}\n", "\n}\n")

# Vérifie présence de GetPagedAsync
if "GetPagedAsync(" not in content:
    insert = r'''

    public async Task<PagedResult<Demande>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? groupeSanguin,
        bool urgent,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Demande.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(d =>
                d.Id.ToString().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(groupeSanguin))
        {
            query = query.Where(d =>
                d.GroupeSanguin.Code == groupeSanguin);
        }

        if (urgent)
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
'''

    index = content.rfind("}")
    content = content[:index] + insert + "\n}"


file.write_text(content)

PY


echo "Nettoyage..."
find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

echo "Build..."
dotnet build
