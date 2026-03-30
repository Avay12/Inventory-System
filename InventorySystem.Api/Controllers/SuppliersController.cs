using InventorySystem.Application.Features.Suppliers.Commands;
using InventorySystem.Application.Features.Suppliers.Queries;
using InventorySystem.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Api.Controllers;

public class SuppliersController : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Supplier>>> Get()
    {
        return Ok(await Mediator.Send(new GetSuppliersQuery()));
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateSupplierCommand command)
    {
        return Ok(await Mediator.Send(command));
    }
}
