using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParcelDelivery.BLL;
using ParcelDelivery.Common;

namespace ParcelDelivery.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DeliveriesController : ControllerBase
{
    private readonly DeliverySvc _deliverySvc;

    public DeliveriesController(DeliverySvc deliverySvc)
    {
        _deliverySvc = deliverySvc;
    }

    [HttpPost("assign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignShipper([FromBody] AssignShipperReq req)
    {
        var rsp = await _deliverySvc.AssignShipperAsync(req);
        if (!rsp.Success) return BadRequest(rsp);
        return Ok(rsp);
    }

    [HttpGet("my-tasks")]
    [Authorize(Roles = "Shipper")]
    public async Task<IActionResult> GetMyTasks()
    {
        var shipperId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var rsp = await _deliverySvc.GetMyTasksAsync(shipperId);
        return Ok(rsp);
    }

    [HttpPatch("{parcelId}/status")]
    [Authorize(Roles = "Admin,Shipper")]
    public async Task<IActionResult> UpdateStatus(int parcelId, [FromBody] UpdateStatusReq req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var rsp = await _deliverySvc.UpdateStatusAsync(parcelId, req, userId);
        if (!rsp.Success) return BadRequest(rsp);
        return Ok(rsp);
    }

    [HttpPost("{parcelId}/fail")]
    [Authorize(Roles = "Admin,Shipper")]
    public async Task<IActionResult> ReportFailure(int parcelId, [FromBody] FailDeliveryReq req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var rsp = await _deliverySvc.ReportFailureAsync(parcelId, req, userId);
        if (!rsp.Success) return BadRequest(rsp);
        return Ok(rsp);
    }
}