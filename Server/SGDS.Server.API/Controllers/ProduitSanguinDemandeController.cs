/*
namespace SGDS.Server.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using MediatR;
using SGDS.Server.Application.Features.ProduitSanguinDemande.Commands.CreateProduitSanguinDemande;
using SGDS.Server.Application.Features.ProduitSanguinDemande.Commands.DeleteProduitSanguinDemande;
using SGDS.Server.Application.Features.ProduitSanguinDemande.Commands.UpdateProduitSanguinDemande;
using SGDS.Server.Application.Features.ProduitSanguinDemande.Queries.GetAllProduitSanguinDemande;
using SGDS.Server.Application.Features.ProduitSanguinDemande.Queries.GetProduitSanguinDemandeById;

[ApiController]
[Route("api/produits-sanguins-demandes")]
public class ProduitSanguinDemandeController : ApiController
{
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProduitSanguinDemandeCommand command)
    {
        var id = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await Mediator.Send(new GetProduitSanguinDemandeByIdQuery(id));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await Mediator.Send(new GetAllProduitSanguinDemandeQuery());
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProduitSanguinDemandeCommand command)
    {
        if (id != command.Id)
            return BadRequest("L'ID de l'URL ne correspond pas à l'ID de la commande.");

        await Mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteProduitSanguinDemandeCommand(id));
        return NoContent();
    }
}

*/