using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Anthropic.Models.Response;

public class ShortenContentResponse
{
    public FileReference File { get; set; } = new();

    [Display("System prompt", Description = "System prompt sent to Anthropic, including the glossary terms selected for this request.")]
    public string SystemPrompt { get; set; } = string.Empty;

    [Display("Prompts", Description = "User prompts sent to Anthropic, one per request or shortening attempt.")]
    public List<string> Prompts { get; set; } = [];

    [Display("Units with length limit")]
    public int UnitsWithLimit { get; set; }

    [Display("Units over length limit")]
    public int UnitsOverLimit { get; set; }

    [Display("Units shortened")]
    public int UnitsShortened { get; set; }

    [Display("Units still over length limit")]
    public int UnitsStillOverLimit { get; set; }

    [Display("Usage")]
    public UsageResponse Usage { get; set; } = new();
}
