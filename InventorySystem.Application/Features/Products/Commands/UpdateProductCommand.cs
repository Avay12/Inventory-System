using InventorySystem.Core.Entities;
using InventorySystem.Core.Interfaces;
using MediatR;

namespace InventorySystem.Application.Features.Products.Commands;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    string? Barcode,
    string? Sku,
    Guid CategoryId,
    decimal LowStockThreshold,
    decimal ReorderLevel,
    Guid? SupplierId
) : IRequest<bool>;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IRepository<Product> _productRepository;
    private readonly ITenantProvider _tenantProvider;

    public UpdateProductCommandHandler(IRepository<Product> productRepository, ITenantProvider tenantProvider)
    {
        _productRepository = productRepository;
        _tenantProvider = tenantProvider;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product == null) return false;

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Barcode = request.Barcode;
        product.Sku = request.Sku;
        product.CategoryId = request.CategoryId;
        product.LowStockThreshold = request.LowStockThreshold;
        product.ReorderLevel = request.ReorderLevel;
        product.SupplierId = request.SupplierId;

        await _productRepository.UpdateAsync(product);
        return true;
    }
}
