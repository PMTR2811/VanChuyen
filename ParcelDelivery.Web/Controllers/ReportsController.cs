using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParcelDelivery.BLL;
using ParcelDelivery.Common;

namespace ParcelDelivery.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ReportsController : ControllerBase
{
    private readonly ReportSvc _reportSvc;

    public ReportsController(ReportSvc reportSvc)
    {
        _reportSvc = reportSvc;
    }

    [HttpGet("cod-pending")]
    public async Task<IActionResult> GetCodPending()
    {
        var rsp = await _reportSvc.GetCodPendingAsync();
        return Ok(rsp);
    }

    [HttpPost("cod-reconcile")]
    public async Task<IActionResult> ReconcileCod([FromBody] ReconcileCodReq req)
    {
        var rsp = await _reportSvc.ReconcileCodAsync(req);
        if (!rsp.Success) return BadRequest(rsp);
        return Ok(rsp);
    }

    [HttpGet("delivery-summary")]
    public async Task<IActionResult> GetDeliverySummary([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var rsp = await _reportSvc.GetDeliverySummaryAsync(fromDate, toDate);
        return Ok(rsp);
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenue([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var rsp = await _reportSvc.GetRevenueAsync(fromDate, toDate);
        return Ok(rsp);
    }
}