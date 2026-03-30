namespace InventorySystem.Core.Interfaces;

public interface ITenantProvider
{
    Guid GetTenantId();
}
