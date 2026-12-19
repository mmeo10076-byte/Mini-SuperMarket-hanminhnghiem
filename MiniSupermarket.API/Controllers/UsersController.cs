using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public sealed class UsersController : ControllerBase
{
    private readonly SupermarketDbContext _db;
    private readonly PasswordHasher<User> _hasher = new();
    public UsersController(SupermarketDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll() =>
        Ok(await _db.Users.AsNoTracking().OrderBy(user => user.UserId)
            .Select(user => new UserDto(user.UserId, user.Username, user.FullName, user.Role, user.IsActive))
            .ToListAsync());

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create(CreateUserRequest request)
    {
        var username = request.Username.Trim();
        var fullName = request.FullName.Trim();
        if (username.Length == 0 || fullName.Length == 0 || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Tên đăng nhập, họ tên và mật khẩu là bắt buộc." });
        if (await _db.Users.AnyAsync(user => user.Username == username))
            return Conflict(new { message = "Tên đăng nhập đã tồn tại." });
        if (!IsValidRole(request.Role)) return BadRequest(new { message = "Vai trò phải là Admin, Cashier hoặc Warehouse." });

        var user = new User { Username = username, FullName = fullName, Role = request.Role, IsActive = true };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        var result = new UserDto(user.UserId, user.Username, user.FullName, user.Role, user.IsActive);
        return Created($"/api/users/{user.UserId}", result);
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Password)) return BadRequest(new { message = "Mật khẩu mới không được để trống." });
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();
        user.PasswordHash = _hasher.HashPassword(user, request.Password);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id:int}/lock")]
    public async Task<IActionResult> ToggleLock(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();
        var currentUsername = User.FindFirstValue(ClaimTypes.Name);
        if (user.IsActive && string.Equals(currentUsername, user.Username, StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập." });
        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();
        return Ok(new UserDto(user.UserId, user.Username, user.FullName, user.Role, user.IsActive));
    }

    private static bool IsValidRole(string role) => new[] { "Admin", "Cashier", "Warehouse" }
        .Contains(role?.Trim(), StringComparer.OrdinalIgnoreCase);

    public sealed record UserDto(int Id, string Username, string FullName, string Role, bool IsActive);
    public sealed class CreateUserRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }
    public sealed class ResetPasswordRequest { public string Password { get; set; } = string.Empty; }
}
