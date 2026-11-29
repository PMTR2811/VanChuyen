using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParcelDelivery.BLL;
using ParcelDelivery.Common;

namespace ParcelDelivery.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParcelsController : ControllerBase
{
    private readonly ParcelSvc _parcelSvc;

    public ParcelsController(ParcelSvc parcelSvc)
    {
        _parcelSvc = parcelSvc;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateParcelReq req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var rsp = await _parcelSvc.CreateAsync(req, userId);
        return Ok(rsp);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll([FromQuery] ParcelStatus? status, [FromQuery] CodStatus? codStatus)
    {
        var rsp = await _parcelSvc.GetAllAsync(status, codStatus);
        return Ok(rsp);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
        var rsp = await _parcelSvc.GetByIdAsync(id);
        if (!rsp.Success) return NotFound(rsp);
        return Ok(rsp);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateParcelReq req)
    {
        var rsp = await _parcelSvc.UpdateAsync(id, req);
        if (!rsp.Success) return BadRequest(rsp);
        return Ok(rsp);
    }

    [HttpGet("track/{trackingCode}")]
    [AllowAnonymous] // Công khai, không cần đăng nhập
    public async Task<IActionResult> Track(string trackingCode)
    {
        var rsp = await _parcelSvc.TrackByCodeAsync(trackingCode);
        if (!rsp.Success) return NotFound(rsp);
        return Ok(rsp);
    }
}