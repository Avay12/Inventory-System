using InventorySystem.Core.Entities;
using InventorySystem.Core.Interfaces;

namespace InventorySystem.Core.Interfaces;

public interface IRecipeRepository : IRepository<Recipe>
{
    Task<Recipe?> GetByProductIdAsync(Guid productId);
    Task<IEnumerable<RecipeIngredient>> GetIngredientsByRecipeIdAsync(Guid recipeId);
}
