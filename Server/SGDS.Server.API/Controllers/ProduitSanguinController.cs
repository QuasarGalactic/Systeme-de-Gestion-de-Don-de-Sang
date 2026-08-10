
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Common;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.Features.ProduitSanguin.DTOs;
using SGDS.Shared.Features.ProduitSanguin.Requests;

using SGDS.Server.Application.Features.Common.Commands;
using SGDS.Server.Application.Features.Common.Queries;


[Route("api/produits-sanguins")]
[ApiController]
[ApiExplorerSettings(GroupName = "ProduitSanguin")]
public sealed class ProduitSanguinController : ApiController
{
    /// <summary>
    /// Récupère la liste globale des produits sanguins labiles (CGR, Plasma, Plaquettes).
    /// </summary>
    [HttpGet(Name = "ProduitSanguin_GetAll")]
    [ProducesResponseType(typeof(List<ProduitSanguinDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProduitSanguinDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var query = new GetAllQuery<ProduitSanguin, ProduitSanguinDto>();
        var result = await Mediator.Send(query, cancellationToken);
        
        return Ok(result);
    }

    /// <summary>
    /// Récupère les détails d'un produit sanguin spécifique par son identifiant unique.
    /// </summary>
    [HttpGet("{id:guid}", Name = "ProduitSanguin_GetById")]
    [ProducesResponseType(typeof(ProduitSanguinDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProduitSanguinDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetByIdQuery<ProduitSanguin, Guid, ProduitSanguinDto>(id);
        var result = await Mediator.Send(query, cancellationToken);
        
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Enregistre un nouveau produit sanguin dérivé.
    /// </summary>
    [HttpPost(Name = "ProduitSanguin_Create")]
    [ProducesResponseType(typeof(ProduitSanguinDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProduitSanguinDto>> CreateAsync(
        [FromBody] CreateProduitSanguinRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new CreateCommand<ProduitSanguin, CreateProduitSanguinRequest, ProduitSanguinDto>(request);
        var result = await Mediator.Send(command, cancellationToken);
        
        return CreatedAtRoute("ProduitSanguin_GetById", new { id = result.Id }, result);
    }

    /// <summary>
    /// Met à jour les informations ou le statut d'un produit sanguin existant.
    /// </summary>
    [HttpPut("{id:guid}", Name = "ProduitSanguin_Update")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id, 
        [FromBody] UpdateProduitSanguinRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommand<ProduitSanguin, UpdateProduitSanguinRequest, Guid>(id, request);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Supprime un produit sanguin par son identifiant.
    /// </summary>
    [HttpDelete("{id:guid}", Name = "ProduitSanguin_Delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCommand<ProduitSanguin, Guid>(id);
        var success = await Mediator.Send(command, cancellationToken);
        
        if (!success) 
            return NotFound();

        return NoContent();
    }
}