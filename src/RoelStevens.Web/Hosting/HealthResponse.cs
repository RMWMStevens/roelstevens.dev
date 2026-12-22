using System.Reflection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace RoelStevens.Web.Hosting;

/// <summary>
/// The body of <c>/health</c>: the status and the running version, such as
/// <c>Healthy 0.1.0+1a2b3c4</c>. The deploy job compares the commit with its own.
/// </summary>
public static class HealthResponse
{
    private const int ShortCommitLength = 7;

    private static readonly string Version = ShortVersion(
        typeof(HealthResponse).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);

    public static Task WriteAsync(HttpContext context, HealthReport report)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(report);

        context.Response.ContentType = "text/plain";
        return context.Response.WriteAsync($"{report.Status} {Version}", context.RequestAborted);
    }

    /// <summary>
    /// Returns the version with the commit cut to 7 characters.
    /// </summary>
    public static string ShortVersion(string? informationalVersion)
    {
        if (string.IsNullOrEmpty(informationalVersion))
            return "unknown";

        var commitStart = informationalVersion.IndexOf('+', StringComparison.Ordinal) + 1;
        if (commitStart == 0 || informationalVersion.Length - commitStart <= ShortCommitLength)
            return informationalVersion;

        return informationalVersion[..(commitStart + ShortCommitLength)];
    }
}
