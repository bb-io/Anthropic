using Blackbird.Applications.Sdk.Common;

namespace Apps.Anthropic.Models.Response;

public class ResponseMessage
{
    [Display("System prompt")]
    public string SystemPrompt { get; set; } = string.Empty;

    [Display("User prompt", Description = "User messages sent to Anthropic, including glossary terms and extracted file text when applicable.")]
    public string UserPrompt { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public UsageResponse Usage { get; set; } = new();

    public string? StopReason { get; set; }

    public List<CitationResponse> Citations { get; set; } = [];

    public List<string> Sources { get; set; } = [];
}
