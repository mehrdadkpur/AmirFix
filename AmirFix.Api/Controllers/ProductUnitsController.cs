using AmirFix.Application.Features.ProductUnits.Activate;
using AmirFix.Application.Features.ProductUnits.Create;
using AmirFix.Application.Features.ProductUnits.Deactivate;
using AmirFix.Application.Features.ProductUnits.GetAll;
using AmirFix.Application.Features.ProductUnits.GetById;
using AmirFix.Application.Features.ProductUnits.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductUnitsController : ControllerBase
{
    private readonly ISender _sender;
    public ProductUnitsController(ISender sender) 
    { 
        _sender = sender;
    }

    [HttpGet] 
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(new GetAllProductUnitsQuery(), cancellationToken);
        return Ok(result);
    }
    [HttpGet("{id:guid}")] 
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(new GetProductUnitByIdQuery(id), cancellationToken); 
        return Ok(result); 
    }
    [HttpPost] 
    public async Task<IActionResult> Create(CreateProductUnitCommand command, CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(command, cancellationToken);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result); 
    }
    [HttpPut("{id:guid}")] 
    public async Task<IActionResult> Update(Guid id, UpdateProductUnitCommand command, CancellationToken cancellationToken) 
    { 
        if (id != command.Id) 
            return BadRequest(); 
        
        await _sender.Send(command, cancellationToken); 
        
        return NoContent(); 
    }
    [HttpPost("{id:guid}/activate")] 
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken) 
    { 
        await _sender.Send(new ActivateProductUnitCommand(id), cancellationToken);
        
        return NoContent(); 
    }
    [HttpPost("{id:guid}/deactivate")] 
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken) 
    { 
        await _sender.Send(new DeactivateProductUnitCommand(id), cancellationToken); 
        
        return NoContent(); 
    }
}