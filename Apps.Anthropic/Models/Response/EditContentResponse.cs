using Blackbird.Applications.SDK.Blueprints.Interfaces.Edit;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Anthropic.Models.Response;

public class EditContentResponse : IEditFileOutput
{
    public FileReference File { get; set; } = new();
    
    public UsageResponse Usage { get; set; } = new();

    [Display("Prompts", Description = "User prompts sent to Anthropic, one per request.")]
    public List<string> Prompts { get; set; } = [];

    [Display("System prompt", Description = "System prompt sent to Anthropic, including the glossary terms selected for this request.")]
    public string SystemPrompt { get; set; } = string.Empty;
    
    [Display("Total segments reviewed")]
    public int TotalSegmentsReviewed { get; set; }
    
    [Display("Total words reviewed")]
    public int TotalWordsReviewed { get; set; }
    
    [Display("Total segments updated")]
    public int TotalSegmentsUpdated { get; set; }
    
    [Display("Total words updated")]
    public int TotalWordsUpdated { get; set; }
}