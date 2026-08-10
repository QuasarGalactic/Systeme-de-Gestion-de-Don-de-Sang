
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.Features.Demandeur.DTOs;
using SGDS.Shared.Features.Demandeur.Requests;

using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

[Route("api/demandeurs")]
[ApiController]
[ApiExplorerSettings(GroupName = "Demandeur")]
public sealed class DemandeurController : ApiController
{   
    /// <summary>
    /// Récupère la liste globale de tous les demandeurs enregistrés.
    /// </summary>
    [HttpGet(Name = "Demandeur_GetAll")]
    [ProducesResponseType(typeof(List<DemandeurDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DemandeurDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<Demandeur, DemandeurDto>();
        var result = await Mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Récupère les informations d'un demandeur par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "Demandeur_GetById")]
    [ProducesResponseType(typeof(DemandeurDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DemandeurDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<Demandeur, Guid, DemandeurDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Enregistre un nouveau demandeur dans le système.
    /// </summary>
    [HttpPost(Name = "Demandeur_Create")]
    [ProducesResponseType(typeof(DemandeurDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DemandeurDto>> CreateAsync(
        [FromBody] CreateDemandeurRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<Demandeur, CreateDemandeurRequest, DemandeurDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("Demandeur_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour les informations d'un demandeur existant.
    /// </summary>
    [HttpPut("{id:guid}", Name = "Demandeur_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdateDemandeurRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<Demandeur, UpdateDemandeurRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime un profil de demandeur par son identifiant.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "Demandeur_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<Demandeur, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}