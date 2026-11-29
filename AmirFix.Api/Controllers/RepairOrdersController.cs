using AmirFix.Application.Features.RepairOrders.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/repair-orders")]
public sealed class RepairOrdersController : ControllerBase
{
    private readonly ISender _sender;

    public RepairOrdersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllRepairOrdersQuery(), cancellationToken);
        return Ok(result);
    }
}
