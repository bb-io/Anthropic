using Blackbird.Applications.SDK.Blueprints.Interfaces.Review;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.Anthropic.Models.Response;

public class ReviewContentResponse : IReviewFileOutput
{
    public FileReference File { get; set; } = new();

    public UsageResponse Usage { get; set; } = new();

    [Display("Prompts", Description = "User prompts sent to Anthropic, one per request.")]
    public List<string> Prompts { get; set; } = [];

    [Display("System prompt", Description = "System prompt sent to Anthropic, including the glossary terms selected for this request.")]
    public string SystemPrompt { get; set; } = string.Empty;
    
    public int TotalSegmentsProcessed { get; set; }
    
    public int TotalSegmentsFinalized { get; set; }
    
    public int TotalSegmentsUnderThreshhold { get; set; }
    
    public float AverageMetric { get; set; }
    
    public float PercentageSegmentsUnderThreshhold { get; set; }
}