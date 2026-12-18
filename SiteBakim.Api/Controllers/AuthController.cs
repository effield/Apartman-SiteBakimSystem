using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiteBakim.Api.Data;
using SiteBakim.Api.Dtos;
using SiteBakim.Api.Entities;
using SiteBakim.Api.Services;

namespace SiteBakim.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly SiteBakimDbContext _context;
    private readonly ITokenService _tokenService;

    public AuthController(SiteBakimDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLower();
        if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(email) || dto.Password.Length < 6)
            return BadRequest(new { message = "Ad soyad, geçerli bir e-posta ve en az 6 karakterli parola zorunludur." });

        if (await _context.Users.AnyAsync(u => u.Email == email))
            return BadRequest(new { message = "Bu e-posta adresiyle kayıtlı bir kullanıcı zaten var." });

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 11),
            BlockName = string.IsNullOrWhiteSpace(dto.BlockName) ? "A Blok" : dto.BlockName.Trim(),
            ApartmentNo = dto.ApartmentNo > 0 ? dto.ApartmentNo : 1,
            RoleId = 1, // RESIDENT (Site Sakini)
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return StatusCode(201, new { message = "Site sakini kaydı tamamlandı. Şimdi giriş yapabilirsiniz." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var email = dto.Email.Trim().ToLower();
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized(new { message = "Geçersiz e-posta veya parola." });

        var roleName = user.Role!.Name;
        return Ok(new AuthResponseDto
        {
            Token = _tokenService.CreateToken(user, roleName),
            Email = user.Email,
            FullName = user.FullName,
            Role = roleName,
            BlockName = user.BlockName,
            ApartmentNo = user.ApartmentNo,
            ExpiresAt = DateTime.UtcNow.AddHours(2)
        });
    }
}
