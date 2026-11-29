using AmirFix.Application.Features.ProductCategories.Create;
using AmirFix.Application.Features.ProductCategories.GetAll;
using AmirFix.Application.Features.ProductCategories.GetById;
using AmirFix.Application.Features.ProductCategories.Update;
using AmirFix.Application.Features.ProductCategories.Activate;
using AmirFix.Application.Features.ProductCategories.Deactivate;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductCategoriesController : ControllerBase
{
    private readonly ISender _sender;
    public ProductCategoriesController(ISender sender) 
    { 
        _sender = sender;
    }

    [HttpGet] 
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(new GetAllProductCategoriesQuery(), cancellationToken);
        return Ok(result);
    }
    [HttpGet("{id:guid}")] 
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(new GetProductCategoryByIdQuery(id), cancellationToken); 
        return Ok(result); 
    }
    [HttpPost] 
    public async Task<IActionResult> Create(CreateProductCategoryCommand command, CancellationToken cancellationToken) 
    { 
        var result = await _sender.Send(command, cancellationToken);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result); 
    }
    [HttpPut("{id:guid}")] 
    public async Task<IActionResult> Update(Guid id, UpdateProductCategoryCommand command, CancellationToken cancellationToken) 
    { 
        if (id != command.Id) 
            return BadRequest(); 
        
        await _sender.Send(command, cancellationToken); 
        
        return NoContent(); 
    }
    [HttpPost("{id:guid}/activate")] 
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken) 
    { 
        await _sender.Send(new ActivateProductCategoryCommand(id), cancellationToken);
        
        return NoContent(); 
    }
    [HttpPost("{id:guid}/deactivate")] 
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken) 
    { 
        await _sender.Send(new DeactivateProductCategoryCommand(id), cancellationToken); 
        
        return NoContent(); 
    }
}