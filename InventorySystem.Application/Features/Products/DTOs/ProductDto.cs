using InventorySystem.Core.Enums;

namespace InventorySystem.Application.Features.Products.DTOs;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? Barcode { get; set; }
    public string? Sku { get; set; }
    public Guid CategoryId { get; set; }
    public UnitOfMeasure UnitOfMeasure { get; set; }
    public bool IsPerishable { get; set; }
    public decimal CurrentStockCount { get; set; }
}
