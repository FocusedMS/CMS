using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using BlogCms.Api.Data;
using BlogCms.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace BlogCms.Api.Services
{
    public class MediaService : IMediaService
    {
        private readonly BlogDbContext _context;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;
        private readonly ILogger<MediaService> _logger;

        private readonly string? _publicBaseUrl;

        public MediaService(BlogDbContext context, IConfiguration configuration, ILogger<MediaService> logger)
        {
            _context = context;
            _logger = logger;
            
            var connectionString = configuration["AzureStorage:ConnectionString"];
            _publicBaseUrl = configuration["PublicBaseUrl"];
            if (string.IsNullOrEmpty(connectionString))
            {
                // Fallback to local file storage for development
                _blobServiceClient = null;
                _containerName = "local-storage";
            }
            else
            {
                _blobServiceClient = new BlobServiceClient(connectionString);
                _containerName = configuration["AzureStorage:ContainerName"] ?? "blog-cms-media";
            }
        }

        public async Task<Media> UploadAsync(IFormFile file, int uploaderId)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var contentType = file.ContentType;
            var sizeBytes = file.Length;

            // Get image dimensions
            int width = 0, height = 0;
            try
            {
                using var image = await Image.LoadAsync(file.OpenReadStream());
                width = image.Width;
                height = image.Height;

                // Resize if too large (max 1600px width)
                if (width > 1600)
                {
                    var ratio = (double)1600 / width;
                    var newHeight = (int)(height * ratio);
                    image.Mutate(x => x.Resize(1600, newHeight));
                    width = 1600;
                    height = newHeight;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not process image dimensions for {FileName}", fileName);
            }

            string url;
            if (_blobServiceClient != null)
            {
                // Azure Blob Storage
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                await containerClient.CreateIfNotExistsAsync();

                var blobClient = containerClient.GetBlobClient(fileName);
                
                // Reset stream position for upload
                file.OpenReadStream().Position = 0;
                await blobClient.UploadAsync(file.OpenReadStream(), new BlobHttpHeaders
                {
                    ContentType = contentType
                });

                url = blobClient.Uri.ToString();
            }
            else
            {
                // Local file storage (development fallback)
                var uploadsPath = Path.Combine("wwwroot", "uploads");
                Directory.CreateDirectory(uploadsPath);
                
                var filePath = Path.Combine(uploadsPath, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await file.CopyToAsync(stream);
                
                url = $"/uploads/{fileName}";
            }

            if (!string.IsNullOrEmpty(_publicBaseUrl))
            {
                if (url.StartsWith("/"))
                {
                    url = _publicBaseUrl.TrimEnd('/') + url;
                }
            }

            var media = new Media
            {
                Url = url,
                BlobName = fileName,
                ContentType = contentType,
                Width = width,
                Height = height,
                SizeBytes = sizeBytes,
                UploaderId = uploaderId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Media.Add(media);
            await _context.SaveChangesAsync();

            return media;
        }

        public async Task DeleteAsync(Media media)
        {
            if (_blobServiceClient != null)
            {
                // Azure Blob Storage
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient(media.BlobName);
                await blobClient.DeleteIfExistsAsync();
            }
            else
            {
                // Local file storage
                var filePath = Path.Combine("wwwroot", "uploads", media.BlobName);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }

            _context.Media.Remove(media);
            await _context.SaveChangesAsync();
        }

        public async Task<string> GetSignedUrlAsync(string blobName, TimeSpan expiry)
        {
            if (_blobServiceClient == null)
                throw new InvalidOperationException("Azure Blob Storage not configured");

            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            var blobClient = containerClient.GetBlobClient(blobName);
            
            // For now, return the direct URL - implement SAS token generation later
            return blobClient.Uri.ToString();
        }
    }
}
