using InventorySystem.Core.Interfaces;

namespace InventorySystem.Core.Entities;

public class RecipeIngredient : EntityBase, ITenantEntity
{
    public Guid TenantId { get; set; }
    
    public Guid RecipeId { get; set; }
    public Recipe? Recipe { get; set; }
    
    // The "Raw Material" being used (e.g., "Milk")
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    
    public decimal Quantity { get; set; }
}
