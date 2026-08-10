/*
namespace SGDS.Server.Application.Common.Extensions;

using System.Collections.Generic;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SGDS.Server.Application.Features.Common;

public static class CrudServiceExtensions
{
    public static IServiceCollection AddGenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>(
        this IServiceCollection services)
        where TEntity : class
    {
        // CREATE
        services.AddTransient<
            IRequestHandler<CreateCommand<TEntity, TCreateDto, TResponseDto>, TResponseDto>, 
            GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>.CreateHandler>();

        // GET BY ID
        services.AddTransient<
            IRequestHandler<GetByIdQuery<TEntity, TKey, TResponseDto>, TResponseDto?>, 
            GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>.GetByIdHandler>();

        // GET ALL
        services.AddTransient<
            IRequestHandler<GetAllQuery<TEntity, TResponseDto>, IEnumerable<TResponseDto>>, 
            GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>.GetAllHandler>();

        // UPDATE
        services.AddTransient<
            IRequestHandler<UpdateCommand<TEntity, TUpdateDto, TKey>, bool>, 
            GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>.UpdateHandler>();

        // DELETE
        services.AddTransient<
            IRequestHandler<DeleteCommand<TEntity, TKey>, bool>, 
            GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>.DeleteHandler>();

        return services;
    }
}
*/