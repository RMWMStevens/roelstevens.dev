using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using RoelStevens.Projects.Hello;
using RoelStevens.Web.Components;
using RoelStevens.Web.Hosting;
using RoelStevens.Web.Security;

const long MaxRequestBodyBytes = 1024 * 1024;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(kestrel =>
{
    kestrel.AddServerHeader = false;
    kestrel.Limits.MaxRequestBodySize = MaxRequestBodyBytes;
});

builder.Services.AddSystemd();
builder.Services.AddRazorComponents();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

// Apache calls the app through a socket file, so the connection has no address, and ASP.NET Core
// then takes the forwarded headers. Only Apache and the app's own user can use the socket.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);

// A fixed name keeps the keys valid across deploys; each release runs from its own folder.
var dataProtection = builder.Services.AddDataProtection().SetApplicationName("roelstevens.dev");
if (builder.Configuration["DataProtection:KeysPath"] is { Length: > 0 } keysPath)
{
    dataProtection.PersistKeysToFileSystem(new DirectoryInfo(keysPath));
}

builder.Services.AddApiKeyAuthentication();

builder.AddProjects(
    new HelloProject());

var app = builder.Build();

app.UseForwardedHeaders();
// ASP.NET Core's host filter runs before all middleware here. Its 400 for a Host that is not in
// AllowedHosts gets no security headers; that page is static.
app.UseSecurityHeaders();
app.UseSiteErrorHandling();
app.UseMiddleware<MovedPagesMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapHealthChecks("/health", new HealthCheckOptions { ResponseWriter = HealthResponse.WriteAsync });
app.MapProjects();
app.MapRazorComponents<App>().AllowOnlyGetAndHead();

app.Run();
