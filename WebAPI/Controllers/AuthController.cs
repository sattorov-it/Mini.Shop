using Application.DTOs;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly TokenService _tokenService;
    private readonly PasswordHasher<AppUser> _hasher = new();

    public AuthController(ApplicationDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Username и Password обязательны" });

        var exists = await _db.AppUsers.AnyAsync(u => u.Username == request.Username);
        if (exists)
            return Conflict(new { message = "Такой пользователь уже существует" });

        var user = new AppUser { Username = request.Username };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _db.AppUsers.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Регистрация прошла успешно" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Username и Password обязательны" });

        var user = await _db.AppUsers.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user is null)
            return Unauthorized(new { message = "Неверное имя пользователя или пароль" });

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Неверное имя пользователя или пароль" });

        var token = _tokenService.CreateToken(user);
        return Ok(new AuthResponse { Token = token });
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Вы вышли из системы. Удалите токен на клиенте." });
    }
}