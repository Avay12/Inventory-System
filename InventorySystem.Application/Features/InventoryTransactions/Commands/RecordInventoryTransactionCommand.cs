using InventorySystem.Core.Entities;
using InventorySystem.Core.Enums;
using InventorySystem.Core.Interfaces;
using MediatR;
using System.Data;
using Dapper;

namespace InventorySystem.Application.Features.InventoryTransactions.Commands;

public record RecordInventoryTransactionCommand(
    Guid ProductId,
    TransactionType Type,
    decimal Quantity,
    string? Notes,
    Guid UserId
) : IRequest<Guid>;

public class RecordInventoryTransactionCommandHandler : IRequestHandler<RecordInventoryTransactionCommand, Guid>
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly ITenantProvider _tenantProvider;
    private readonly IRecipeRepository _recipeRepository;

    public RecordInventoryTransactionCommandHandler(
        ISqlConnectionFactory connectionFactory, 
        ITenantProvider tenantProvider,
        IRecipeRepository recipeRepository)
    {
        _connectionFactory = connectionFactory;
        _tenantProvider = tenantProvider;
        _recipeRepository = recipeRepository;
    }

    public async Task<Guid> Handle(RecordInventoryTransactionCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantProvider.GetTenantId();
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var transactionId = Guid.NewGuid();
            
            // 1. Record the primary transaction
            const string insertTxSql = @"
                INSERT INTO InventoryTransactions (Id, TenantId, ProductId, Type, Quantity, Notes, UserId, CreatedAt)
                VALUES (@Id, @TenantId, @ProductId, @Type, @Quantity, @Notes, @UserId, @CreatedAt)";

            await connection.ExecuteAsync(insertTxSql, new
            {
                Id = transactionId,
                TenantId = tenantId,
                ProductId = request.ProductId,
                Type = (int)request.Type,
                Quantity = request.Quantity,
                Notes = request.Notes,
                UserId = request.UserId,
                CreatedAt = DateTime.UtcNow
            }, transaction);

            // 2. Handle Stock Deduction logic
            if (request.Type == TransactionType.Sale)
            {
                // Check if this product has a recipe (Composite Product)
                var recipe = await _recipeRepository.GetByProductIdAsync(request.ProductId);
                if (recipe != null)
                {
                    var ingredients = await _recipeRepository.GetIngredientsByRecipeIdAsync(recipe.Id);
                    foreach (var ingredient in ingredients)
                    {
                        // Deduct ingredient stock: Quantity sold * Ingredient quantity per unit
                        decimal deductionAmount = request.Quantity * ingredient.Quantity;
                        await UpdateStockAsync(connection, transaction, ingredient.ProductId, -deductionAmount, tenantId);
                    }
                }
                else
                {
                    // Direct product sale
                    await UpdateStockAsync(connection, transaction, request.ProductId, -request.Quantity, tenantId);
                }
            }
            else if (request.Type == TransactionType.StockIn || request.Type == TransactionType.Purchase)
            {
                await UpdateStockAsync(connection, transaction, request.ProductId, request.Quantity, tenantId);
            }
            else if (request.Type == TransactionType.StockOut || request.Type == TransactionType.Waste)
            {
                await UpdateStockAsync(connection, transaction, request.ProductId, -request.Quantity, tenantId);
            }
            else if (request.Type == TransactionType.Adjustment)
            {
                // For adjustments, we assume quantity passed is the DELTA.
                await UpdateStockAsync(connection, transaction, request.ProductId, request.Quantity, tenantId);
            }

            transaction.Commit();
            return transactionId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private async Task UpdateStockAsync(IDbConnection connection, IDbTransaction transaction, Guid productId, decimal delta, Guid tenantId)
    {
        const string updateStockSql = @"
            UPDATE Products 
            SET CurrentStockCount = CurrentStockCount + @Delta,
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id AND TenantId = @TenantId";

        await connection.ExecuteAsync(updateStockSql, new
        {
            Delta = delta,
            UpdatedAt = DateTime.UtcNow,
            Id = productId,
            TenantId = tenantId
        }, transaction);
    }
}
