using BlogCms.Api.Data;
using BlogCms.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize(Roles = "Admin")]
	public class UsersController : ControllerBase
	{
		private readonly BlogDbContext _db;
		public UsersController(BlogDbContext db) { _db = db; }

		[HttpGet]
		public async Task<ActionResult<IEnumerable<UserSummary>>> List()
		{
			var users = await _db.Users
				.AsNoTracking()
				.Select(u => new UserSummary
				{
					Id = u.Id,
					Email = u.Email,
					Username = u.Username,
					IsActive = u.IsActive,
					Role = _db.UserRoles.Where(ur => ur.UserId == u.Id).Select(ur => ur.Role.Name).FirstOrDefault() ?? "Blogger",
					CreatedAt = u.CreatedAt
				})
				.OrderBy(u => u.Id)
				.ToListAsync();
			return Ok(users);
		}

		[HttpPost("{id:int}/active")]
		public async Task<IActionResult> SetActive([FromRoute] int id, [FromBody] SetActiveRequest body)
		{
			var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
			if (user == null) return NotFound();
			user.IsActive = body.IsActive;
			await _db.SaveChangesAsync();
			return NoContent();
		}

		[HttpPost("{id:int}/role")]
		public async Task<IActionResult> SetRole([FromRoute] int id, [FromBody] RoleUpdateRequest body)
		{
			var user = await _db.Users.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Id == id);
			if (user == null) return NotFound();
			var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == body.RoleName);
			if (role == null) return BadRequest("Role not found");

			user.UserRoles.Clear();
			user.UserRoles.Add(new Domain.Entities.UserRole { UserId = user.Id, RoleId = role.Id });
			await _db.SaveChangesAsync();
			return NoContent();
		}
	}
}
