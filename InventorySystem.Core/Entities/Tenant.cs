namespace InventorySystem.Core.Entities;

public class Tenant : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string SubscriptionPlan { get; set; } = "Free"; 
    public bool IsActive { get; set; } = true;
}
