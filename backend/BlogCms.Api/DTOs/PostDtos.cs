using System.ComponentModel.DataAnnotations;
using BlogCms.Api.Domain.Entities;

namespace BlogCms.Api.DTOs;

public class PostCreateRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Excerpt { get; set; }

    [Required]
    public string ContentHtml { get; set; } = string.Empty;

    public int? CategoryId { get; set; }
    public List<int>? TagIds { get; set; }
}

public class PostUpdateRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Excerpt { get; set; }

    [Required]
    public string ContentHtml { get; set; } = string.Empty;

    public int? CategoryId { get; set; }
    public List<int>? TagIds { get; set; }
    public string? CoverImageUrl { get; set; }
}

public class PostResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Excerpt { get; set; }
    public string ContentHtml { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public PostStatus Status { get; set; }
    public int AuthorId { get; set; }
    public string? AuthorUsername { get; set; }
    public int? CategoryId { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = Array.Empty<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
}

public class ModerationDecisionRequest
{
    [Required]
    public string? Reason { get; set; }
}


