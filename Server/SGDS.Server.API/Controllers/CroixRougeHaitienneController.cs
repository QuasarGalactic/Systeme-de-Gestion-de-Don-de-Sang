
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Shared.Features.CroixRougeHaitienne.DTOs;
using SGDS.Shared.Features.CroixRougeHaitienne.Requests;

using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

[Route("api/croixrougehaitienne")]
[ApiController]
[ApiExplorerSettings(GroupName = "CroixRougeHaitienne")]
public sealed class CroixRougeHaitienneController : ApiController
{   
    /// <summary>
    /// Récupère la liste globale des entités Croix-Rouge Haïtienne.
    /// </summary>
    [HttpGet(Name = "CroixRougeHaitienne_GetAll")]
    [ProducesResponseType(typeof(List<CroixRougeHaitienneDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CroixRougeHaitienneDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<CroixRougeHaitienne, CroixRougeHaitienneDto>();
        var result = await Mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Récupère une entité Croix-Rouge Haïtienne par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "CroixRougeHaitienne_GetById")]
    [ProducesResponseType(typeof(CroixRougeHaitienneDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CroixRougeHaitienneDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<CroixRougeHaitienne, Guid, CroixRougeHaitienneDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Crée une nouvelle entité Croix-Rouge Haïtienne.
    /// </summary>
    [HttpPost(Name = "CroixRougeHaitienne_Create")]
    [ProducesResponseType(typeof(CroixRougeHaitienneDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CroixRougeHaitienneDto>> CreateAsync(
        [FromBody] CreateCroixRougeHaitienneRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<CroixRougeHaitienne, CreateCroixRougeHaitienneRequest, CroixRougeHaitienneDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("CroixRougeHaitienne_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour les informations d'une entité Croix-Rouge Haïtienne existante.
    /// </summary>
    [HttpPut("{id:guid}", Name = "CroixRougeHaitienne_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdateCroixRougeHaitienneRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<CroixRougeHaitienne, UpdateCroixRougeHaitienneRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime une entité Croix-Rouge Haïtienne par son identifiant.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "CroixRougeHaitienne_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<CroixRougeHaitienne, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}