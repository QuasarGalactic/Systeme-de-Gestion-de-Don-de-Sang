
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.Features.AnalyseMedicale.DTOs;
using SGDS.Shared.Features.AnalyseMedicale.Requests;


using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;

[Route("api/analysemedicale")]
[ApiController]
[ApiExplorerSettings(GroupName = "AnalyseMedicale")]
public sealed class AnalyseMedicaleController : ApiController
{
    /// <summary>
    /// Récupère la liste globale de toutes les analyses médicales.
    /// </summary>
    [HttpGet(Name = "AnalyseMedicale_GetAll")]
    [ProducesResponseType(typeof(List<AnalyseMedicaleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AnalyseMedicaleDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<AnalyseMedicale, AnalyseMedicaleDto>();
        var result = await Mediator.Send(query, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Récupère une analyse médicale par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "AnalyseMedicale_GetById")]
    [ProducesResponseType(typeof(AnalyseMedicaleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AnalyseMedicaleDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<AnalyseMedicale, Guid, AnalyseMedicaleDto>(id);
        var result = await Mediator.Send(query, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Crée et enregistre un nouveau résultat d'analyse médicale.
    /// </summary>
    [HttpPost(Name = "AnalyseMedicale_Create")]
    [ProducesResponseType(typeof(AnalyseMedicaleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AnalyseMedicaleDto>> CreateAsync(
        [FromBody] CreateAnalyseMedicaleRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<AnalyseMedicale, CreateAnalyseMedicaleRequest, AnalyseMedicaleDto>(request);
        var result = await Mediator.Send(command, cancellationToken);

        return CreatedAtRoute("AnalyseMedicale_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour les données d'une analyse médicale existante.
    /// </summary>
    [HttpPut("{id:guid}", Name = "AnalyseMedicale_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdateAnalyseMedicaleRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<AnalyseMedicale, UpdateAnalyseMedicaleRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);

        if (!success)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime un enregistrement d'analyse médicale.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "AnalyseMedicale_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<AnalyseMedicale, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);

        if (!success)
            return NotFound();

        return NoContent();
    }
}