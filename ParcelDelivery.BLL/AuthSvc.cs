using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using ParcelDelivery.Common;
using ParcelDelivery.DAL;
using ParcelDelivery.DAL.Entities;

namespace ParcelDelivery.BLL;

public class AuthSvc
{
    private readonly UserRep _userRep;

    public AuthSvc(UserRep userRep)
    {
        _userRep = userRep;
    }

    public async Task<SingleRsp> RegisterAsync(RegisterReq req)
    {
        var rsp = new SingleRsp();

        var existing = await _userRep.GetByEmailAsync(req.Email);
        if (existing != null)
        {
            rsp.SetError("Email này đã được đăng ký.");
            return rsp;
        }

        var user = new User
        {
            FullName = req.FullName,
            Phone = req.Phone,
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Role = req.Role,
            IsActive = true
        };

        await _userRep.CreateAsync(user);

        rsp.Message = "Đăng ký tài khoản thành công.";
        rsp.Data = new { user.Id, user.FullName, user.Email, Role = user.Role.ToString() };
        return rsp;
    }

    public async Task<SingleRsp> LoginAsync(LoginReq req, string jwtKey, string jwtIssuer, string jwtAudience)
    {
        var rsp = new SingleRsp();

        var user = await _userRep.GetByEmailAsync(req.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        {
            rsp.SetError("Email hoặc mật khẩu không chính xác.");
            return rsp;
        }

        if (!user.IsActive)
        {
            rsp.SetError("Tài khoản đã bị khóa.");
            return rsp;
        }

        var token = GenerateJwtToken(user, jwtKey, jwtIssuer, jwtAudience);

        rsp.Message = "Đăng nhập thành công.";
        rsp.Data = new
        {
            Token = token,
            User = new { user.Id, user.FullName, user.Email, Role = user.Role.ToString() }
        };
        return rsp;
    }

    public async Task<SingleRsp> GetActiveShippersAsync()
    {
        var rsp = new SingleRsp();
        var shippers = await _userRep.GetActiveShippersAsync();

        rsp.Data = shippers.Select(s => new
        {
            s.Id,
            s.FullName,
            s.Phone,
            s.Email
        });
        return rsp;
    }

    private string GenerateJwtToken(User user, string jwtKey, string jwtIssuer, string jwtAudience)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}