using AmirFix.Application.Features.Incomes.Create;
using AmirFix.Application.Features.Incomes.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/incomes")]
public sealed class IncomesController : ControllerBase
{
    private readonly ISender _sender;
    public IncomesController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await _sender.Send(new GetAllIncomesQuery(), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIncomeCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);
        return Created($"/api/incomes/{id}", new { id });
    }
}