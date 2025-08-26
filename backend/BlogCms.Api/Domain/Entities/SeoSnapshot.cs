namespace BlogCms.Api.Domain.Entities;

public class SeoSnapshot
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;
    public int Score { get; set; }
    public string SuggestionsJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}


