using AmirFix.Application.Features.Permissions.Create;
using AmirFix.Application.Features.Permissions.GetAll;
using AmirFix.Application.Features.Permissions.GetById;
using AmirFix.Application.Features.Permissions.Update;

using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PermissionsController : ControllerBase
{
    private readonly ISender _sender;
    public PermissionsController(ISender sender) => _sender = sender;
    [HttpGet] public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await _sender.Send(new GetAllPermissionsQuery(), ct));
    [HttpGet("{id:guid}")] public async Task<IActionResult> GetById(Guid id, CancellationToken ct) { var x = await _sender.Send(new GetPermissionByIdQuery(id), ct); return x is null ? NotFound() : Ok(x); }
    [HttpPost] public async Task<IActionResult> Create(CreatePermissionCommand command, CancellationToken ct) { var id = await _sender.Send(command, ct); return CreatedAtAction(nameof(GetById), new { id }, new { id }); }
    [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id, UpdatePermissionCommand command, CancellationToken ct) { if (id != command.Id) return BadRequest(); await _sender.Send(command, ct); return NoContent(); }

}