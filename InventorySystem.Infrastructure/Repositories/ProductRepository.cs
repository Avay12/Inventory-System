using Dapper;
using InventorySystem.Core.Entities;
using InventorySystem.Infrastructure.Data;
using InventorySystem.Core.Interfaces;

namespace InventorySystem.Infrastructure.Repositories;

public class ProductRepository : BaseRepository<Product>
{
    public ProductRepository(ISqlConnectionFactory connectionFactory, ITenantProvider tenantProvider) 
        : base(connectionFactory, tenantProvider, "Products")
    {
    }

    public override async Task<Guid> AddAsync(Product entity)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO Products (Id, TenantId, Name, Description, Price, Barcode, Sku, CategoryId, UnitOfMeasure, IsPerishable, CurrentStockCount, LowStockThreshold, ReorderLevel, SupplierId, CreatedAt)
            VALUES (@Id, @TenantId, @Name, @Description, @Price, @Barcode, @Sku, @CategoryId, @UnitOfMeasure, @IsPerishable, @CurrentStockCount, @LowStockThreshold, @ReorderLevel, @SupplierId, @CreatedAt)";

        await connection.ExecuteAsync(sql, entity);
        return entity.Id;
    }

    public override async Task<int> UpdateAsync(Product entity)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            UPDATE Products 
            SET Name = @Name, 
                Description = @Description, 
                Price = @Price, 
                Barcode = @Barcode, 
                Sku = @Sku, 
                CategoryId = @CategoryId, 
                UnitOfMeasure = @UnitOfMeasure, 
                IsPerishable = @IsPerishable,
                LowStockThreshold = @LowStockThreshold,
                ReorderLevel = @ReorderLevel,
                SupplierId = @SupplierId,
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id AND TenantId = @TenantId";

        entity.UpdatedAt = DateTime.UtcNow;
        return await connection.ExecuteAsync(sql, entity);
    }
}
