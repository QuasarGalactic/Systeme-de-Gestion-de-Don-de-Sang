#!/bin/bash

BASE_PATH="Server/SGDS.Server.Application/UseCases/DonneurRole"

echo "🚀 Début de la génération de la structure complète (V2 avec IRepository)..."

# 1. Recréation propre des répertoires
mkdir -p "$BASE_PATH/Commands/CreateDonneurRole"
mkdir -p "$BASE_PATH/Commands/UpdateDonneurRole"
mkdir -p "$BASE_PATH/Commands/DeleteDonneurRole"
mkdir -p "$BASE_PATH/Queries/GetDonneurRoleById"
mkdir -p "$BASE_PATH/Queries/GetAllDonneurRoles"

# 2. Mise à jour de l'interface IDonneurRoleRepository pour hériter de IRepository<T>
cat << 'EOF' > Server/SGDS.Server.Application/Interfaces/IDonneurRoleRepository.cs
using System;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Server.Domain.Entities;

namespace SGDS.Server.Application.Interfaces;

public interface IDonneurRoleRepository : IRepository<DonneurRole>
{
    // Méthode spécifique non couverte par le dépôt générique
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
EOF

# --- DTO SHARED ---
cat << 'EOF' > "$BASE_PATH/Queries/DonneurRoleDto.cs"
using System;

namespace SGDS.Server.Application.UseCases.DonneurRole.Queries;

public sealed record DonneurRoleDto(
    Guid Id,
    Guid UtilisateurId,
    string GroupeSanguin,
    DateTime DateCreation
);
EOF

# --- CREATE COMMAND & HANDLER ---
cat << 'EOF' > "$BASE_PATH/Commands/CreateDonneurRole/CreateDonneurRoleCommand.cs"
using MediatR;
using System;

namespace SGDS.Server.Application.UseCases.DonneurRole.Commands.CreateDonneurRole;

public sealed record CreateDonneurRoleCommand(
    Guid UtilisateurId,
    string GroupeSanguin
) : IRequest<Guid>;
EOF

cat << 'EOF' > "$BASE_PATH/Commands/CreateDonneurRole/CreateDonneurRoleCommandHandler.cs"
using MediatR;
using SGDS.Server.Application.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SGDS.Server.Application.UseCases.DonneurRole.Commands.CreateDonneurRole;

public sealed class CreateDonneurRoleCommandHandler : IRequestHandler<CreateDonneurRoleCommand, Guid>
{
    private readonly IDonneurRoleRepository _donneurRoleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateDonneurRoleCommandHandler(IDonneurRoleRepository donneurRoleRepository, IUnitOfWork unitOfWork)
    {
        _donneurRoleRepository = donneurRoleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateDonneurRoleCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("La logique SOM (Utilisateur -> Premier Don -> Rôle Donneur) n'est pas encore implémentée.");
    }
}
EOF

# --- UPDATE COMMAND & HANDLER ---
cat << 'EOF' > "$BASE_PATH/Commands/UpdateDonneurRole/UpdateDonneurRoleCommand.cs"
using MediatR;
using System;

namespace SGDS.Server.Application.UseCases.DonneurRole.Commands.UpdateDonneurRole;

public sealed record UpdateDonneurRoleCommand(
    Guid Id,
    string GroupeSanguin
) : IRequest<Unit>;
EOF

cat << 'EOF' > "$BASE_PATH/Commands/UpdateDonneurRole/UpdateDonneurRoleCommandHandler.cs"
using MediatR;
using SGDS.Server.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SGDS.Server.Application.UseCases.DonneurRole.Commands.UpdateDonneurRole;

public sealed class UpdateDonneurRoleCommandHandler : IRequestHandler<UpdateDonneurRoleCommand, Unit>
{
    private readonly IDonneurRoleRepository _donneurRoleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDonneurRoleCommandHandler(IDonneurRoleRepository donneurRoleRepository, IUnitOfWork unitOfWork)
    {
        _donneurRoleRepository = donneurRoleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdateDonneurRoleCommand request, CancellationToken cancellationToken)
    {
        var donneurRole = await _donneurRoleRepository.GetByIdAsync(request.Id, cancellationToken);
        if (donneurRole is null) throw new KeyNotFoundException("Rôle donneur introuvable.");

        _donneurRoleRepository.Update(donneurRole);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
EOF

# --- DELETE COMMAND & HANDLER (Utilisation de la méthode synchrone Delete) ---
cat << 'EOF' > "$BASE_PATH/Commands/DeleteDonneurRole/DeleteDonneurRoleCommand.cs"
using MediatR;
using System;

namespace SGDS.Server.Application.UseCases.DonneurRole.Commands.DeleteDonneurRole;

public sealed record DeleteDonneurRoleCommand(Guid Id) : IRequest<Unit>;
EOF

cat << 'EOF' > "$BASE_PATH/Commands/DeleteDonneurRole/DeleteDonneurRoleCommandHandler.cs"
using MediatR;
using SGDS.Server.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SGDS.Server.Application.UseCases.DonneurRole.Commands.DeleteDonneurRole;

public sealed class DeleteDonneurRoleCommandHandler : IRequestHandler<DeleteDonneurRoleCommand, Unit>
{
    private readonly IDonneurRoleRepository _donneurRoleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDonneurRoleCommandHandler(IDonneurRoleRepository donneurRoleRepository, IUnitOfWork unitOfWork)
    {
        _donneurRoleRepository = donneurRoleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteDonneurRoleCommand request, CancellationToken cancellationToken)
    {
        var donneurRole = await _donneurRoleRepository.GetByIdAsync(request.Id, cancellationToken);
        if (donneurRole is null) throw new KeyNotFoundException("Rôle donneur introuvable.");

        // Suppression synchrone alignée avec ton IRepository<T>
        _donneurRoleRepository.Delete(donneurRole);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
EOF

# --- GET BY ID QUERY & HANDLER ---
cat << 'EOF' > "$BASE_PATH/Queries/GetDonneurRoleById/GetDonneurRoleByIdQuery.cs"
using MediatR;
using System;

namespace SGDS.Server.Application.UseCases.DonneurRole.Queries.GetDonneurRoleById;

public sealed record GetDonneurRoleByIdQuery(Guid Id) : IRequest<DonneurRoleDto>;
EOF

cat << 'EOF' > "$BASE_PATH/Queries/GetDonneurRoleById/GetDonneurRoleByIdQueryHandler.cs"
using MediatR;
using SGDS.Server.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SGDS.Server.Application.UseCases.DonneurRole.Queries.GetDonneurRoleById;

public sealed class GetDonneurRoleByIdQueryHandler : IRequestHandler<GetDonneurRoleByIdQuery, DonneurRoleDto>
{
    private readonly IDonneurRoleRepository _donneurRoleRepository;

    public GetDonneurRoleByIdQueryHandler(IDonneurRoleRepository donneurRoleRepository)
    {
        _donneurRoleRepository = donneurRoleRepository;
    }

    public async Task<DonneurRoleDto> Handle(GetDonneurRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var donneurRole = await _donneurRoleRepository.GetByIdAsync(request.Id, cancellationToken);
        if (donneurRole is null) throw new KeyNotFoundException("Le rôle donneur demandé n'existe pas.");

        return new DonneurRoleDto(
            donneurRole.Id,
            donneurRole.UtilisateurId,
            donneurRole.GroupeSanguin,
            donneurRole.DateCreation
        );
    }
}
EOF

# --- GET ALL QUERY & HANDLER ---
cat << 'EOF' > "$BASE_PATH/Queries/GetAllDonneurRoles/GetAllDonneurRolesQuery.cs"
using MediatR;
using System.Collections.Generic;

namespace SGDS.Server.Application.UseCases.DonneurRole.Queries.GetAllDonneurRoles;

public sealed record GetAllDonneurRolesQuery : IRequest<IEnumerable<DonneurRoleDto>>;
EOF

cat << 'EOF' > "$BASE_PATH/Queries/GetAllDonneurRoles/GetAllDonneurRolesQueryHandler.cs"
using MediatR;
using SGDS.Server.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SGDS.Server.Application.UseCases.DonneurRole.Queries.GetAllDonneurRoles;

public sealed class GetAllDonneurRolesQueryHandler : IRequestHandler<GetAllDonneurRolesQuery, IEnumerable<DonneurRoleDto>>
{
    private readonly IDonneurRoleRepository _donneurRoleRepository;

    public GetAllDonneurRolesQueryHandler(IDonneurRoleRepository donneurRoleRepository)
    {
        _donneurRoleRepository = donneurRoleRepository;
    }

    public async Task<IEnumerable<DonneurRoleDto>> Handle(GetAllDonneurRolesQuery request, CancellationToken cancellationToken)
    {
        var listeDonneurs = await _donneurRoleRepository.GetAllAsync(cancellationToken);

        return listeDonneurs.Select(d => new DonneurRoleDto(
            d.Id,
            d.UtilisateurId,
            d.GroupeSanguin,
            d.DateCreation
        ));
    }
}
EOF

echo "✨ Tous les fichiers ont été générés et l'interface IDonneurRoleRepository a été mise à jour."
echo "🔨 Lancement de dotnet build..."
dotnet build
