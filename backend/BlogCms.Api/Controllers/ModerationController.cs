using BlogCms.Api.Data;
using BlogCms.Api.Domain.Entities;
using BlogCms.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Api.Controllers;

[ApiController]
[Route("moderation")] 
[Authorize(Roles = "Admin")] 
public class ModerationController : ControllerBase
{
    private readonly BlogDbContext _db;
    public ModerationController(BlogDbContext db) { _db = db; }

    [HttpGet("posts")]
    public async Task<IActionResult> Queue([FromQuery] string status = "PendingReview", [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = _db.Posts.AsNoTracking();
        if (Enum.TryParse<PostStatus>(status, out var s))
        {
            query = query.Where(p => p.Status == s);
        }
        var total = await query.CountAsync();
        var items = await query
            .OrderBy(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new { p.Id, p.Title, p.Slug, p.AuthorId, p.CreatedAt, p.Status })
            .ToListAsync();
        var userIds = items.Select(x => x.AuthorId).Distinct().ToList();
        var userMap = await _db.Users.AsNoTracking().Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.Username);
        var itemsWithNames = items.Select(x => new { x.Id, x.Title, x.Slug, x.AuthorId, authorUsername = (userMap.TryGetValue(x.AuthorId, out var name) ? name : string.Empty), x.CreatedAt, x.Status });
        return Ok(new { items = itemsWithNames, page, pageSize, total });
    }

    [HttpPost("posts/{id:int}/approve")]
    public async Task<IActionResult> Approve([FromRoute] int id)
    {
        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id);
        if (post == null) return NotFound();
        post.Status = PostStatus.Published;
        post.PublishedAt = DateTime.UtcNow;
        post.UpdatedAt = DateTime.UtcNow;
        _db.AuditLogs.Add(new AuditLog { ActorId = GetCurrentUserId(), Action = "ApprovePost", Entity = nameof(Post), EntityId = post.Id, PayloadJson = "{}", CreatedAt = DateTime.UtcNow });
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpPost("posts/{id:int}/reject")]
    public async Task<IActionResult> Reject([FromRoute] int id, [FromBody] ModerationDecisionRequest body)
    {
        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id);
        if (post == null) return NotFound();
        post.Status = PostStatus.Rejected;
        post.UpdatedAt = DateTime.UtcNow;
        var reason = body?.Reason ?? string.Empty;
        _db.AuditLogs.Add(new AuditLog { ActorId = GetCurrentUserId(), Action = "RejectPost", Entity = nameof(Post), EntityId = post.Id, PayloadJson = System.Text.Json.JsonSerializer.Serialize(new { reason }), CreatedAt = DateTime.UtcNow });
        await _db.SaveChangesAsync();
        return Ok();
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        return int.TryParse(userIdClaim, out var id) ? id : 0;
    }
}


