
namespace SGDS.Server.Application.Features.Common.Queries;

using MediatR;

public sealed record GetByIdQuery<TEntity,TKey,TResponseDto>(
    TKey Id
) : IRequest<TResponseDto?>
    where TEntity : class;