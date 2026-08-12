
namespace SGDS.Server.Application.Features.Common;

using System.Collections.Generic;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;


public static class GenericCrudExtensions
{
    public static IServiceCollection AddGenericCrudFor<
        TEntity,
        TKey,
        TCreateDto,
        TUpdateDto,
        TResponseDto>(
        this IServiceCollection services)
        where TEntity : class
    {

        var handlerType =
            typeof(GenericCrudHandlers<
                TEntity,
                TKey,
                TCreateDto,
                TUpdateDto,
                TResponseDto>);


        // =====================================================
        // CREATE
        // =====================================================
        services.AddTransient<
            IRequestHandler<
                CreateCommand<TEntity, TCreateDto, TResponseDto>,
                TResponseDto>,
            GenericCrudHandlers<
                TEntity,
                TKey,
                TCreateDto,
                TUpdateDto,
                TResponseDto>
            .CreateHandler>();



        // =====================================================
        // GET BY ID
        // =====================================================
        services.AddTransient<
            IRequestHandler<
                GetByIdQuery<TEntity, TKey, TResponseDto>,
                TResponseDto?>,
            GenericCrudHandlers<
                TEntity,
                TKey,
                TCreateDto,
                TUpdateDto,
                TResponseDto>
            .GetByIdHandler>();



        // =====================================================
        // GET ALL
        // =====================================================
        services.AddTransient<
            IRequestHandler<
                GetAllQuery<TEntity, TResponseDto>,
                IEnumerable<TResponseDto>>,
            GenericCrudHandlers<
                TEntity,
                TKey,
                TCreateDto,
                TUpdateDto,
                TResponseDto>
            .GetAllHandler>();



        // =====================================================
        // UPDATE
        // =====================================================
        services.AddTransient<
            IRequestHandler<
                UpdateCommand<TEntity, TUpdateDto, TKey>,
                bool>,
            GenericCrudHandlers<
                TEntity,
                TKey,
                TCreateDto,
                TUpdateDto,
                TResponseDto>
            .UpdateHandler>();



        // =====================================================
        // DELETE
        // =====================================================
        services.AddTransient<
            IRequestHandler<
                DeleteCommand<TEntity, TKey>,
                bool>,
            GenericCrudHandlers<
                TEntity,
                TKey,
                TCreateDto,
                TUpdateDto,
                TResponseDto>
            .DeleteHandler>();


        return services;
    }
}