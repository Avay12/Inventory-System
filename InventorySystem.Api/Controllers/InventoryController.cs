using InventorySystem.Application.Features.InventoryTransactions.Commands;
using InventorySystem.Application.Features.Reports.Queries;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Api.Controllers;

public class InventoryController : BaseApiController
{
    [HttpPost("transaction")]
    public async Task<ActionResult<Guid>> RecordTransaction(RecordInventoryTransactionCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpGet("reports/low-stock")]
    public async Task<ActionResult<IEnumerable<ProductLowStockDto>>> GetLowStockReport()
    {
        return Ok(await Mediator.Send(new GetLowStockReportQuery()));
    }
}
