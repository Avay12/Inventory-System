using Dapper;
using InventorySystem.Core.Entities;
using InventorySystem.Infrastructure.Data;
using InventorySystem.Core.Interfaces;

namespace InventorySystem.Infrastructure.Repositories;

public class RecipeRepository : BaseRepository<Recipe>, IRecipeRepository
{
    public RecipeRepository(ISqlConnectionFactory connectionFactory, ITenantProvider tenantProvider) 
        : base(connectionFactory, tenantProvider, "Recipes")
    {
    }

    public async Task<Recipe?> GetByProductIdAsync(Guid productId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM Recipes WHERE ProductId = @ProductId AND TenantId = @TenantId AND IsActive = 1";
        return await connection.QueryFirstOrDefaultAsync<Recipe>(sql, new { ProductId = productId, TenantId = _tenantProvider.GetTenantId() });
    }

    public async Task<IEnumerable<RecipeIngredient>> GetIngredientsByRecipeIdAsync(Guid recipeId)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM RecipeIngredients WHERE RecipeId = @RecipeId AND TenantId = @TenantId";
        return await connection.QueryAsync<RecipeIngredient>(sql, new { RecipeId = recipeId, TenantId = _tenantProvider.GetTenantId() });
    }
}
