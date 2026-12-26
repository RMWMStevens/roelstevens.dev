namespace RoelStevens.Web.Content;

/// <summary>
/// The texts of the pages about how Roel works, in one language. The constructor takes them all,
/// so a text cannot be added in one language only.
/// </summary>
public sealed record HowIWorkTexts(
    StoryPage Ai,
    StoryPage Principles,
    string AiStepsHeading,
    string NeverHeading,
    string NeverNote,
    TitledText AiFact1,
    TitledText AiFact2,
    TitledText AiFact3,
    PipelineStep AiStep1,
    PipelineStep AiStep2,
    PipelineStep AiStep3,
    PipelineStep AiStep4,
    PipelineStep AiStep5,
    PipelineStep AiStep6,
    TitledText Never1,
    TitledText Never2,
    TitledText Never3,
    TitledText Never4)
{
    public IReadOnlyList<TitledText> AiFacts => [AiFact1, AiFact2, AiFact3];

    public IReadOnlyList<PipelineStep> AiSteps => [AiStep1, AiStep2, AiStep3, AiStep4, AiStep5, AiStep6];

    public IReadOnlyList<TitledText> Never => [Never1, Never2, Never3, Never4];

    /// <summary>The pages, in the order of their rows on the home page.</summary>
    public IReadOnlyList<StoryPage> All => [Ai, Principles];
}
