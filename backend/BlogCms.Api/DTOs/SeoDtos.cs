namespace BlogCms.Api.DTOs
{
    public class SeoAnalysisRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Excerpt { get; set; }
        public string ContentHtml { get; set; } = string.Empty;
        public string? FocusKeyword { get; set; }
    }

    public class SeoAnalysisResult
    {
        public int Score { get; set; }
        public List<SeoSuggestion> Suggestions { get; set; } = new();
        public SeoMetrics Metrics { get; set; } = new();
    }

    public class SeoSuggestion
    {
        public string Type { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty; // info, warning, error
        public string? QuickFix { get; set; }
    }

    public class SeoMetrics
    {
        public int TitleLength { get; set; }
        public int ExcerptLength { get; set; }
        public int WordCount { get; set; }
        public int HeadingCount { get; set; }
        public int ImageCount { get; set; }
        public int ImageWithAltCount { get; set; }
        public int InternalLinkCount { get; set; }
        public int ExternalLinkCount { get; set; }
        public double ReadabilityScore { get; set; }
    }
}
