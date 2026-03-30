using InventorySystem.Core.Entities;
using InventorySystem.Core.Interfaces;
using MediatR;

namespace InventorySystem.Application.Features.Suppliers.Queries;

public record GetSuppliersQuery() : IRequest<IEnumerable<Supplier>>;

public class GetSuppliersQueryHandler : IRequestHandler<GetSuppliersQuery, IEnumerable<Supplier>>
{
    private readonly IRepository<Supplier> _supplierRepository;

    public GetSuppliersQueryHandler(IRepository<Supplier> supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<IEnumerable<Supplier>> Handle(GetSuppliersQuery request, CancellationToken cancellationToken)
    {
        return await _supplierRepository.ListAsync();
    }
}
