
using AmirFix.Application.Features.Products.Activate;
using AmirFix.Application.Features.Products.Create;
using AmirFix.Application.Features.Products.Deactivate;
using AmirFix.Application.Features.Products.GetActives;
using AmirFix.Application.Features.Products.GetAll;
using AmirFix.Application.Features.Products.GetByBarcode;
using AmirFix.Application.Features.Products.GetByCode;
using AmirFix.Application.Features.Products.GetById;
using AmirFix.Application.Features.Products.GetByName;
using AmirFix.Application.Features.Products.GetProductsByBrand;
using AmirFix.Application.Features.Products.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly ISender _sender;

    public ProductsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetProductByIdQuery(id),
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("by-name")]
    public async Task<IActionResult> GetByName(
        [FromQuery] string name,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetProductByNameQuery(name),
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("by-code")]
    public async Task<IActionResult> GetByCode(
        [FromQuery] string code,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetProductByCodeQuery(code),
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("by-barcode")]
    public async Task<IActionResult> GetByBarcode(
        [FromQuery] string barcode,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetProductByBarcodeQuery(barcode),
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetAllProductsQuery(),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetActiveProductsQuery(),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("by-brand/{id:guid}")]
    public async Task<IActionResult> GetByBrand(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetProductsByBrandQuery(id),
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest("Route ID does not match product ID.");

        var result = await _sender.Send(command, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new ActivateProductCommand(id),
            cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new DeactivateProductCommand(id),
            cancellationToken);

        return Ok(result);
    }
}
