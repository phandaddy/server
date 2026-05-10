using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServerPawWork.Data;
using ServerPawWork.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        // 1. Tìm user theo email
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        // 2. Kiểm tra tồn tại và mật khẩu
        //    (hiện tại so sánh thẳng vì chưa hash — sẽ nâng cấp sau)
        if (user == null || user.PasswordHash != request.Password)
            return Unauthorized(new { message = "Email hoặc mật khẩu không đúng" });

        // 3. Kiểm tra tài khoản có bị khóa không
        if (user.IsActive == false)
            return Unauthorized(new { message = "Tài khoản đã bị khóa" });

        // 4. Tạo JWT token
        var token = GenerateToken(user);

        return Ok(new
        {
            token,
            userId = user.UserId,
            fullName = user.FullName,
            email = user.Email,
            role = user.Role
        });
    }

    // ─── Hàm tạo token ───────────────────────────────
    private string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim("userId", user.UserId.ToString()),
            new Claim("email", user.Email),
            new Claim("role", user.Role),
            new Claim(ClaimTypes.Name, user.FullName)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(
                double.Parse(_config["Jwt:ExpireDays"]!)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

// ─── Model nhận request đăng nhập ────────────────────
public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}