using AmirFix.Application.Features.Services.Activate;
using AmirFix.Application.Features.Services.Create;
using AmirFix.Application.Features.Services.Deactivate;
using AmirFix.Application.Features.Services.GetAll;
using AmirFix.Application.Features.Services.GetById;
using AmirFix.Application.Features.Services.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ServicesController : ControllerBase
{
    private readonly ISender _sender;
    public ServicesController(ISender sender) 
    { 
        _sender = sender;
    }

    [HttpGet] 
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(new GetAllServicesQuery(), cancellationToken);
        return Ok(result);
    }
    [HttpGet("{id:guid}")] 
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(new GetServiceByIdQuery(id), cancellationToken); 
        return Ok(result); 
    }
    [HttpPost] 
    public async Task<IActionResult> Create(CreateServiceCommand command, CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(command, cancellationToken);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result); 
    }
    [HttpPut("{id:guid}")] 
    public async Task<IActionResult> Update(Guid id, UpdateServiceCommand command, CancellationToken cancellationToken) 
    { 
        if (id != command.Id) 
            return BadRequest(); 
        
        await _sender.Send(command, cancellationToken); 
        
        return NoContent(); 
    }
    [HttpPost("{id:guid}/activate")] 
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken) 
    { 
        await _sender.Send(new ActivateServiceCommand(id), cancellationToken);
        
        return NoContent(); 
    }
    [HttpPost("{id:guid}/deactivate")] 
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken) 
    { 
        await _sender.Send(new DeactivateServiceCommand(id), cancellationToken); 
        
        return NoContent(); 
    }
}