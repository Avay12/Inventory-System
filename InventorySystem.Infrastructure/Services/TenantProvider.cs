using InventorySystem.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace InventorySystem.Infrastructure.Services;

public class TenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid GetTenantId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return Guid.Empty;

        // In a real-world enterprise scenario, TenantId should be part of the JWT claims.
        // For development or if we use subdomains/headers, we check those as well.
        
        var tenantIdClaim = httpContext.User.FindFirst("tenant_id")?.Value;
        if (Guid.TryParse(tenantIdClaim, out var tenantId))
        {
            return tenantId;
        }

        // Fallback to Header for testing/API clients that might not have a full JWT yet
        if (httpContext.Request.Headers.TryGetValue("X-Tenant-Id", out var headerValue) && 
            Guid.TryParse(headerValue, out var headerTenantId))
        {
            return headerTenantId;
        }

        return Guid.Empty;
    }
}
