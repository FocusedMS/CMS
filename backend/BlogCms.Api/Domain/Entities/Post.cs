using System.ComponentModel.DataAnnotations;

namespace BlogCms.Api.Domain.Entities;

public enum PostStatus
{
    Draft = 0,
    PendingReview = 1,
    Published = 2,
    Rejected = 3
}

public class Post
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(220)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Excerpt { get; set; }

    public string ContentHtml { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public PostStatus Status { get; set; } = PostStatus.Draft;

    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    public ICollection<SeoSnapshot> SeoSnapshots { get; set; } = new List<SeoSnapshot>();
}


