/*
namespace SGDS.Server.API.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using SGDS.Server.Application.Features.Dashboard.Demande.Queries;



[ApiController]
[Route("api/dashboard/demande")]
public sealed class DashboardDemandeController : ControllerBase
{
    private readonly ISender _sender;

    public DashboardDemandeController(
        ISender sender)
    {
        _sender = sender;
    }


    [HttpGet]
    public async Task<IActionResult> Get(
        CancellationToken cancellationToken)
    {

        var dashboard =
            await _sender.Send(
                new GetDashboardDemandeQuery(),
                cancellationToken);


        return Ok(dashboard);
    }
}

*/