
namespace SGDS.Shared.Features.Demande.Requests;

using System;
using SGDS.Shared.ValueObjects;

public sealed record CreateDemandeRequest(
    Guid DemandeurId,
    GroupeSanguin GroupeSanguin,
    int Quantite,
    bool EstUrgent
);