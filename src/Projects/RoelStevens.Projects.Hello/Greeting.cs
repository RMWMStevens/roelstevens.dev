namespace RoelStevens.Projects.Hello;

/// <param name="Language">Two-letter language code, for example <c>nl</c>.</param>
/// <param name="Message">The greeting.</param>
public sealed record Greeting(string Language, string Message);
