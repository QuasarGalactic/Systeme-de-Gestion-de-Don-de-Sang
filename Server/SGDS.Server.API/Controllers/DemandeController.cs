/*
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Transfusion.Entities;
using SGDS.Shared.Features.Demande.DTOs;
using SGDS.Shared.Features.Demande.Requests;

[Route("api/demandes")]
[ApiController]
[ApiExplorerSettings(GroupName = "Demande")]
public sealed class DemandeController : ApiController
{   
    [HttpGet(Name = "Demande_GetAll")]
    [ProducesResponseType(typeof(List<DemandeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DemandeDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<Demande, DemandeDto>();
        var result = await Mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}", Name = "Demande_GetById")]
    [ProducesResponseType(typeof(DemandeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DemandeDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<Demande, Guid, DemandeDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost(Name = "Demande_Create")]
    [ProducesResponseType(typeof(DemandeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DemandeDto>> CreateAsync([FromBody] CreateDemandeRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateCommand<Demande, CreateDemandeRequest, DemandeDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("Demande_GetById", new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}", Name = "Demande_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] UpdateDemandeRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<Demande, UpdateDemandeRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:guid}", Name = "Demande_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<Demande, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}

*/