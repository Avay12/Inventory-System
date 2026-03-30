using InventorySystem.Core.Interfaces;

namespace InventorySystem.Core.Entities;

public class Supplier : EntityBase, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? TaxId { get; set; }
    
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
