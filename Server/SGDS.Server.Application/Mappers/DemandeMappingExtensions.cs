/*
namespace SGDS.Server.Application.Mappers;

using SGDS.Shared.Features.Demande.DTOs;
using SGDS.Server.Domain.Transfusion.Entities;

public static class DemandeMappingExtensions
{
    public static DemandeDto ToDto(
        this Demande demande)
    {
        if (demande == null)
            throw new ArgumentNullException(nameof(demande));

        return new DemandeDto(
            demande.Id,
            demande.DemandeurId,
            demande.GroupeSanguin,
            demande.Quantite,
            demande.EstUrgent,
            demande.DateCreation
        );
    }
}

*/