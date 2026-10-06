using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace RoelStevens.Web.Security;

/// <summary>
/// Authenticates a request by the key in the <c>X-Api-Key</c> header. A valid key gets a
/// <c>project</c> claim, which the project's authorization policy checks.
/// </summary>
internal sealed partial class ApiKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory loggerFactory,
    UrlEncoder encoder,
    ApiKeyStore keys)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, loggerFactory, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(ApiKeyDefaults.HeaderName, out var values))
            return Task.FromResult(AuthenticateResult.NoResult());

        var presentedKey = values.Count == 1 ? values[0] : null;
        if (string.IsNullOrEmpty(presentedKey) || presentedKey.Length > ApiKeyDefaults.MaxKeyLength)
            return Task.FromResult(Reject());

        var entry = keys.Find(presentedKey);
        if (entry is null)
            return Task.FromResult(Reject());

        Claim[] claims =
        [
            new(ClaimTypes.Name, entry.Name),
            new(ApiKeyDefaults.ProjectClaimType, entry.Project),
        ];
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, ApiKeyDefaults.Scheme));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, ApiKeyDefaults.Scheme)));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.Headers.WWWAuthenticate = $"{ApiKeyDefaults.Scheme} header=\"{ApiKeyDefaults.HeaderName}\"";
        return Task.CompletedTask;
    }

    private AuthenticateResult Reject()
    {
        LogRejectedKey(Logger, Request.Path);
        return AuthenticateResult.Fail("The API key is not valid.");
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Rejected an API key on {RequestPath}.")]
    private static partial void LogRejectedKey(ILogger logger, PathString requestPath);
}
