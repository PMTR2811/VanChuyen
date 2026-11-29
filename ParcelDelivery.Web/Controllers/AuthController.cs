using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParcelDelivery.BLL;
using ParcelDelivery.Common;

namespace ParcelDelivery.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthSvc _authSvc;
    private readonly IConfiguration _config;

    public AuthController(AuthSvc authSvc, IConfiguration config)
    {
        _authSvc = authSvc;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterReq req)
    {
        var rsp = await _authSvc.RegisterAsync(req);
        if (!rsp.Success) return BadRequest(rsp);
        return Ok(rsp);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginReq req)
    {
        var rsp = await _authSvc.LoginAsync(
            req,
            _config["Jwt:Key"]!,
            _config["Jwt:Issuer"]!,
            _config["Jwt:Audience"]!
        );

        if (!rsp.Success) return Unauthorized(rsp);
        return Ok(rsp);
    }

    [HttpGet("shippers")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetShippers()
    {
        var rsp = await _authSvc.GetActiveShippersAsync();
        return Ok(rsp);
    }
}