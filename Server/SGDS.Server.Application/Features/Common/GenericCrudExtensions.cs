
namespace SGDS.Server.Application.Features.Common;

using System.Collections.Generic;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

public static class GenericCrudExtensions
{
    public static IServiceCollection AddGenericCrudFor<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>(
        this IServiceCollection services)
        where TEntity : class
    {
        // Enregistrement manuel des 5 handlers scellés
        services.AddTransient<
            IRequestHandler<CreateCommand<TEntity, TCreateDto, TResponseDto>, TResponseDto>,
            GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>.CreateHandler>();

        services.AddTransient<
            IRequestHandler<GetByIdQuery<TEntity, TKey, TResponseDto>, TResponseDto?>,
            GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>.GetByIdHandler>();

        services.AddTransient<
            IRequestHandler<GetAllQuery<TEntity, TResponseDto>, IEnumerable<TResponseDto>>,
            GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>.GetAllHandler>();

        services.AddTransient<
            IRequestHandler<UpdateCommand<TEntity, TUpdateDto, TKey>, bool>,
            GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>.UpdateHandler>();

        services.AddTransient<
            IRequestHandler<DeleteCommand<TEntity, TKey>, bool>,
            GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>.DeleteHandler>();

        return services;
    }
}