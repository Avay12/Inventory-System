using Dapper;
using InventorySystem.Core.Entities;
using InventorySystem.Infrastructure.Data;
using InventorySystem.Core.Interfaces;

namespace InventorySystem.Infrastructure.Repositories;

public class CategoryRepository : BaseRepository<Category>
{
    public CategoryRepository(ISqlConnectionFactory connectionFactory, ITenantProvider tenantProvider) 
        : base(connectionFactory, tenantProvider, "Categories")
    {
    }

    public override async Task<Guid> AddAsync(Category entity)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO Categories (Id, TenantId, Name, Description, CreatedAt)
            VALUES (@Id, @TenantId, @Name, @Description, @CreatedAt)";

        await connection.ExecuteAsync(sql, entity);
        return entity.Id;
    }

    public override async Task<int> UpdateAsync(Category entity)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            UPDATE Categories 
            SET Name = @Name, 
                Description = @Description, 
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id AND TenantId = @TenantId";

        entity.UpdatedAt = DateTime.UtcNow;
        return await connection.ExecuteAsync(sql, entity);
    }
}
