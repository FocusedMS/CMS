using System.Text.RegularExpressions;

namespace BlogCms.Api.Services;

public record SeoSuggestion(string Type, string Message, string Severity);

public class SeoResult
{
    public int Score { get; set; }
    public List<SeoSuggestion> Suggestions { get; set; } = new();
}

public class SeoService
{
    public SeoResult Analyze(string title, string? excerpt, string contentHtml, string? focusKeyword)
    {
        var suggestions = new List<SeoSuggestion>();
        int score = 100;

        // Title length
        if (title.Length < 45 || title.Length > 60)
        {
            suggestions.Add(new("title", "Keep title between 45–60 chars", "info"));
            score -= 5;
        }

        // Description length
        var descLen = (excerpt ?? string.Empty).Length;
        if (descLen < 120 || descLen > 160)
        {
            suggestions.Add(new("description", "Meta description 120–160 chars recommended", "info"));
            score -= 5;
        }

        // Content length
        var text = StripHtml(contentHtml);
        var words = Regex.Split(text.Trim(), "\\s+").Where(w => w.Length > 0).ToArray();
        if (words.Length < 600)
        {
            suggestions.Add(new("length", "Aim for 600+ words", "warn"));
            score -= 10;
        }

        // Heading checks
        var h1Count = Regex.Matches(contentHtml, "<h1", RegexOptions.IgnoreCase).Count;
        if (h1Count != 1)
        {
            suggestions.Add(new("headings", "Use exactly one H1", "warn"));
            score -= 5;
        }

        // Keyword checks
        if (!string.IsNullOrWhiteSpace(focusKeyword))
        {
            var kw = Regex.Escape(focusKeyword.Trim());
            var firstPara = Regex.Match(text, @"^.*$", RegexOptions.Multiline).Value;
            if (!Regex.IsMatch(title, kw, RegexOptions.IgnoreCase))
            {
                suggestions.Add(new("keyword", "Include focus keyword in title", "info"));
                score -= 5;
            }
            if (!Regex.IsMatch(firstPara, kw, RegexOptions.IgnoreCase))
            {
                suggestions.Add(new("keyword", "Mention keyword in the first paragraph", "info"));
                score -= 5;
            }
        }

        score = Math.Max(0, Math.Min(100, score));
        return new SeoResult { Score = score, Suggestions = suggestions };
    }

    private static string StripHtml(string html)
    {
        return Regex.Replace(html, "<[^>]+>", " ");
    }
}


