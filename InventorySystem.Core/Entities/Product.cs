using InventorySystem.Core.Enums;
using InventorySystem.Core.Interfaces;

namespace InventorySystem.Core.Entities;

public class Product : EntityBase, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    public decimal Price { get; set; }
    public string? Barcode { get; set; }
    public string? Sku { get; set; }
    
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }
    
    public UnitOfMeasure UnitOfMeasure { get; set; }
    
    // Grocery specific
    public bool IsPerishable { get; set; }
    
    // Total calculated stock physically present
    public decimal CurrentStockCount { get; set; }
    
    // Enterprise specific
    public decimal LowStockThreshold { get; set; }
    public decimal ReorderLevel { get; set; }
    
    public Guid? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
}
