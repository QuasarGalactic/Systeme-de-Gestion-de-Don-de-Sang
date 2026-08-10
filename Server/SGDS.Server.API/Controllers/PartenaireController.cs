
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.Features.Partenaire.DTOs;
using SGDS.Shared.Features.Partenaire.Requests;

using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

[Route("api/partenaires")]
[ApiController]
[ApiExplorerSettings(GroupName = "Partenaire")]
public sealed class PartenaireController : ApiController
{   
    /// <summary>
    /// Récupère la liste globale de tous les partenaires (Personnes et Organisations).
    /// </summary>
    [HttpGet(Name = "Partenaire_GetAll")]
    [ProducesResponseType(typeof(List<PartenaireDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PartenaireDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<Partenaire, PartenaireDto>();
        var result = await Mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Récupère un partenaire par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "Partenaire_GetById")]
    [ProducesResponseType(typeof(PartenaireDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PartenaireDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<Partenaire, Guid, PartenaireDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Crée un nouveau partenaire.
    /// </summary>
    [HttpPost(Name = "Partenaire_Create")]
    [ProducesResponseType(typeof(PartenaireDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PartenaireDto>> CreateAsync(
        [FromBody] CreatePartenaireRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<Partenaire, CreatePartenaireRequest, PartenaireDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("Partenaire_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour les informations d'un partenaire existant.
    /// </summary>
    [HttpPut("{id:guid}", Name = "Partenaire_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdatePartenaireRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<Partenaire, UpdatePartenaireRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime un partenaire par son identifiant.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "Partenaire_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<Partenaire, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}