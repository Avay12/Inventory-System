using InventorySystem.Core.Entities;
using InventorySystem.Core.Interfaces;
using MediatR;

namespace InventorySystem.Application.Features.Suppliers.Commands;

public record CreateSupplierCommand(
    string Name,
    string? Email,
    string? Phone,
    string? Address,
    string? ContactPerson
) : IRequest<Guid>;

public class CreateSupplierCommandHandler : IRequestHandler<CreateSupplierCommand, Guid>
{
    private readonly IRepository<Supplier> _supplierRepository;
    private readonly ITenantProvider _tenantProvider;

    public CreateSupplierCommandHandler(IRepository<Supplier> supplierRepository, ITenantProvider tenantProvider)
    {
        _supplierRepository = supplierRepository;
        _tenantProvider = tenantProvider;
    }

    public async Task<Guid> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = new Supplier
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantProvider.TenantId,
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            ContactPerson = request.ContactPerson,
            CreatedAt = DateTime.UtcNow
        };

        await _supplierRepository.AddAsync(supplier);
        return supplier.Id;
    }
}
