using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using golovin.Data;
using golovin.Models;
using golovin.Models.Auth;
using golovin.Services;

namespace golovin.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IJwtTokenService _jwtService;

    public AuthController(AppDbContext context, IJwtTokenService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (await _context.AppUsers.AnyAsync(u => u.Email == request.Email))
            return BadRequest(new { message = "Пользователь с таким email уже существует." });

        var user = new AppUser
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Address = request.Address,
            CreatedAt = DateTimeOffset.UtcNow,
            IsActive = true
        };

        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync();

        var token = _jwtService.GenerateToken(user);
        return Ok(new AuthResponse { Token = token, Name = user.Name, Email = user.Email });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.AppUsers.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { message = "Неверный email или пароль." });

        var token = _jwtService.GenerateToken(user);
        return Ok(new AuthResponse { Token = token, Name = user.Name, Email = user.Email });
    }
}
