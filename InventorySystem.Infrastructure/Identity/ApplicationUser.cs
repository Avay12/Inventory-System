using Microsoft.AspNetCore.Identity;

namespace InventorySystem.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    // Custom properties for enterprise level
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Guid TenantId { get; set; } // Link user to a tenant
    public bool IsActive { get; set; } = true;
}
