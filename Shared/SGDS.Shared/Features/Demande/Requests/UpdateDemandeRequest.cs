
namespace SGDS.Shared.Features.Demande.Requests;

using System;
using SGDS.Shared.ValueObjects;

public record UpdateDemandeRequest(
    Guid Id,
    Guid DemandeurId,
    GroupeSanguin GroupeSanguin,
    int Quantite,
    bool EstUrgent
);