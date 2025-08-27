using System.Text;
using BlogCms.Api.Data;
using BlogCms.Api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Api.Controllers;

[ApiController]
public class SitemapController : ControllerBase
{
    private readonly BlogDbContext _db;
    private readonly IConfiguration _config;
    public SitemapController(BlogDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpGet("sitemap.xml")]
    public async Task<IActionResult> Sitemap()
    {
        var baseUrl = _config["Site:BaseUrl"] ?? "http://localhost:5173";
        var posts = await _db.Posts.AsNoTracking().Where(p => p.Status == PostStatus.Published)
            .OrderByDescending(p => p.PublishedAt)
            .Select(p => new { p.Slug, p.PublishedAt })
            .ToListAsync();
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
        foreach (var p in posts)
        {
            sb.AppendLine("  <url>");
            sb.AppendLine($"    <loc>{baseUrl}/posts/{p.Slug}</loc>");
            if (p.PublishedAt.HasValue)
            {
                sb.AppendLine($"    <lastmod>{p.PublishedAt:yyyy-MM-dd}</lastmod>");
            }
            sb.AppendLine("  </url>");
        }
        sb.AppendLine("</urlset>");
        return Content(sb.ToString(), "application/xml", Encoding.UTF8);
    }

    [HttpGet("robots.txt")]
    public IActionResult Robots()
    {
        var baseUrl = _config["Site:BaseUrl"] ?? "http://localhost:5173";
        var content = $"User-agent: *\nAllow: /\nSitemap: {baseUrl}/sitemap.xml\n";
        return Content(content, "text/plain", Encoding.UTF8);
    }
}


