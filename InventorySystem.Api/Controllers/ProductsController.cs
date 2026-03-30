using InventorySystem.Application.Features.Products.Commands;
using InventorySystem.Application.Features.Products.DTOs;
using InventorySystem.Application.Features.Products.Queries;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Api.Controllers;

public class ProductsController : BaseApiController
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> Get(Guid id)
    {
        var result = await Mediator.Send(new GetProductByIdQuery(id));
        return result != null ? Ok(result) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateProductCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, UpdateProductCommand command)
    {
        if (id != command.Id) return BadRequest();
        var result = await Mediator.Send(command);
        return result ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var result = await Mediator.Send(new DeleteProductCommand(id));
        return result ? NoContent() : NotFound();
    }
}
