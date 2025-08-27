using Microsoft.AspNetCore.Http;

namespace BlogCms.Api.DTOs;

public class UploadRequest
{
    public IFormFile? File { get; set; }
}


