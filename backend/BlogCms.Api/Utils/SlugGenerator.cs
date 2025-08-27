using System.Text;
using System.Text.RegularExpressions;

namespace BlogCms.Api.Utils;

public static class SlugGenerator
{
    public static string Generate(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        var normalized = input.Trim().ToLowerInvariant();
        normalized = Regex.Replace(normalized, @"[^a-z0-9\s-]", "");
        normalized = Regex.Replace(normalized, @"\s+", "-").Trim('-');
        normalized = Regex.Replace(normalized, @"-+", "-");
        return normalized;
    }
}


