using Authentication_System.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore; // ต้องลง package Scalar.AspNetCore ก่อน
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SETTINGS & SERVICES ---

// ดึงค่าจาก appsettings.json
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? "Your_Super_Secret_Key_At_Least_32_Chars_Long");

// เพิ่ม Authentication พร้อมตั้งค่า JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// เพิ่ม CORS เพื่อให้ Angular (Port 4200) เรียกใช้งานได้
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();

// ตั้งค่า OpenAPI (.NET 10 Standard)
builder.Services.AddOpenApi();

var app = builder.Build();

// --- 2. MIDDLEWARE PIPELINE ---

if (app.Environment.IsDevelopment())
{
    // สร้าง Endpoint สำหรับไฟล์ openapi.json
    app.MapOpenApi();

    // เรียกใช้งาน Scalar UI (เข้าใช้งานผ่าน /scalar/v1)
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("EasyTest API Reference")
               .WithTheme(ScalarTheme.Moon) // เลือก Theme ได้ (Moon, Solarized, ฯลฯ)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();

// สำคัญมาก: ลำดับต้องเรียงแบบนี้
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();