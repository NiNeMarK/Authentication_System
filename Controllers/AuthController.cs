using Authentication_System.Models;
using Authentication_System.Data; // เพิ่ม namespace ของ Data
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore; // สำหรับ FirstOrDefaultAsync
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Authentication_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        // 1. Inject AppDbContext และ IConfiguration ผ่าน Constructor
        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto request)
        {
            if (request.Password != request.ConfirmPassword)
                return BadRequest("Passwords do not match.");

            // ตรวจสอบว่ามี Username นี้หรือยัง
            if (await _context.UserLogin.AnyAsync(u => u.Username == request.Username))
                return BadRequest("Username already exists.");

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // 2. บันทึกลงตาราง UsersLogin
            var newUser = new UserLogin
            {
                Username = request.Username,
                PasswordHash = passwordHash
                // CreatedAt = DateTime.UtcNow // ถ้ามีฟิลด์นี้ใน Model
            };

            _context.UserLogin.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Registration successful" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto request)
        {
            // 3. ดึงข้อมูลจาก DB ด้วย Username
            var user = await _context.UserLogin
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null)
                return Unauthorized("Invalid Username or Password.");

            // 4. ตรวจสอบ Password ที่ส่งมากับ Hash ใน DB
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized("Invalid Username or Password.");

            var token = CreateToken(user.Username);
            return Ok(new { token = token, username = user.Username });
        }

        private string CreateToken(string username)
        {
            List<Claim> claims = new List<Claim> {
                new Claim(ClaimTypes.Name, username)
            };

            // ดึง Key จาก appsettings.json แทนการ Hardcode
            var keyStr = _configuration.GetSection("Jwt:Key").Value ?? "Your_Super_Secret_Key_At_Least_32_Chars";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            var token = new JwtSecurityToken(
                issuer: _configuration.GetSection("Jwt:Issuer").Value,
                audience: _configuration.GetSection("Jwt:Audience").Value,
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}