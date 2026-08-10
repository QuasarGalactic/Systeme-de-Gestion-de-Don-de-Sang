
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Shared.Features.Organisation.DTOs;
using SGDS.Shared.Features.Organisation.Requests;

using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

[Route("api/organisations")]
[ApiController]
[ApiExplorerSettings(GroupName = "Organisation")]
public sealed class OrganisationController : ApiController
{   
    /// <summary>
    /// Récupère la liste globale de toutes les organisations morales enregistrées.
    /// </summary>
    [HttpGet(Name = "Organisation_GetAll")]
    [ProducesResponseType(typeof(List<OrganisationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<OrganisationDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<Organisation, OrganisationDto>();
        var result = await Mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Récupère les informations d'une organisation par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "Organisation_GetById")]
    [ProducesResponseType(typeof(OrganisationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrganisationDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<Organisation, Guid, OrganisationDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Enregistre une nouvelle organisation (Hôpital, ONG, Centre partenaire).
    /// </summary>
    [HttpPost(Name = "Organisation_Create")]
    [ProducesResponseType(typeof(OrganisationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrganisationDto>> CreateAsync(
        [FromBody] CreateOrganisationRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<Organisation, CreateOrganisationRequest, OrganisationDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("Organisation_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour les informations d'une organisation existante.
    /// </summary>
    [HttpPut("{id:guid}", Name = "Organisation_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdateOrganisationRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<Organisation, UpdateOrganisationRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime une organisation par son identifiant.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "Organisation_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<Organisation, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}