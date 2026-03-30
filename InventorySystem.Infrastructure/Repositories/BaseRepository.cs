using Dapper;
using InventorySystem.Core.Entities;
using InventorySystem.Core.Interfaces;
using InventorySystem.Infrastructure.Data;
using System.Data;

namespace InventorySystem.Infrastructure.Repositories;

public abstract class BaseRepository<T> : IRepository<T> where T : EntityBase
{
    protected readonly ISqlConnectionFactory _connectionFactory;
    protected readonly ITenantProvider _tenantProvider;
    protected readonly string _tableName;

    protected BaseRepository(ISqlConnectionFactory connectionFactory, ITenantProvider tenantProvider, string tableName)
    {
        _connectionFactory = connectionFactory;
        _tenantProvider = tenantProvider;
        _tableName = tableName;
    }

    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var tenantId = _tenantProvider.GetTenantId();
        
        string sql;
        if (typeof(ITenantEntity).IsAssignableFrom(typeof(T)))
        {
            sql = $"SELECT * FROM {_tableName} WHERE Id = @Id AND TenantId = @TenantId";
            return await connection.QueryFirstOrDefaultAsync<T>(sql, new { Id = id, TenantId = tenantId });
        }
        else
        {
            sql = $"SELECT * FROM {_tableName} WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<T>(sql, new { Id = id });
        }
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        var tenantId = _tenantProvider.GetTenantId();

        string sql;
        if (typeof(ITenantEntity).IsAssignableFrom(typeof(T)))
        {
            sql = $"SELECT * FROM {_tableName} WHERE TenantId = @TenantId";
            return await connection.QueryAsync<T>(sql, new { TenantId = tenantId });
        }
        else
        {
            sql = $"SELECT * FROM {_tableName}";
            return await connection.QueryAsync<T>(sql);
        }
    }

    // Concrete implementations will override Add and Update if needed for Dapper mapping
    public abstract Task<Guid> AddAsync(T entity);
    public abstract Task<int> UpdateAsync(T entity);

    public virtual async Task<int> DeleteAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var tenantId = _tenantProvider.GetTenantId();

        string sql;
        if (typeof(ITenantEntity).IsAssignableFrom(typeof(T)))
        {
            sql = $"DELETE FROM {_tableName} WHERE Id = @Id AND TenantId = @TenantId";
            return await connection.ExecuteAsync(sql, new { Id = id, TenantId = tenantId });
        }
        else
        {
            sql = $"DELETE FROM {_tableName} WHERE Id = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
