using BlogCms.Api.Domain.Entities;

namespace BlogCms.Api.Services
{
    public interface IMediaService
    {
        Task<Media> UploadAsync(IFormFile file, int uploaderId);
        Task DeleteAsync(Media media);
        Task<string> GetSignedUrlAsync(string blobName, TimeSpan expiry);
    }
}
