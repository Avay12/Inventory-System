using InventorySystem.Infrastructure.Data;
using InventorySystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Dapper;
using InventorySystem.Core.Entities;
using InventorySystem.Core.Interfaces;

namespace InventorySystem.Infrastructure.Data;

public interface ISeedDataService
{
    Task SeedAsync();
}

public class SeedDataService : ISeedDataService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ISqlConnectionFactory _sqlConnectionFactory;

    public SeedDataService(
        ApplicationDbContext context, 
        UserManager<ApplicationUser> userManager,
        ISqlConnectionFactory sqlConnectionFactory)
    {
        _context = context;
        _userManager = userManager;
        _sqlConnectionFactory = sqlConnectionFactory;
    }

    public async Task SeedAsync()
    {
        using var connection = _sqlConnectionFactory.CreateConnection();
        
        // 1. Seed Tenant
        var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var tenantExists = await connection.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Tenants WHERE Id = @Id", new { Id = tenantId });
        
        if (tenantExists == 0)
        {
            await connection.ExecuteAsync(@"
                INSERT INTO Tenants (Id, Name, SubscriptionPlan, IsActive, CreatedAt)
                VALUES (@Id, @Name, @SubscriptionPlan, @IsActive, @CreatedAt)",
                new { Id = tenantId, Name = "Main Grocery Store", SubscriptionPlan = "Enterprise", IsActive = 1, CreatedAt = DateTime.UtcNow });
        }

        // 2. Seed Admin User
        var adminEmail = "admin@inventory.com";
        var user = await _userManager.FindByEmailAsync(adminEmail);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = "admin",
                Email = adminEmail,
                FirstName = "System",
                LastName = "Admin",
                TenantId = tenantId,
                EmailConfirmed = true
            };
            await _userManager.CreateAsync(user, "Admin@123");
        }

        // 3. Seed Default Category
        var categoryId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var categoryExists = await connection.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM Categories WHERE Id = @Id", new { Id = categoryId });
        
        if (categoryExists == 0)
        {
            await connection.ExecuteAsync(@"
                INSERT INTO Categories (Id, TenantId, Name, Description, CreatedAt)
                VALUES (@Id, @TenantId, @Name, @Description, @CreatedAt)",
                new { Id = categoryId, TenantId = tenantId, Name = "General", Description = "Default category", CreatedAt = DateTime.UtcNow });
        }
    }
}
