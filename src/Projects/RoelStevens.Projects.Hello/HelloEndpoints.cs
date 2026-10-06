using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace RoelStevens.Projects.Hello;

internal static class HelloEndpoints
{
    public const int MaxNameLength = 50;

    private const string DefaultName = "world";

    private static readonly Dictionary<string, (string Code, string Word)> GreetingWords =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["en"] = ("en", "Hello"),
            ["nl"] = ("nl", "Hallo"),
        };

    public static Results<Ok<Greeting>, NotFound, ValidationProblem> GetGreeting(string language, string? name)
    {
        if (name is not null && (name.Length > MaxNameLength || name.Any(char.IsControl)))
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["name"] = [$"Use at most {MaxNameLength} characters and no control characters."],
            });
        }

        if (!GreetingWords.TryGetValue(language, out var greeting))
            return TypedResults.NotFound();

        var who = string.IsNullOrWhiteSpace(name) ? DefaultName : name.Trim();
        return TypedResults.Ok(new Greeting(greeting.Code, $"{greeting.Word}, {who}!"));
    }

    public static Ok<RequestInfo> GetWhoAmI(HttpContext context) =>
        TypedResults.Ok(new RequestInfo(
            ClientIp: context.Connection.RemoteIpAddress?.ToString(),
            Scheme: context.Request.Scheme,
            Host: context.Request.Host.Value,
            KeyName: context.User.Identity?.Name));
}
