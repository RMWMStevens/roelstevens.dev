namespace RoelStevens.Web.Content;

/// <summary>
/// A picture of a page in a folder under wwwroot/pictures, with its size in pixels.
/// </summary>
/// <param name="Alt">What the picture shows.</param>
public sealed record AppPicture(string File, string Alt, int Width, int Height)
{
    /// <summary>The class that sizes the picture.</summary>
    public string Shape => Height > Width ? "tall" : "wide";
}
