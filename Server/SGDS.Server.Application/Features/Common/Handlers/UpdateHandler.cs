/*
namespace SGDS.Server.Application.Features.Common.Handlers;

using Mapster;
using MediatR;

using SGDS.Server.Application.Interfaces;
using SGDS.Server.Application.Features.Common.Commands;


public class UpdateHandler<
    TEntity,
    TKey,
    TUpdateDto,
    TResponseDto>
:
IRequestHandler<
    UpdateCommand<TEntity,TUpdateDto,TKey,TResponseDto>,
    TResponseDto?>
where TEntity : class
{

    private readonly IRepository<TEntity,TKey> _repository;


    public UpdateHandler(
        IRepository<TEntity,TKey> repository)
    {
        _repository = repository;
    }



    public async Task<TResponseDto?> Handle(
        UpdateCommand<TEntity,TUpdateDto,TKey,TResponseDto> request,
        CancellationToken cancellationToken)
    {

        var entity = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);


        if(entity == null)
            return default;



        request.Dto.Adapt(entity);



        await _repository.UpdateAsync(
            entity,
            cancellationToken);



        await _repository.SaveChangesAsync(
            cancellationToken);



        return entity.Adapt<TResponseDto>();

    }
}

*/