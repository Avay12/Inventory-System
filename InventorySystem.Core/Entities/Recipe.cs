using InventorySystem.Core.Interfaces;

namespace InventorySystem.Core.Entities;

public class Recipe : EntityBase, ITenantEntity
{
    public Guid TenantId { get; set; }
    
    // The product being sold (e.g., "Latte")
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    public bool IsActive { get; set; } = true;

    public ICollection<RecipeIngredient> Ingredients { get; set; } = new List<RecipeIngredient>();
}
