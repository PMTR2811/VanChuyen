using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ParcelDelivery.BLL;
using ParcelDelivery.DAL;

var builder = WebApplication.CreateBuilder(args);

// 1. Kết nối PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Đăng ký các lớp DAL và BLL (Dependency Injection)
builder.Services.AddScoped<UserRep>();
builder.Services.AddScoped<AuthSvc>();
builder.Services.AddScoped<ParcelRep>();
builder.Services.AddScoped<ParcelSvc>();
builder.Services.AddScoped<DeliverySvc>();
builder.Services.AddScoped<ReportRep>();
builder.Services.AddScoped<ReportSvc>();
// 3. Cấu hình Controllers (hiển thị Enum dạng chuỗi trên JSON/Swagger)
builder.Services.AddControllers()
    .AddJsonOptions(opt => opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// 4. Cấu hình JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// 5. Cấu hình Swagger có nút Authorize nhập JWT Token
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Parcel Delivery API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Nhập JWT Token theo định dạng: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseDefaultFiles(); // Tự động mở index.html khi vào trang chủ "/"
app.UseStaticFiles();  // Cho phép phục vụ file HTML/CSS/JS từ thư mục wwwroot

app.UseAuthentication(); // Bắt buộc đặt trước UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();