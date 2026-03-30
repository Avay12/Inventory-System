using InventorySystem.Core.Interfaces;

namespace InventorySystem.Core.Entities;

public class Category : EntityBase, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
