using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Anthropic.Models.Response;

public class ExtractLocalizableContentFromImageResponse
{
    [Display("System prompt")]
    public string SystemPrompt { get; set; } = string.Empty;

    [Display("User prompt")]
    public string UserPrompt { get; set; } = string.Empty;

    [Display("File")]
    public FileReference File { get; set; } = new();

    [Display("Source language")]
    public string? SourceLanguage { get; set; }

    [Display("Extracted segments count")]
    public int SegmentsCount { get; set; }

    [Display("Usage")]
    public UsageResponse Usage { get; set; } = new();
}
