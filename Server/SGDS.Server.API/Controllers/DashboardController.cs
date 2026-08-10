/*
namespace SGDS.Server.API.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;

using SGDS.Server.Application.Features.Dashboard.Global.Queries;
using SGDS.Server.Application.Features.Dashboard.Demande.Queries;
using SGDS.Server.Application.Features.Dashboard.Donneur.Queries;
using SGDS.Server.Application.Features.Dashboard.DonDeSang.Queries;
using SGDS.Server.Application.Features.Dashboard.Stock.Queries;
using SGDS.Server.Application.Features.Dashboard.CentrePrelevement.Queries;

using SGDS.Shared.Features.Dashboard.DTOs;


[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController : ControllerBase
{

    private readonly ISender _sender;


    public DashboardController(
        ISender sender)
    {
        _sender = sender;
    }



    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Get(
        CancellationToken cancellationToken)
    {


        var global =
            await _sender.Send(
                new GetDashboardGlobalQuery(),
                cancellationToken);


        var demande =
            await _sender.Send(
                new GetDashboardDemandeQuery(),
                cancellationToken);


        var donneur =
            await _sender.Send(
                new GetDashboardDonneurQuery(),
                cancellationToken);


        var don =
            await _sender.Send(
                new GetDashboardDonDeSangQuery(),
                cancellationToken);


        var stock =
            await _sender.Send(
                new GetDashboardStockQuery(),
                cancellationToken);


        var centre =
            await _sender.Send(
                new GetDashboardCentrePrelevementQuery(),
                cancellationToken);



        var dashboard = new DashboardDto
        {
            Global = global,
            Demande = demande,
            Donneur = donneur,
            DonDeSang = don,
            Stock = stock,
            CentrePrelevement = centre
        };


        return Ok(dashboard);

    }

}

*/
