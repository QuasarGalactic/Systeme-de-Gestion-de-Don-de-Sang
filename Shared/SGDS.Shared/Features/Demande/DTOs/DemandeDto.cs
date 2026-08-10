
namespace SGDS.Shared.Features.Demande.DTOs;

using System;
using SGDS.Shared.ValueObjects;

public record DemandeDto(
    Guid Id,
    Guid DemandeurId,
    GroupeSanguin GroupeSanguin,
    int Quantite,
    bool EstUrgent,
    DateTime DateSoumission
);