
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.Features.CentrePrelevement.DTOs;
using SGDS.Shared.Features.CentrePrelevement.Requests;

using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

[Route("api/centreprelevement")]
[ApiController]
[ApiExplorerSettings(GroupName = "CentrePrelevement")]
public sealed class CentrePrelevementController : ApiController
{   
    /// <summary>
    /// Récupère la liste globale des centres de transfusion.
    /// </summary>
    [HttpGet(Name = "CentrePrelevement_GetAll")]
    [ProducesResponseType(typeof(List<CentrePrelevementDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CentrePrelevementDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<CentrePrelevement, CentrePrelevementDto>();
        var result = await Mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Récupère un centre de transfusion par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "CentrePrelevement_GetById")]
    [ProducesResponseType(typeof(CentrePrelevementDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CentrePrelevementDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<CentrePrelevement, Guid, CentrePrelevementDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Crée un nouveau centre de transfusion.
    /// </summary>
    [HttpPost(Name = "CentrePrelevement_Create")]
    [ProducesResponseType(typeof(CentrePrelevementDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CentrePrelevementDto>> CreateAsync(
        [FromBody] CreateCentrePrelevementRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<CentrePrelevement, CreateCentrePrelevementRequest, CentrePrelevementDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("CentrePrelevement_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour les informations d'un centre de transfusion existant.
    /// </summary>
    [HttpPut("{id:guid}", Name = "CentrePrelevement_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdateCentrePrelevementRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<CentrePrelevement, UpdateCentrePrelevementRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime un centre de transfusion par son identifiant.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "CentrePrelevement_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<CentrePrelevement, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}