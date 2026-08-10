/*
namespace SGDS.Server.Application.Features.Common.Handlers;

using MediatR;
using Mapster;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Application.Features.Common.Commands;


public class CreateHandler<TEntity,TKey,TCreateDto,TResponseDto>
:
IRequestHandler<
CreateCommand<TEntity,TCreateDto,TResponseDto>,
TResponseDto>
where TEntity:class
{

private readonly IRepository<TEntity,TKey> _repository;


public CreateHandler(
IRepository<TEntity,TKey> repository)
{
_repository=repository;
}



public async Task<TResponseDto> Handle(
CreateCommand<TEntity,TCreateDto,TResponseDto> request,
CancellationToken cancellationToken)
{

var entity=request.Dto.Adapt<TEntity>();

await _repository.AddAsync(
entity,
cancellationToken);


await _repository.SaveChangesAsync(
cancellationToken);


return entity.Adapt<TResponseDto>();

}

}

*/