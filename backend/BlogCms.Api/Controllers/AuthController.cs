using BCrypt.Net;
using BlogCms.Api.Data;
using BlogCms.Api.Domain.Entities;
using BlogCms.Api.DTOs;
using BlogCms.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly BlogDbContext _db;
    private readonly JwtTokenService _jwt;

    public AuthController(BlogDbContext db, JwtTokenService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.Email == request.Email || u.Username == request.Username))
        {
            return Conflict("Email or Username already exists");
        }

        var user = new User
        {
            Email = request.Email,
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Assign Blogger role by default if exists
        var bloggerRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "Blogger");
        if (bloggerRole != null)
        {
            _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = bloggerRole.Id });
            await _db.SaveChangesAsync();
        }

        var roleName = bloggerRole?.Name ?? "Blogger";
        var token = _jwt.GenerateToken(user, roleName);
        return Ok(new AuthResponse
        {
            Token = token,
            ExpiresIn = 31536000, // 365 days in seconds
            User = new { id = user.Id, username = user.Username, role = roleName }
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == request.UsernameOrEmail || u.Username == request.UsernameOrEmail);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized();
        }

        var roleName = user.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? "Blogger";
        var token = _jwt.GenerateToken(user, roleName);
        return Ok(new AuthResponse
        {
            Token = token,
            ExpiresIn = 31536000, // 365 days in seconds
            User = new { id = user.Id, username = user.Username, role = roleName }
        });
    }
}


