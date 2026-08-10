
namespace SGDS.Server.Application.Features.Common.Queries;

using System.Collections.Generic;
using MediatR;

public sealed record GetAllQuery<TEntity,TResponseDto>()
    : IRequest<IEnumerable<TResponseDto>>
    where TEntity : class;