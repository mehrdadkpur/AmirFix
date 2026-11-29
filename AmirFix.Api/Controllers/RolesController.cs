using AmirFix.Application.Features.Roles.Create;
using AmirFix.Application.Features.Roles.GetAll;
using AmirFix.Application.Features.Roles.GetById;
using AmirFix.Application.Features.Roles.Update;
using AmirFix.Application.Features.Roles.Activate;
using AmirFix.Application.Features.Roles.Deactivate;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RolesController : ControllerBase
{
    private readonly ISender _sender;
    public RolesController(ISender sender) => _sender = sender;
    [HttpGet] public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await _sender.Send(new GetAllRolesQuery(), ct));
    [HttpGet("{id:guid}")] public async Task<IActionResult> GetById(Guid id, CancellationToken ct) { var x = await _sender.Send(new GetRoleByIdQuery(id), ct); return x is null ? NotFound() : Ok(x); }
    [HttpPost] public async Task<IActionResult> Create(CreateRoleCommand command, CancellationToken ct) { var id = await _sender.Send(command, ct); return CreatedAtAction(nameof(GetById), new { id }, new { id }); }
    [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id, UpdateRoleCommand command, CancellationToken ct) { if (id != command.Id) return BadRequest(); await _sender.Send(command, ct); return NoContent(); }
    [HttpPost("{id:guid}/activate")] public async Task<IActionResult> Activate(Guid id, CancellationToken ct) { await _sender.Send(new ActivateRoleCommand(id), ct); return NoContent(); }
    [HttpPost("{id:guid}/deactivate")] public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct) { await _sender.Send(new DeactivateRoleCommand(id), ct); return NoContent(); }
}