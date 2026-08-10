/*
namespace SGDS.Server.API.Controllers;

using MediatR;
using SGDS.Shared.Features.Common.Responses;
using SGDS.Shared.Features.RendezVous.DTOs;

using Microsoft.AspNetCore.Mvc;

using SGDS.Server.Application.Features.RendezVous.Commands.CreateRendezVous;
using SGDS.Server.Application.Features.RendezVous.Commands.UpdateRendezVous;
using SGDS.Server.Application.Features.RendezVous.Commands.DeleteRendezVous;
using SGDS.Server.Application.Features.RendezVous.Queries.GetAllRendezVous;
using SGDS.Server.Application.Features.RendezVous.Queries.GetRendezVousById;


[ApiController]
[Route("api/rendez-vous")]
public class RendezVousController : ApiController
{
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateRendezVousCommand command)
    {
        var id = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RendezVousDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await Mediator.Send(new GetAllRendezVousQuery()));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RendezVousDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id)
    {
        // Le middleware gérera le 404 si le résultat est null ou via une exception
        var result = await Mediator.Send(new GetRendezVousByIdQuery(id));
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRendezVousCommand command)
    {
        if (id != command.PlanificationRendezVousId) 
            return BadRequest("L'ID de l'URL ne correspond pas à celui du corps de la requête.");

        await Mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteRendezVousCommand(id));
        return NoContent();
    }
}

*/