using System.ComponentModel.DataAnnotations;

namespace ParcelDelivery.Common;

public class RegisterReq
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Phone { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    // Chọn "Admin" hoặc "Shipper" (mặc định là Shipper)
    public UserRole Role { get; set; } = UserRole.Shipper;
}

public class LoginReq
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}