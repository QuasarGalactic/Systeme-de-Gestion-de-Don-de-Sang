#!/bin/bash

# Configuration du chemin de base
BASE_DIR="Server/SGDS.Server.Application/UseCases/PlanificationRendezVous"

echo "========================================================"
echo "Création de la structure CRUD pour PlanificationRendezVous"
echo "========================================================"

# 1. Création des répertoires
mkdir -p "$BASE_DIR/Commands/CreateRendezVous"
mkdir -p "$BASE_DIR/Commands/UpdateRendezVous"
mkdir -p "$BASE_DIR/Commands/DeleteRendezVous"
mkdir -p "$BASE_DIR/Queries/ReadAllRendezVous"
mkdir -p "$BASE_DIR/Queries/ReadRendezVousById"

# -----------------------------------------------------------------------------
# COMMANDS : CreateRendezVous
# -----------------------------------------------------------------------------

cat << 'EOF' > "$BASE_DIR/Commands/CreateRendezVous/CreateRendezVousCommand.cs"
using MediatR;
using System;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Commands.CreateRendezVous;

public sealed record CreateRendezVousCommand(
    Guid DonneurRoleId,         
    Guid CentrePrelevementId,   
    DateTime DateHeurePrevue    
) : IRequest<Guid>;
EOF

cat << 'EOF' > "$BASE_DIR/Commands/CreateRendezVous/CreateRendezVousCommandValidator.cs"
using FluentValidation;
using System;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Commands.CreateRendezVous;

public sealed class CreateRendezVousCommandValidator : AbstractValidator<CreateRendezVousCommand>
{
    public CreateRendezVousCommandValidator()
    {
        RuleFor(x => x.DonneurRoleId).NotEmpty().WithMessage("L'identifiant du rôle donneur est requis.");
        RuleFor(x => x.CentrePrelevementId).NotEmpty().WithMessage("Le centre de transfusion doit être spécifié.");
        RuleFor(x => x.DateHeurePrevue).NotEmpty().WithMessage("La date et l'heure sont obligatoires.").GreaterThan(DateTime.Now).WithMessage("Le rendez-vous doit être planifié dans le futur.");
    }
}
EOF

cat << 'EOF' > "$BASE_DIR/Commands/CreateRendezVous/CreateRendezVousCommandHandler.cs"
using MediatR;
using Microsoft.Extensions.Logging;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Commands.CreateRendezVous;

public sealed class CreateRendezVousCommandHandler : IRequestHandler<CreateRendezVousCommand, Guid>
{
    private readonly IRendezVousRepository _rendezVousRepository;
    private readonly IDonneurRoleRepository _donneurRoleRepository;
    private readonly ICentrePrelevementRepository _centreRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateRendezVousCommandHandler> _logger;

    public CreateRendezVousCommandHandler(
        IRendezVousRepository rendezVousRepository,
        IDonneurRoleRepository donneurRoleRepository,
        ICentrePrelevementRepository centreRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateRendezVousCommandHandler> logger)
    {
        _rendezVousRepository = rendezVousRepository;
        _donneurRoleRepository = donneurRoleRepository;
        _centreRepository = centreRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateRendezVousCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Exécution UC-01-A : CreateRendezVous.");
        
        var donneurExists = await _donneurRoleRepository.ExistsAsync(request.DonneurRoleId, cancellationToken);
        if (!donneurExists) throw new KeyNotFoundException("Le donneur spécifié n'existe pas.");

        var centreExists = await _centreRepository.ExistsAsync(request.CentrePrelevementId, cancellationToken);
        if (!centreExists) throw new KeyNotFoundException("Le centre de transfusion sélectionné n'existe pas.");

        try
        {
            var planification = new Domain.Entities.PlanificationRendezVous(
                acteurRoleId: request.DonneurRoleId,
                centreTransfusionId: request.CentrePrelevementId,
                dateHeurePrevue: request.DateHeurePrevue
            );

            await _rendezVousRepository.AddAsync(planification, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return planification.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du traitement du CreateRendezVous.");
            throw;
        }
    }
}
EOF

# -----------------------------------------------------------------------------
# COMMANDS : UpdateRendezVous
# -----------------------------------------------------------------------------

cat << 'EOF' > "$BASE_DIR/Commands/UpdateRendezVous/UpdateRendezVousCommand.cs"
using MediatR;
using System;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Commands.UpdateRendezVous;

public sealed record UpdateRendezVousCommand(
    Guid PlanificationRendezVousId,
    Guid CentrePrelevementId,
    DateTime NouvelleDateHeure
) : IRequest;
EOF

cat << 'EOF' > "$BASE_DIR/Commands/UpdateRendezVous/UpdateRendezVousCommandValidator.cs"
using FluentValidation;
using System;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Commands.UpdateRendezVous;

public sealed class UpdateRendezVousCommandValidator : AbstractValidator<UpdateRendezVousCommand>
{
    public UpdateRendezVousCommandValidator()
    {
        RuleFor(x => x.PlanificationRendezVousId).NotEmpty();
        RuleFor(x => x.CentrePrelevementId).NotEmpty();
        RuleFor(x => x.NouvelleDateHeure).NotEmpty().GreaterThan(DateTime.Now);
    }
}
EOF

cat << 'EOF' > "$BASE_DIR/Commands/UpdateRendezVous/UpdateRendezVousCommandHandler.cs"
using MediatR;
using SGDS.Server.Application.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Commands.UpdateRendezVous;

public sealed class UpdateRendezVousCommandHandler : IRequestHandler<UpdateRendezVousCommand>
{
    private readonly IRendezVousRepository _rendezVousRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateRendezVousCommandHandler(IRendezVousRepository rendezVousRepository, IUnitOfWork unitOfWork)
    {
        _rendezVousRepository = rendezVousRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateRendezVousCommand request, CancellationToken cancellationToken)
    {
        var planification = await _rendezVousRepository.GetByIdAsync(request.PlanificationRendezVousId, cancellationToken);
        if (planification == null) throw new KeyNotFoundException("La planification spécifiée n'existe pas.");

        // Logique de modification via méthodes métier de l'entité à appeler ici

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
EOF

# -----------------------------------------------------------------------------
# COMMANDS : DeleteRendezVous
# -----------------------------------------------------------------------------

cat << 'EOF' > "$BASE_DIR/Commands/DeleteRendezVous/DeleteRendezVousCommand.cs"
using MediatR;
using System;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Commands.DeleteRendezVous;

public sealed record DeleteRendezVousCommand(
    Guid PlanificationRendezVousId
) : IRequest;
EOF

cat << 'EOF' > "$BASE_DIR/Commands/DeleteRendezVous/DeleteRendezVousCommandHandler.cs"
using MediatR;
using SGDS.Server.Application.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Commands.DeleteRendezVous;

public sealed class DeleteRendezVousCommandHandler : IRequestHandler<DeleteRendezVousCommand>
{
    private readonly IRendezVousRepository _rendezVousRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteRendezVousCommandHandler(IRendezVousRepository rendezVousRepository, IUnitOfWork unitOfWork)
    {
        _rendezVousRepository = rendezVousRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteRendezVousCommand request, CancellationToken cancellationToken)
    {
        var planification = await _rendezVousRepository.GetByIdAsync(request.PlanificationRendezVousId, cancellationToken);
        if (planification == null) throw new KeyNotFoundException("La planification spécifiée n'existe pas.");

        _rendezVousRepository.Delete(planification);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
EOF

# -----------------------------------------------------------------------------
# QUERIES : ReadAllRendezVous & ReadRendezVousById
# -----------------------------------------------------------------------------

cat << 'EOF' > "$BASE_DIR/Queries/ReadAllRendezVous/ReadAllRendezVousQuery.cs"
using MediatR;
using SGDS.Shared.Dtos;
using System.Collections.Generic;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Queries.ReadAllRendezVous;

public sealed record ReadAllRendezVousQuery : IRequest<IEnumerable<RendezVousDto>>;
EOF

cat << 'EOF' > "$BASE_DIR/Queries/ReadAllRendezVous/ReadAllRendezVousQueryHandler.cs"
using MediatR;
using SGDS.Server.Application.Interfaces;
using SGDS.Shared.Dtos;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Queries.ReadAllRendezVous;

public sealed class ReadAllRendezVousQueryHandler : IRequestHandler<ReadAllRendezVousQuery, IEnumerable<RendezVousDto>>
{
    private readonly IRendezVousRepository _rendezVousRepository;

    public ReadAllRendezVousQueryHandler(IRendezVousRepository rendezVousRepository)
    {
        _rendezVousRepository = rendezVousRepository;
    }

    public async Task<IEnumerable<RendezVousDto>> Handle(ReadAllRendezVousQuery request, CancellationToken cancellationToken)
    {
        // Remplacer par ton mapping AutoMapper ou projection DTO directe
        return new List<RendezVousDto>();
    }
}
EOF

cat << 'EOF' > "$BASE_DIR/Queries/ReadRendezVousById/ReadRendezVousByIdQuery.cs"
using MediatR;
using SGDS.Shared.Dtos;
using System;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Queries.ReadRendezVousById;

public sealed record ReadRendezVousByIdQuery(Guid PlanificationRendezVousId) : IRequest<RendezVousDto>;
EOF

cat << 'EOF' > "$BASE_DIR/Queries/ReadRendezVousById/ReadRendezVousByIdQueryHandler.cs"
using MediatR;
using SGDS.Server.Application.Interfaces;
using SGDS.Shared.Dtos;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SGDS.Server.Application.UseCases.PlanificationRendezVous.Queries.ReadRendezVousById;

public sealed class ReadRendezVousByIdQueryHandler : IRequestHandler<ReadRendezVousByIdQuery, RendezVousDto>
{
    private readonly IRendezVousRepository _rendezVousRepository;

    public ReadRendezVousByIdQueryHandler(IRendezVousRepository rendezVousRepository)
    {
        _rendezVousRepository = rendezVousRepository;
    }

    public async Task<RendezVousDto> Handle(ReadRendezVousByIdQuery request, CancellationToken cancellationToken)
    {
        var planification = await _rendezVousRepository.GetByIdAsync(request.PlanificationRendezVousId, cancellationToken);
        if (planification == null) throw new KeyNotFoundException("Rendez-vous introuvable.");

        return new RendezVousDto();
    }
}
EOF

echo "✓ Arborescence et fichiers créés avec succès sous $BASE_DIR"
