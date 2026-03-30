using InventorySystem.Core.Entities;
using InventorySystem.Core.Enums;
using InventorySystem.Core.Interfaces;
using MediatR;

namespace InventorySystem.Application.Features.Products.Commands;

public record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    string? Barcode,
    string? Sku,
    Guid CategoryId,
    UnitOfMeasure UnitOfMeasure,
    bool IsPerishable
) : IRequest<Guid>;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IRepository<Product> _productRepository;
    private readonly ITenantProvider _tenantProvider;

    public CreateProductCommandHandler(IRepository<Product> productRepository, ITenantProvider tenantProvider)
    {
        _productRepository = productRepository;
        _tenantProvider = tenantProvider;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            TenantId = _tenantProvider.GetTenantId(),
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Barcode = request.Barcode,
            Sku = request.Sku,
            CategoryId = request.CategoryId,
            UnitOfMeasure = request.UnitOfMeasure,
            IsPerishable = request.IsPerishable,
            CurrentStockCount = 0
        };

        return await _productRepository.AddAsync(product);
    }
}
