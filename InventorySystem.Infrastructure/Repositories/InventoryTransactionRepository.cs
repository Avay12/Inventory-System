using Dapper;
using InventorySystem.Core.Entities;
using InventorySystem.Infrastructure.Data;
using InventorySystem.Core.Interfaces;

namespace InventorySystem.Infrastructure.Repositories;

public class InventoryTransactionRepository : BaseRepository<InventoryTransaction>
{
    public InventoryTransactionRepository(ISqlConnectionFactory connectionFactory, ITenantProvider tenantProvider) 
        : base(connectionFactory, tenantProvider, "InventoryTransactions")
    {
    }

    public override async Task<Guid> AddAsync(InventoryTransaction entity)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO InventoryTransactions (Id, TenantId, ProductId, Type, Quantity, Notes, UserId, CreatedAt)
            VALUES (@Id, @TenantId, @ProductId, @Type, @Quantity, @Notes, @UserId, @CreatedAt)";

        await connection.ExecuteAsync(sql, entity);
        return entity.Id;
    }

    public override Task<int> UpdateAsync(InventoryTransaction entity)
    {
        // Typically, inventory transactions are immutable for audit logs.
        // We throw an exception if updates are not allowed, or implement if needed.
        throw new NotSupportedException("Updating an inventory transaction is not allowed for audit integrity. Create an adjustment transaction instead.");
    }
}
