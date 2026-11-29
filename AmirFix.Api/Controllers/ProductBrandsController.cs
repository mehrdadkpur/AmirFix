using AmirFix.Application.Features.ProductBrands.Activate;
using AmirFix.Application.Features.ProductBrands.Create;
using AmirFix.Application.Features.ProductBrands.Deactivate;
using AmirFix.Application.Features.ProductBrands.GetAll;
using AmirFix.Application.Features.ProductBrands.GetById;
using AmirFix.Application.Features.ProductBrands.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductBrandsController : ControllerBase
{
    private readonly ISender _sender;
    public ProductBrandsController(ISender sender) 
    { 
        _sender = sender;
    }

    [HttpGet] 
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(new GetAllProductBrandsQuery(), cancellationToken);
        return Ok(result);
    }
    [HttpGet("{id:guid}")] 
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(new GetProductBrandByIdQuery(id), cancellationToken); 
        return Ok(result); 
    }
    [HttpPost] 
    public async Task<IActionResult> Create(CreateProductBrandCommand command, CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(command, cancellationToken);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result); 
    }
    [HttpPut("{id:guid}")] 
    public async Task<IActionResult> Update(Guid id, UpdateProductBrandCommand command, CancellationToken cancellationToken) 
    { 
        if (id != command.Id) 
            return BadRequest(); 
        
        await _sender.Send(command, cancellationToken); 
        
        return NoContent(); 
    }
    [HttpPost("{id:guid}/activate")] 
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken) 
    { 
        await _sender.Send(new ActivateProductBrandCommand(id), cancellationToken);
        
        return NoContent(); 
    }
    [HttpPost("{id:guid}/deactivate")] 
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken) 
    { 
        await _sender.Send(new DeactivateProductBrandCommand(id), cancellationToken); 
        
        return NoContent(); 
    }
}