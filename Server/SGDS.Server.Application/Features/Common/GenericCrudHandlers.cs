
namespace SGDS.Server.Application.Features.Common;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mapster;
using MediatR;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

public static class GenericCrudHandlers<TEntity, TKey, TCreateDto, TUpdateDto, TResponseDto>
    where TEntity : class
{
    // =====================================================
    // CREATE
    // =====================================================
    public sealed class CreateHandler :
        IRequestHandler<
            CreateCommand<TEntity, TCreateDto, TResponseDto>,
            TResponseDto>
    {
        private readonly IRepository<TEntity, TKey> _repository;

        public CreateHandler(IRepository<TEntity, TKey> repository)
        {
            _repository = repository;
        }

        public async Task<TResponseDto> Handle(
            CreateCommand<TEntity, TCreateDto, TResponseDto> request,
            CancellationToken cancellationToken)
        {
            // Passe GlobalSettings pour instancier via les constructeurs/setters non-publics
            var entity = request.Dto.Adapt<TEntity>(TypeAdapterConfig.GlobalSettings);

            await _repository.AddAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return entity.Adapt<TResponseDto>(TypeAdapterConfig.GlobalSettings);
        }
    }

    // =====================================================
    // GET BY ID
    // =====================================================
    public sealed class GetByIdHandler :
        IRequestHandler<
            GetByIdQuery<TEntity, TKey, TResponseDto>,
            TResponseDto?>
    {
        private readonly IRepository<TEntity, TKey> _repository;

        public GetByIdHandler(IRepository<TEntity, TKey> repository)
        {
            _repository = repository;
        }

        public async Task<TResponseDto?> Handle(
            GetByIdQuery<TEntity, TKey, TResponseDto> request,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

            if (entity == null)
                return default;

            return entity.Adapt<TResponseDto>(TypeAdapterConfig.GlobalSettings);
        }
    }

    // =====================================================
    // GET ALL
    // =====================================================
    public sealed class GetAllHandler :
        IRequestHandler<
            GetAllQuery<TEntity, TResponseDto>,
            IEnumerable<TResponseDto>>
    {
        private readonly IRepository<TEntity, TKey> _repository;

        public GetAllHandler(IRepository<TEntity, TKey> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TResponseDto>> Handle(
            GetAllQuery<TEntity, TResponseDto> request,
            CancellationToken cancellationToken)
        {
            var entities = await _repository.GetAllAsync(cancellationToken);

            return entities.Adapt<IEnumerable<TResponseDto>>(TypeAdapterConfig.GlobalSettings);
        }
    }

    // =====================================================
    // UPDATE
    // =====================================================
    public sealed class UpdateHandler :
        IRequestHandler<
            UpdateCommand<TEntity, TUpdateDto, TKey>,
            bool>
    {
        private readonly IRepository<TEntity, TKey> _repository;

        public UpdateHandler(IRepository<TEntity, TKey> repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(
            UpdateCommand<TEntity, TUpdateDto, TKey> request,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

            if (entity == null)
                return false;

            // Met à jour l'entité existante sans appeler de constructeur
            request.Dto.Adapt(entity, TypeAdapterConfig.GlobalSettings);

            await _repository.UpdateAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }

    // =====================================================
    // DELETE
    // =====================================================
    public sealed class DeleteHandler :
        IRequestHandler<
            DeleteCommand<TEntity, TKey>,
            bool>
    {
        private readonly IRepository<TEntity, TKey> _repository;

        public DeleteHandler(IRepository<TEntity, TKey> repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(
            DeleteCommand<TEntity, TKey> request,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

            if (entity == null)
                return false;

            await _repository.DeleteAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}