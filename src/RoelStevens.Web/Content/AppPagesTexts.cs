using System.Diagnostics.CodeAnalysis;

namespace RoelStevens.Web.Content;

/// <summary>
/// The pages of the seven apps, in one language. The constructor takes them all, so an app cannot
/// be added in one language only.
/// </summary>
public sealed record AppPagesTexts(
    AppPage Rsvp,
    AppPage NetWorth,
    AppPage WindowsInstallAutomation,
    AppPage HealthPortal,
    AppPage ScreenDimmer,
    AppPage MusiKeys,
    AppPage UndimOled)
{
    public IReadOnlyList<AppPage> All => [Rsvp, NetWorth, WindowsInstallAutomation, HealthPortal, ScreenDimmer, MusiKeys, UndimOled];

    /// <summary>
    /// Returns whether an app has a page at this slug. The case does not matter, as in the routes.
    /// </summary>
    public bool TryGet(string slug, [NotNullWhen(true)] out AppPage? page)
    {
        page = All.FirstOrDefault(app => string.Equals(app.Slug, slug, StringComparison.OrdinalIgnoreCase));
        return page is not null;
    }
}
