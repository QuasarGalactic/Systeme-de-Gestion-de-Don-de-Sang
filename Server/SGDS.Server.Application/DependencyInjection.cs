
namespace SGDS.Server.Application;

using System.Reflection;
using FluentValidation;
using MediatR;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Application.Behaviors;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.Features.Partenaire.Requests;
using SGDS.Shared.Features.Partenaire.DTOs;
using SGDS.Shared.Features.Personne.Requests;
using SGDS.Shared.Features.Personne.DTOs;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // =====================================================
        // CONFIGURATION MAPSTER (SANS MAPPING)
        // =====================================================
        TypeAdapterConfig.GlobalSettings.Default.ShallowCopyForSameType(true);

        // ✅ AUTORISER L'ACCÈS AUX CONSTRUCTEURS ET SETTERS PROTECTED / PRIVATE
        TypeAdapterConfig.GlobalSettings.Default.EnableNonPublicMembers(true);


        // =====================================================
        // MEDIATR
        // =====================================================
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
        });


        // =====================================================
        // FLUENT VALIDATION
        // =====================================================
        services.AddValidatorsFromAssembly(assembly);


        // =====================================================
        // GENERIC CRUD
        // =====================================================
        services.AddGenericCrudFor<
            Partenaire,
            Guid,
            CreatePartenaireRequest,
            UpdatePartenaireRequest,
            PartenaireDto>();

        services.AddGenericCrudFor<
            Personne, 
            Guid, 
            CreatePersonneRequest, 
            UpdatePersonneRequest, 
            PersonneDto>();


        return services;
    }
}