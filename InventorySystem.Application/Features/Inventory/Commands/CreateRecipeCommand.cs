using InventorySystem.Core.Entities;
using InventorySystem.Core.Interfaces;
using MediatR;

namespace InventorySystem.Application.Features.Inventory.Commands;

public record CreateRecipeCommand(
    string Name,
    string Description,
    List<RecipeIngredientCommand> Ingredients
) : IRequest<Guid>;

public record RecipeIngredientCommand(
    Guid ProductId,
    decimal Quantity,
    string Unit
);

public class CreateRecipeCommandHandler : IRequestHandler<CreateRecipeCommand, Guid>
{
    private readonly IRepository<Recipe> _recipeRepository;
    private readonly ITenantProvider _tenantProvider;

    public CreateRecipeCommandHandler(IRepository<Recipe> recipeRepository, ITenantProvider tenantProvider)
    {
        _recipeRepository = recipeRepository;
        _tenantProvider = tenantProvider;
    }

    public async Task<Guid> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
    {
        var recipe = new Recipe
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantProvider.TenantId,
            Name = request.Name,
            Description = request.Description,
            Ingredients = request.Ingredients.Select(i => new RecipeIngredient
            {
                Id = Guid.NewGuid(),
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Unit = i.Unit
            }).ToList(),
            CreatedAt = DateTime.UtcNow
        };

        await _recipeRepository.AddAsync(recipe);
        return recipe.Id;
    }
}
