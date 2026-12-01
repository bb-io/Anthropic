using Blackbird.Applications.SDK.Blueprints.Interfaces.Translate;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Anthropic.Models.Response;

public class TranslateContentResponse : ITranslateFileOutput
{
    public FileReference File { get; set; } = new();

    public UsageResponse Usage { get; set; } = new();

    [Display("Prompts", Description = "User prompts sent to Anthropic, one per request.")]
    public List<string> Prompts { get; set; } = [];

    [Display("System prompt", Description = "System prompt sent to Anthropic, including the glossary terms selected for this request.")]
    public string SystemPrompt { get; set; } = string.Empty;
    
    [Display("Total segments count")]
    public double TotalSegmentsCount { get; set; }

    [Display("Total words count")]
    public int TotalWordsCount { get; set; }
    
    [Display("Updated segments count")]
    public double UpdatedSegmentsCount { get; set; } 
    
    [Display("Updated words count")]
    public int UpdatedWordsCount { get; set; }
}