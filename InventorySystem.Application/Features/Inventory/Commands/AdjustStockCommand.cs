using InventorySystem.Core.Enums;
using MediatR;

namespace InventorySystem.Application.Features.Inventory.Commands;

public record AdjustStockCommand(
    Guid ProductId,
    decimal Quantity,
    TransactionType Type,
    string? Notes
) : IRequest<Guid>;

public class AdjustStockCommandHandler : IRequestHandler<AdjustStockCommand, Guid>
{
    private readonly Core.Interfaces.IRepository<Core.Entities.InventoryTransaction> _transactionRepository;
    private readonly Core.Interfaces.IRepository<Core.Entities.Product> _productRepository;
    private readonly Core.Interfaces.ITenantProvider _tenantProvider;

    public AdjustStockCommandHandler(
        Core.Interfaces.IRepository<Core.Entities.InventoryTransaction> transactionRepository,
        Core.Interfaces.IRepository<Core.Entities.Product> productRepository,
        Core.Interfaces.ITenantProvider tenantProvider)
    {
        _transactionRepository = transactionRepository;
        _productRepository = productRepository;
        _tenantProvider = tenantProvider;
    }

    public async Task<Guid> Handle(AdjustStockCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId);
        if (product == null) throw new KeyNotFoundException("Product not found");

        var transaction = new Core.Entities.InventoryTransaction
        {
            TenantId = _tenantProvider.GetTenantId(),
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            Type = request.Type,
            Notes = request.Notes,
            UserId = Guid.Empty // Link to current user in real implementation
        };

        // Update product stock count
        if (request.Type == TransactionType.StockIn || request.Type == TransactionType.Return)
            product.CurrentStockCount += request.Quantity;
        else if (request.Type == TransactionType.StockOut || request.Type == TransactionType.Sale)
            product.CurrentStockCount -= request.Quantity;
        else if (request.Type == TransactionType.Adjustment)
            product.CurrentStockCount = request.Quantity; // For adjustment, we might treat it as a new total or an offset. Here using as offset could be better, but often adjustment sets the new ground truth.

        await _productRepository.UpdateAsync(product);
        return await _transactionRepository.AddAsync(transaction);
    }
}
