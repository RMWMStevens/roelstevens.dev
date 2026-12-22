namespace RoelStevens.Projects.Hello;

/// <param name="ClientIp">Client IP after the reverse proxy headers are applied.</param>
/// <param name="Scheme"><c>https</c> in production when the proxy headers work.</param>
/// <param name="Host">Host name the request was sent to.</param>
/// <param name="KeyName">Name of the API key that was used.</param>
public sealed record RequestInfo(string? ClientIp, string Scheme, string? Host, string? KeyName);
