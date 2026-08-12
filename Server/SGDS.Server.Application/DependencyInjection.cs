
namespace SGDS.Server.Application;

using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SGDS.Server.Application.Extensions;
using SGDS.Server.Application.Features.Common;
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

        // 1. Initialisation unique et générique de Mapster pour le Domain
        MapsterExtensions.ConfigureGenericDomainMapping();

        // 2. MediatR & FluentValidation
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        // 3. Enregistrement générique des Handlers CRUD
        services.AddGenericCrudFor<Partenaire, Guid, CreatePartenaireRequest, UpdatePartenaireRequest, PartenaireDto>();
        services.AddGenericCrudFor<Personne, Guid, CreatePersonneRequest, UpdatePersonneRequest, PersonneDto>();

        return services;
    }
}