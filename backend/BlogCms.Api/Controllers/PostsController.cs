using BlogCms.Api.Data;
using BlogCms.Api.Domain.Entities;
using BlogCms.Api.DTOs;
using BlogCms.Api.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly BlogDbContext _db;

    public PostsController(BlogDbContext db)
    {
        _db = db;
    }

    [HttpGet("me")]
    [Authorize(Roles = "Blogger,Admin")]
    public async Task<ActionResult<PagedResult<PostResponse>>> MyPosts([FromQuery] string? status = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized();
        var query = _db.Posts.AsNoTracking().Where(p => p.AuthorId == userId);
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<PostStatus>(status, out var s))
        {
            query = query.Where(p => p.Status == s);
        }
        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(p => p.UpdatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PostResponse
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                Excerpt = p.Excerpt,
                ContentHtml = p.ContentHtml,
                CoverImageUrl = p.CoverImageUrl,
                Status = p.Status,
                AuthorId = p.AuthorId,
                AuthorUsername = p.Author.Username,
                CategoryId = p.CategoryId,
                PublishedAt = p.PublishedAt,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync();

        return Ok(new PagedResult<PostResponse> { Items = items, Page = page, PageSize = pageSize, Total = total });
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<PostResponse>>> List([FromQuery] string? status = "Published", [FromQuery] string? search = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = _db.Posts.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<PostStatus>(status, out var s))
        {
            query = query.Where(p => p.Status == s);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Title.Contains(search) || (p.Excerpt != null && p.Excerpt.Contains(search)));
        }
        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(p => p.PublishedAt).ThenByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PostResponse
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                Excerpt = p.Excerpt,
                ContentHtml = p.ContentHtml,
                CoverImageUrl = p.CoverImageUrl,
                Status = p.Status,
                AuthorId = p.AuthorId,
                AuthorUsername = p.Author.Username,
                CategoryId = p.CategoryId,
                PublishedAt = p.PublishedAt,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync();

        return Ok(new PagedResult<PostResponse> { Items = items, Page = page, PageSize = pageSize, Total = total });
    }

    [HttpGet("{slug}")]
    [AllowAnonymous]
    public async Task<ActionResult<PostResponse>> GetBySlug([FromRoute] string slug)
    {
        var post = await _db.Posts.AsNoTracking().FirstOrDefaultAsync(p => p.Slug == slug && p.Status == PostStatus.Published);
        if (post == null) return NotFound();

        return Ok(new PostResponse
        {
            Id = post.Id,
            Title = post.Title,
            Slug = post.Slug,
            Excerpt = post.Excerpt,
            ContentHtml = post.ContentHtml,
            CoverImageUrl = post.CoverImageUrl,
            Status = post.Status,
            AuthorId = post.AuthorId,
            AuthorUsername = (await _db.Users.AsNoTracking().Where(u => u.Id == post.AuthorId).Select(u => u.Username).FirstOrDefaultAsync()) ?? string.Empty,
            CategoryId = post.CategoryId,
            PublishedAt = post.PublishedAt,
            CreatedAt = post.CreatedAt,
            UpdatedAt = post.UpdatedAt
        });
    }

    // Added: GET by id for editor use
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Blogger,Admin")]
    public async Task<ActionResult<PostResponse>> GetById([FromRoute] int id)
    {
        var post = await _db.Posts.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (post == null) return NotFound();

        return Ok(new PostResponse
        {
            Id = post.Id,
            Title = post.Title,
            Slug = post.Slug,
            Excerpt = post.Excerpt,
            ContentHtml = post.ContentHtml,
            CoverImageUrl = post.CoverImageUrl,
            Status = post.Status,
            AuthorId = post.AuthorId,
            AuthorUsername = (await _db.Users.AsNoTracking().Where(u => u.Id == post.AuthorId).Select(u => u.Username).FirstOrDefaultAsync()) ?? string.Empty,
            CategoryId = post.CategoryId,
            PublishedAt = post.PublishedAt,
            CreatedAt = post.CreatedAt,
            UpdatedAt = post.UpdatedAt
        });
    }

    [HttpPost]
    [Authorize(Roles = "Blogger,Admin")]
    public async Task<ActionResult<PostResponse>> Create([FromBody] PostCreateRequest request)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized();
        var slugBase = SlugGenerator.Generate(request.Title);
        var slug = slugBase;
        var i = 1;
        while (await _db.Posts.AnyAsync(p => p.Slug == slug))
        {
            slug = $"{slugBase}-{i++}";
        }
        var post = new Post
        {
            Title = request.Title,
            Slug = slug,
            Excerpt = request.Excerpt,
            ContentHtml = request.ContentHtml,
            CategoryId = request.CategoryId,
            AuthorId = userId,
            Status = PostStatus.Draft
        };
        _db.Posts.Add(post);
        if (request.TagIds != null && request.TagIds.Count > 0)
        {
            foreach (var tagId in request.TagIds.Distinct())
            {
                _db.PostTags.Add(new PostTag { Post = post, TagId = tagId });
            }
        }
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBySlug), new { slug = post.Slug }, new PostResponse
        {
            Id = post.Id, Title = post.Title, Slug = post.Slug, Excerpt = post.Excerpt, ContentHtml = post.ContentHtml, Status = post.Status, AuthorId = post.AuthorId, CategoryId = post.CategoryId, CreatedAt = post.CreatedAt, UpdatedAt = post.UpdatedAt
        });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Blogger,Admin")]
    public async Task<ActionResult<PostResponse>> Update([FromRoute] int id, [FromBody] PostUpdateRequest request)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized();
        var post = await _db.Posts.Include(p => p.PostTags).FirstOrDefaultAsync(p => p.Id == id);
        if (post == null) return NotFound();
        if (post.AuthorId != userId && !User.IsInRole("Admin")) return Forbid();

        post.Title = request.Title;
        post.Excerpt = request.Excerpt;
        post.ContentHtml = request.ContentHtml;
        post.CategoryId = request.CategoryId;
        post.CoverImageUrl = request.CoverImageUrl;
        post.UpdatedAt = DateTime.UtcNow;

        // Update tags
        post.PostTags.Clear();
        if (request.TagIds != null && request.TagIds.Count > 0)
        {
            foreach (var tagId in request.TagIds.Distinct())
            {
                post.PostTags.Add(new PostTag { PostId = post.Id, TagId = tagId });
            }
        }

        await _db.SaveChangesAsync();
        return Ok(new PostResponse
        {
            Id = post.Id, Title = post.Title, Slug = post.Slug, Excerpt = post.Excerpt, ContentHtml = post.ContentHtml, CoverImageUrl = post.CoverImageUrl, Status = post.Status, AuthorId = post.AuthorId, CategoryId = post.CategoryId, PublishedAt = post.PublishedAt, CreatedAt = post.CreatedAt, UpdatedAt = post.UpdatedAt
        });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Blogger,Admin")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized();
        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id);
        if (post == null) return NotFound();
        if (post.AuthorId != userId && !User.IsInRole("Admin")) return Forbid();
        _db.Posts.Remove(post);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/submit")]
    [Authorize(Roles = "Blogger,Admin")]
    public async Task<IActionResult> Submit([FromRoute] int id)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized();
        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id);
        if (post == null) return NotFound();
        if (post.AuthorId != userId && !User.IsInRole("Admin")) return Forbid();
        post.Status = PostStatus.PendingReview;
        post.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok();
    }
}


