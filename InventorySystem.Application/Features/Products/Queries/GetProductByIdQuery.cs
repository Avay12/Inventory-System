using InventorySystem.Application.Features.Products.DTOs;
using InventorySystem.Core.Entities;
using InventorySystem.Core.Interfaces;
using MediatR;

namespace InventorySystem.Application.Features.Products.Queries;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IRepository<Product> _productRepository;

    public GetProductByIdQueryHandler(IRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product == null) return null;

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Barcode = product.Barcode,
            Sku = product.Sku,
            CategoryId = product.CategoryId,
            UnitOfMeasure = product.UnitOfMeasure,
            IsPerishable = product.IsPerishable,
            CurrentStockCount = product.CurrentStockCount
        };
    }
}
