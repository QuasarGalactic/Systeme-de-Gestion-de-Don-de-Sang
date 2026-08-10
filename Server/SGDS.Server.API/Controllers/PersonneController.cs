
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.Features.Personne.DTOs;
using SGDS.Shared.Features.Personne.Requests;

using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

[Route("api/personnes")]
[ApiController]
[ApiExplorerSettings(GroupName = "Personne")]
public sealed class PersonneController : ApiController
{   
    /// <summary>
    /// Récupère la liste globale de toutes les personnes physiques enregistrées.
    /// </summary>
    [HttpGet(Name = "Personne_GetAll")]
    [ProducesResponseType(typeof(List<PersonneDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PersonneDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<Personne, PersonneDto>();
        var result = await Mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Récupère les informations d'une personne par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "Personne_GetById")]
    [ProducesResponseType(typeof(PersonneDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonneDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<Personne, Guid, PersonneDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Enregistre une nouvelle personne physique (Candidat donneur).
    /// </summary>
    [HttpPost(Name = "Personne_Create")]
    [ProducesResponseType(typeof(PersonneDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PersonneDto>> CreateAsync(
        [FromBody] CreatePersonneRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<Personne, CreatePersonneRequest, PersonneDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("Personne_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour les informations d'une personne physique existante.
    /// </summary>
    [HttpPut("{id:guid}", Name = "Personne_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdatePersonneRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<Personne, UpdatePersonneRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime le profil d'une personne par son identifiant.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "Personne_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<Personne, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}