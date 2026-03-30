using InventorySystem.Core.Entities;
using InventorySystem.Core.Interfaces;
using MediatR;
using Dapper;

namespace InventorySystem.Application.Features.Reports.Queries;

public record GetLowStockReportQuery : IRequest<IEnumerable<ProductLowStockDto>>;

public record ProductLowStockDto(
    Guid Id,
    string Name,
    string Sku,
    decimal CurrentStock,
    decimal Threshold,
    string Unit
);

public class GetLowStockReportQueryHandler : IRequestHandler<GetLowStockReportQuery, IEnumerable<ProductLowStockDto>>
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly ITenantProvider _tenantProvider;

    public GetLowStockReportQueryHandler(ISqlConnectionFactory connectionFactory, ITenantProvider tenantProvider)
    {
        _connectionFactory = connectionFactory;
        _tenantProvider = tenantProvider;
    }

    public async Task<IEnumerable<ProductLowStockDto>> Handle(GetLowStockReportQuery request, CancellationToken cancellationToken)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            SELECT 
                Id, 
                Name, 
                Sku, 
                CurrentStockCount AS CurrentStock, 
                LowStockThreshold AS Threshold,
                CASE UnitOfMeasure
                    WHEN 1 THEN 'Pieces'
                    WHEN 2 THEN 'Kilograms'
                    WHEN 3 THEN 'Grams'
                    WHEN 4 THEN 'Liters'
                    WHEN 5 THEN 'Milliliters'
                    WHEN 6 THEN 'Box'
                END AS Unit
            FROM Products
            WHERE TenantId = @TenantId 
              AND CurrentStockCount <= LowStockThreshold
              AND LowStockThreshold > 0";

        var results = await connection.QueryAsync<ProductLowStockDto>(sql, new { TenantId = _tenantProvider.GetTenantId() });
        return results;
    }
}
