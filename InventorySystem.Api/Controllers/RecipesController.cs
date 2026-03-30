using InventorySystem.Application.Features.Inventory.Commands;
using InventorySystem.Application.Features.Inventory.Queries;
using InventorySystem.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Api.Controllers;

public class RecipesController : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Recipe>>> Get()
    {
        return Ok(await Mediator.Send(new GetRecipesQuery()));
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateRecipeCommand command)
    {
        return Ok(await Mediator.Send(command));
    }
}
