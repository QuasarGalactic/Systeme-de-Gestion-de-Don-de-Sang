
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.Features.PocheSang.DTOs;
using SGDS.Shared.Features.PocheSang.Requests;

using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

[Route("api/poches-sang")]
[ApiController]
[ApiExplorerSettings(GroupName = "PocheSang")]
public sealed class PocheSangController : ApiController
{
    /// <summary>
    /// Récupère l'inventaire complet de toutes les poches de sang.
    /// </summary>
    [HttpGet(Name = "PocheSang_GetAll")]
    [ProducesResponseType(typeof(List<PocheSangDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PocheSangDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<PocheSang, PocheSangDto>();
        var result = await Mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Récupère les détails d'une poche de sang par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "PocheSang_GetById")]
    [ProducesResponseType(typeof(PocheSangDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PocheSangDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<PocheSang, Guid, PocheSangDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Enregistre une nouvelle poche de sang prélevée.
    /// </summary>
    [HttpPost(Name = "PocheSang_Create")]
    [ProducesResponseType(typeof(PocheSangDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PocheSangDto>> CreateAsync(
        [FromBody] CreatePocheSangRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<PocheSang, CreatePocheSangRequest, PocheSangDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("PocheSang_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour le statut ou les informations d'une poche de sang.
    /// </summary>
    [HttpPut("{id:guid}", Name = "PocheSang_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdatePocheSangRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<PocheSang, UpdatePocheSangRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime une poche de sang par son identifiant.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "PocheSang_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<PocheSang, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}