
namespace SGDS.Server.Application.Features.Common.Commands;

using MediatR;

public sealed record DeleteCommand<TEntity,TKey>(
    TKey Id
) : IRequest<bool>
    where TEntity : class;