using AmirFix.Application.Features.Payables.GetAll;
using AmirFix.Application.Features.Payables.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/payables")]
public sealed class PayablesController : ControllerBase
{
    private readonly ISender _sender;

    public PayablesController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await _sender.Send(new GetAllPayablesQuery(), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPayableByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}