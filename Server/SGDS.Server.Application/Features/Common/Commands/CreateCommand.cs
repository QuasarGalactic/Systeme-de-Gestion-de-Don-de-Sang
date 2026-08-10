
namespace SGDS.Server.Application.Features.Common.Commands;

using MediatR;

public sealed record CreateCommand<TEntity, TCreateDto, TResponseDto>(
    TCreateDto Dto
) : IRequest<TResponseDto>
    where TEntity : class;