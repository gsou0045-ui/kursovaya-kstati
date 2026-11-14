using LibraryServer.Data;
using LibraryServer.Dtos;
using LibraryServer.Models;
using LibraryServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryServer.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LibraryDbContext _db;
    private readonly JwtService _jwt;
    public AuthController(LibraryDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) ||
            string.IsNullOrWhiteSpace(dto.Password) ||
            string.IsNullOrWhiteSpace(dto.FullName))
            return BadRequest(new {error = "Все поля обязательны"});

        if (await _db.Users.AnyAsync(u => u.Username == dto.Username))
            return BadRequest(new {error = "Логин уже занят"});

        var (hash, salt) = PasswordHasher.Hash(dto.Password);
        var user = new User
        {
            Username = dto.Username,
            PasswordHash = hash,
            Salt = salt,
            FullName = dto.FullName,
            Role = UserRole.Reader
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponseDto(token, user.Id, user.Username, user.FullName, user.Role.ToString()));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
        if (user is null)
            return Unauthorized(new {error = "Неверный логин или пароль"});

        if (!PasswordHasher.Verify(dto.Password, user.PasswordHash, user.Salt))
            return Unauthorized(new {error = "Неверный логин или пароль"});

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponseDto(token, user.Id, user.Username, user.FullName, user.Role.ToString()));
    }

    [HttpPatch("change-password")]
    [Authorize]
    public async Task<ActionResult<AuthResponseDto>> ChangePassword(ChangePasswordDto dto)
    {
        int userId = CurrentUser.GetId(HttpContext);
        var user = await _db.Users.FindAsync(userId);
        if (user is null) return Unauthorized();

        if (!PasswordHasher.Verify(dto.OldPassword, user.PasswordHash, user.Salt))
            return BadRequest(new {error = "Неверный старый пароль"});

        if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 6)
            return BadRequest(new {error = "Новый пароль слишком короткий (минимум 6 символов)"});

        var (hash, salt) = PasswordHasher.Hash(dto.NewPassword);
        user.PasswordHash = hash;
        user.Salt = salt;
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateToken(user);
        return Ok(new AuthResponseDto(token, user.Id, user.Username, user.FullName, user.Role.ToString()));
    }
}