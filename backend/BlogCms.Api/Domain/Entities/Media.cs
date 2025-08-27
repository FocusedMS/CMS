using System.ComponentModel.DataAnnotations;

namespace BlogCms.Api.Domain.Entities
{
    public class Media
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public string BlobName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public int Width { get; set; }
        public int Height { get; set; }
        public long SizeBytes { get; set; }
        public int UploaderId { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public User Uploader { get; set; } = null!;
    }
}


