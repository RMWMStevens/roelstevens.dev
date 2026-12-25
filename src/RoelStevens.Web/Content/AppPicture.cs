namespace RoelStevens.Web.Content;

/// <summary>
/// A picture in wwwroot/pictures/{slug}, with its size in pixels.
/// </summary>
/// <param name="Alt">What the picture shows.</param>
public sealed record AppPicture(string File, string Alt, int Width, int Height);
