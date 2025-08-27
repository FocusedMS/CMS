using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlogCms.Api.Data;
using BlogCms.Api.Domain.Entities;
using BlogCms.Api.Services;
using BlogCms.Api.DTOs;
using System.Security.Claims;

namespace BlogCms.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MediaController : ControllerBase
    {
        private readonly BlogDbContext _context;
        private readonly IMediaService _mediaService;
        private readonly ILogger<MediaController> _logger;

        public MediaController(BlogDbContext context, IMediaService mediaService, ILogger<MediaController> logger)
        {
            _context = context;
            _mediaService = mediaService;
            _logger = logger;
        }

        [HttpPost("upload")]
        public async Task<ActionResult<MediaUploadResponse>> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file provided");

            if (file.Length > 10 * 1024 * 1024) // 10MB limit
                return BadRequest("File size exceeds 10MB limit");

            var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
            if (!allowedTypes.Contains(file.ContentType.ToLower()))
                return BadRequest("Only image files are allowed");

            try
            {
                var userId = GetCurrentUserId();
                var media = await _mediaService.UploadAsync(file, userId);

                return Ok(new MediaUploadResponse
                {
                    Id = media.Id,
                    Url = media.Url,
                    Width = media.Width,
                    Height = media.Height,
                    SizeBytes = media.SizeBytes,
                    ContentType = media.ContentType
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading media file");
                return StatusCode(500, "Error uploading file");
            }
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<MediaDto>>> GetMyMedia([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetCurrentUserId();
            var query = _context.Media
                .Where(m => m.UploaderId == userId)
                .OrderByDescending(m => m.CreatedAt);

            var total = await query.CountAsync();
            var media = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new MediaDto
                {
                    Id = m.Id,
                    Url = m.Url,
                    Width = m.Width,
                    Height = m.Height,
                    SizeBytes = m.SizeBytes,
                    ContentType = m.ContentType,
                    CreatedAt = m.CreatedAt
                })
                .ToListAsync();

            return Ok(new PagedResult<MediaDto>
            {
                Items = media,
                Total = total,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            var media = await _context.Media
                .FirstOrDefaultAsync(m => m.Id == id && m.UploaderId == userId);

            if (media == null)
                return NotFound();

            try
            {
                await _mediaService.DeleteAsync(media);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting media file");
                return StatusCode(500, "Error deleting file");
            }
        }

        private int GetCurrentUserId()
        {
            // Try multiple ways to get the user ID from the token
            var userIdClaim = User.FindFirst("sub")?.Value 
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("nameid")?.Value;
                
            if (string.IsNullOrEmpty(userIdClaim))
            {
                // Log the available claims for debugging
                var claims = User.Claims.Select(c => $"{c.Type}: {c.Value}").ToList();
                throw new UnauthorizedAccessException($"User ID not found in token. Available claims: {string.Join(", ", claims)}");
            }
            return int.Parse(userIdClaim);
        }
    }

    public class MediaUploadResponse
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public int Width { get; set; }
        public int Height { get; set; }
        public long SizeBytes { get; set; }
        public string ContentType { get; set; } = string.Empty;
    }

    public class MediaDto
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public int Width { get; set; }
        public int Height { get; set; }
        public long SizeBytes { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}


