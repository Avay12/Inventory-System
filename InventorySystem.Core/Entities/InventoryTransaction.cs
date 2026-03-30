using InventorySystem.Core.Enums;
using InventorySystem.Core.Interfaces;

namespace InventorySystem.Core.Entities;

public class InventoryTransaction : EntityBase, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    
    public TransactionType Type { get; set; }
    public decimal Quantity { get; set; }
    
    public string? Notes { get; set; }
    public Guid UserId { get; set; } // The user who performed the transaction
}
