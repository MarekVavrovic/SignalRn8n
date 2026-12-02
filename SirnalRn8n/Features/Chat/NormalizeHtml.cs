using System.Text.RegularExpressions;
using Ganss.Xss;

namespace SirnalRn8n.Features.Chat;

public class HtmlNormalizer : IHtmlNormalizer
{
    private static readonly Regex EmptyParagraph =
        new(@"<p>\s*(?:&nbsp;|\u00A0|\s)*\s*</p>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex MultipleBreaks =
        new(@"(?:<br\s*/?>\s*){2,}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex ParagraphGap =
        new(@"\s*</p>\s*<p\s*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex TagGap =
        new(@">\s+<", RegexOptions.Singleline | RegexOptions.Compiled);

    private readonly HtmlSanitizer _sanitizer;

    public HtmlNormalizer()
    {
        _sanitizer = new HtmlSanitizer();

        // Start from an explicit allow-list instead of the defaults
        _sanitizer.AllowedTags.Clear();
        foreach (var tag in new[]
        {
            "p", "br", "hr", "strong", "b", "em", "i", "u",
            "h1", "h2", "h3", "h4", "h5", "h6",
            "ul", "ol", "li", "blockquote", "code", "pre",
            "a", "img"
        })
            _sanitizer.AllowedTags.Add(tag);

        _sanitizer.AllowedAttributes.Clear();
        foreach (var attr in new[] { "href", "src", "alt", "title", "rel", "target" })
            _sanitizer.AllowedAttributes.Add(attr);

        // Only plain web links and images; blocks javascript: and data: URLs
        _sanitizer.AllowedSchemes.Clear();
        _sanitizer.AllowedSchemes.Add("http");
        _sanitizer.AllowedSchemes.Add("https");

        // Make every link open safely in a new tab
        _sanitizer.PostProcessNode += (_, e) =>
        {
            if (e.Node is AngleSharp.Html.Dom.IHtmlAnchorElement a)
            {
                a.SetAttribute("target", "_blank");
                a.SetAttribute("rel", "noopener noreferrer");
            }
        };
    }

    public string Normalize(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        // 1) Make it safe first
        html = _sanitizer.Sanitize(html);

        // 2) Then tidy the whitespace
        html = EmptyParagraph.Replace(html, "");
        html = MultipleBreaks.Replace(html, "<br/>");
        html = ParagraphGap.Replace(html, "</p><p>");
        html = TagGap.Replace(html, "><");

        return html.Trim();
    }
}