using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartLokalizator.Api.Data;
using SmartLokalizator.Api.DTOs;
using SmartLokalizator.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SmartLokalizator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest("Login i hasło są wymagane.");
        }

        var exists = await _context.AppUsers.AnyAsync(user => user.Login == dto.Login);

        if (exists)
        {
            return BadRequest("Użytkownik o takim loginie już istnieje.");
        }

        var user = new AppUser
        {
            Login = dto.Login
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(LoginDTO dto)
    {
        var user = await _context.AppUsers.FirstOrDefaultAsync(user => user.Login == dto.Login);

        if (user == null)
        {
            return Unauthorized("Nieprawidłowy login lub hasło.");
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized("Nieprawidłowy login lub hasło.");
        }

        var token = GenerateJwtToken(user);

        return Ok(token);
    }

    private string GenerateJwtToken(AppUser user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Login)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("KLUCZ_DO_PROJEKTU_MINIMUM_32_ZNAKI"));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}