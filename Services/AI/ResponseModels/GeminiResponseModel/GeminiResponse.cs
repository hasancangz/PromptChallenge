using Mscc.GenerativeAI.Types;

internal sealed record GeminiResponse
{
    public Candidate[] Candidates { get; init; }
    public PromptFeedback PromptFeedback { get; init; }
}