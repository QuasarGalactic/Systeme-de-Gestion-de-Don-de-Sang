
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.Features.Donneur.DTOs;
using SGDS.Shared.Features.Donneur.Requests;

using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

[Route("api/donneurs")]
[ApiController]
[ApiExplorerSettings(GroupName = "Donneur")]
public sealed class DonneurController : ApiController
{   
    /// <summary>
    /// Récupère la liste globale des donneurs enregistrés.
    /// </summary>
    [HttpGet(Name = "Donneur_GetAll")]
    [ProducesResponseType(typeof(List<DonneurDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DonneurDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<Donneur, DonneurDto>();
        var result = await Mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Récupère le profil d'un donneur par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "Donneur_GetById")]
    [ProducesResponseType(typeof(DonneurDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DonneurDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<Donneur, Guid, DonneurDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Enregistre un nouveau donneur dans le système.
    /// </summary>
    [HttpPost(Name = "Donneur_Create")]
    [ProducesResponseType(typeof(DonneurDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DonneurDto>> CreateAsync(
        [FromBody] CreateDonneurRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<Donneur, CreateDonneurRequest, DonneurDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("Donneur_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour les informations du profil d'un donneur.
    /// </summary>
    [HttpPut("{id:guid}", Name = "Donneur_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdateDonneurRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<Donneur, UpdateDonneurRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime un profil de donneur par son identifiant.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "Donneur_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<Donneur, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}