using BlogCms.Api.DTOs;

namespace BlogCms.Api.Services
{
    public interface ISeoService
    {
        Task<SeoAnalysisResult> AnalyzeAsync(SeoAnalysisRequest request);
        Task<string> GenerateSitemapAsync();
        string GetRobotsTxt();
    }
}
