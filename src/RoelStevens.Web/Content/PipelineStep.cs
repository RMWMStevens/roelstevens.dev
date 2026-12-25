namespace RoelStevens.Web.Content;

/// <summary>
/// A step of the pipeline: who does it and what happens.
/// </summary>
public sealed record PipelineStep(string Who, string Title, string Text);
