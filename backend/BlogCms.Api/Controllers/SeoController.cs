using Microsoft.AspNetCore.Mvc;
using BlogCms.Api.DTOs;
using BlogCms.Api.Services;
using BlogCms.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class SeoController : ControllerBase
	{
		private readonly SeoService _seo;
		private readonly BlogDbContext _db;

		public SeoController(SeoService seo, BlogDbContext db)
		{
			_seo = seo;
			_db = db;
		}

		[HttpPost("analyze")]
		public ActionResult<SeoAnalysisResult> Analyze([FromBody] SeoAnalysisRequest request)
		{
			var analysis = _seo.Analyze(request.Title, request.Excerpt, request.ContentHtml, request.FocusKeyword);
			var metrics = new SeoMetrics
			{
				TitleLength = request.Title.Length,
				ExcerptLength = request.Excerpt?.Length ?? 0,
				WordCount = System.Text.RegularExpressions.Regex.Split(System.Text.RegularExpressions.Regex.Replace(request.ContentHtml, "<[^>]+>", " ").Trim(), "\\s+").Where(w => w.Length > 0).Count(),
				HeadingCount = System.Text.RegularExpressions.Regex.Matches(request.ContentHtml, "<h[1-6]", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Count,
				ImageCount = System.Text.RegularExpressions.Regex.Matches(request.ContentHtml, "<img", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Count,
				ImageWithAltCount = System.Text.RegularExpressions.Regex.Matches(request.ContentHtml, "<img[^>]*alt=", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Count,
				InternalLinkCount = System.Text.RegularExpressions.Regex.Matches(request.ContentHtml, "<a[^>]*href=\"/", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Count,
				ExternalLinkCount = System.Text.RegularExpressions.Regex.Matches(request.ContentHtml, "<a[^>]*href=\"http", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Count,
				ReadabilityScore = 70.0
			};

			return Ok(new SeoAnalysisResult
			{
				Score = analysis.Score,
				Suggestions = analysis.Suggestions.Select(s => new BlogCms.Api.DTOs.SeoSuggestion { Type = s.Type, Message = s.Message, Severity = s.Severity }).ToList(),
				Metrics = metrics
			});
		}

		[HttpGet("sitemap.xml")]
		public async Task<ActionResult> GetSitemap()
		{
			var baseUrl = HttpContext.Request.Scheme + "://" + HttpContext.Request.Host.Value;
			var posts = await _db.Posts.AsNoTracking().Where(p => p.Status == Domain.Entities.PostStatus.Published).OrderByDescending(p => p.PublishedAt).ToListAsync();
			var sb = new System.Text.StringBuilder();
			sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
			sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
			foreach (var p in posts)
			{
				var lastmod = (p.PublishedAt ?? p.UpdatedAt).ToString("yyyy-MM-dd");
				sb.AppendLine("  <url>");
				sb.AppendLine($"    <loc>{baseUrl}/posts/{p.Slug}</loc>");
				sb.AppendLine($"    <lastmod>{lastmod}</lastmod>");
				sb.AppendLine("    <changefreq>weekly</changefreq>");
				sb.AppendLine("    <priority>0.7</priority>");
				sb.AppendLine("  </url>");
			}
			sb.AppendLine("</urlset>");
			return Content(sb.ToString(), "application/xml");
		}

		[HttpGet("robots.txt")]
		public ActionResult GetRobotsTxt()
		{
			var baseUrl = HttpContext.Request.Scheme + "://" + HttpContext.Request.Host.Value;
			var robots = $"User-agent: *\nAllow: /\nDisallow: /admin/\nDisallow: /api/\n\nSitemap: {baseUrl}/api/seo/sitemap.xml";
			return Content(robots, "text/plain");
		}
	}
}


