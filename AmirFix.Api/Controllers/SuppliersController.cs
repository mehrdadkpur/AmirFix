using AmirFix.Application.Features.Suppliers.Activate;
using AmirFix.Application.Features.Suppliers.Create;
using AmirFix.Application.Features.Suppliers.Deactivate;
using AmirFix.Application.Features.Suppliers.GetAll;
using AmirFix.Application.Features.Suppliers.GetById;
using AmirFix.Application.Features.Suppliers.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SuppliersController : ControllerBase
{
    private readonly ISender _sender;
    public SuppliersController(ISender sender) 
    { 
        _sender = sender;
    }

    [HttpGet] 
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(new GetAllSuppliersQuery(), cancellationToken);
        return Ok(result);
    }
    [HttpGet("{id:guid}")] 
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(new GetSupplierByIdQuery(id), cancellationToken); 
        return Ok(result); 
    }
    [HttpPost] 
    public async Task<IActionResult> Create(CreateSupplierCommand command, CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(command, cancellationToken);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result); 
    }
    [HttpPut("{id:guid}")] 
    public async Task<IActionResult> Update(Guid id, UpdateSupplierCommand command, CancellationToken cancellationToken) 
    { 
        if (id != command.Id) 
            return BadRequest(); 
        
        await _sender.Send(command, cancellationToken); 
        
        return NoContent(); 
    }
    [HttpPost("{id:guid}/activate")] 
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken) 
    { 
        await _sender.Send(new ActivateSupplierCommand(id), cancellationToken);
        
        return NoContent(); 
    }
    [HttpPost("{id:guid}/deactivate")] 
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken) 
    { 
        await _sender.Send(new DeactivateSupplierCommand(id), cancellationToken); 
        
        return NoContent(); 
    }
}