
namespace SGDS.Server.Application.Features.Common.Commands;

using MediatR;

public sealed record UpdateCommand<TEntity, TUpdateDto, TKey>(
    TKey Id,
    TUpdateDto Dto
) : IRequest<bool>
    where TEntity : class;