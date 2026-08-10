
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Shared.Features.DonDeSang.DTOs;
using SGDS.Shared.Features.DonDeSang.Requests;

using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

[Route("api/dons-de-sang")]
[ApiController]
[ApiExplorerSettings(GroupName = "DonDeSang")]
public sealed class DonDeSangController : ApiController
{
    /// <summary>
    /// Récupère la liste globale de tous les dons de sang enregistrés.
    /// </summary>
    [HttpGet(Name = "DonDeSang_GetAll")]
    [ProducesResponseType(typeof(List<DonDeSangDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DonDeSangDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<DonDeSang, DonDeSangDto>();
        var result = await Mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Récupère les informations d'un don de sang par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "DonDeSang_GetById")]
    [ProducesResponseType(typeof(DonDeSangDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DonDeSangDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<DonDeSang, Guid, DonDeSangDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Enregistre un nouveau don de sang.
    /// </summary>
    [HttpPost(Name = "DonDeSang_Create")]
    [ProducesResponseType(typeof(DonDeSangDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DonDeSangDto>> CreateAsync(
        [FromBody] CreateDonDeSangRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<DonDeSang, CreateDonDeSangRequest, DonDeSangDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("DonDeSang_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour les informations d'un don de sang existant.
    /// </summary>
    [HttpPut("{id:guid}", Name = "DonDeSang_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdateDonDeSangRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<DonDeSang, UpdateDonDeSangRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime un enregistrement de don de sang par son identifiant.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "DonDeSang_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<DonDeSang, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}