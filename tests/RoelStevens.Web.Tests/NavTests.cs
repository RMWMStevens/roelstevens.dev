using System.Text.RegularExpressions;
using RoelStevens.Web.Content;
using RoelStevens.Web.Tests.Support;

namespace RoelStevens.Web.Tests;

// The bar of every page, and the header around it.
public sealed class NavTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public static TheoryData<string> OtherPaths => new(
        AppPages.All.Select(app => app.Path).Concat(HowIWork.All.Select(page => page.Path))
            .Concat(["/hardware/history", "/hardware/efficiency", "/hello", "/not-found", "/a/b/c", "/Error"]));

    public static TheoryData<string> Paths => new(new[] { "/" }.Concat(OtherPaths.Select(path => path.Data)));

    // The list of apps, in the order of the home page.
    private static List<(string Name, string Line, string Url)> Listed =>
    [
        .. Profile.Apps.Select(app => (app.Name, app.Line, app.Url)),
        .. Profile.SelectedWork.Select(work => (work.Name, work.Line, work.Url)),
    ];

    [Theory]
    [MemberData(nameof(Paths))]
    public async Task Page_HasOneBarWithTheListsAiAndPrinciples(string path)
    {
        var header = await GetHeaderAsync(path);

        var bar = Assert.Single(Regex.Matches(header, "<nav class=\"nav\" aria-label=\"Main\">.*?</nav>", RegexOptions.Singleline)).Value;
        Assert.Equal([("apps-menu", "Apps"), ("hardware-menu", "Hardware")], Openers(bar));
        Assert.Matches("<div class=\"menu\" id=\"apps-menu\" popover(=\"\")?>", bar);
        Assert.Matches("<div class=\"menu\" id=\"hardware-menu\" popover(=\"\")?>", bar);
        Assert.Matches("<a href=\"/ai\"[^>]*>AI</a>", bar);
        Assert.Matches("<a href=\"/principles\"[^>]*>Principles</a>", bar);
        Assert.DoesNotContain(">Home<", header, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(OtherPaths))]
    public async Task Page_OtherThanHome_LinksItsLogoAndNameHome(string path)
    {
        var header = await GetHeaderAsync(path);

        Assert.Matches("<a class=\"own\" href=\"/\">\\s*<img class=\"brand\"[^>]*>\\s*<span class=\"name\">", header);
    }

    [Fact]
    public async Task List_HoldsEveryAppWithItsLogoNameAndLine()
    {
        var items = await GetListAsync();

        foreach (var (item, (name, line, url)) in items.Zip(Listed))
        {
            Assert.Contains($"href=\"{url}\"", item, StringComparison.Ordinal);
            Assert.Contains($"<strong>{name}</strong><span class=\"what\">{line}</span>", item, StringComparison.Ordinal);
            Assert.Matches("class=\"(logo|glyph)\"", item);
        }
    }

    // Only an app with a site of its own leaves this one, and its item says so.
    [Fact]
    public async Task List_OpensOnlyAnotherSiteInANewTab()
    {
        var items = await GetListAsync();

        Assert.All(items.Zip(Listed), pair =>
        {
            var (item, app) = pair;
            var away = app.Url.StartsWith("https://", StringComparison.Ordinal);
            Assert.Equal(away, item.Contains("target=\"_blank\" rel=\"noopener noreferrer\" aria-describedby=\"new-tab\"", StringComparison.Ordinal));
            Assert.Equal(away, item.Contains("class=\"icon out\"", StringComparison.Ordinal));
        });
    }

    [Theory]
    [InlineData("/ai", "/ai")]
    [InlineData("/AI/", "/ai")]
    [InlineData("/principles", "/principles")]
    public async Task Bar_OnAStoryPage_MarksItsLink(string path, string marked)
    {
        var header = await GetHeaderAsync(path);

        var current = Assert.Single(Regex.Matches(header, "<[^>]*aria-current=[^>]*>")).Value;
        Assert.Contains($"href=\"{marked}\" aria-current=\"page\"", current, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/screendimmer", "/screendimmer")]
    [InlineData("/musikeys", "/musikeys")]
    [InlineData("/undimoled", "/undimoled")]
    [InlineData("/RSVP", "/rsvp")]
    [InlineData("/rsvp/", "/rsvp")]
    public async Task Bar_OnAnAppPage_MarksTheListAndTheApp(string path, string marked)
    {
        var header = await GetHeaderAsync(path);

        var current = Regex.Matches(header, "<[^>]*aria-current=[^>]*>").Select(match => match.Value).ToList();
        Assert.Equal(2, current.Count);
        Assert.Contains("popovertarget=\"apps-menu\" aria-current=\"true\"", current[0], StringComparison.Ordinal);
        Assert.Contains($"href=\"{marked}\"", current[1], StringComparison.Ordinal);
        Assert.Contains("aria-current=\"page\"", current[1], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/", "History", "/hardware/history", "Efficiency", "/hardware/efficiency", "Coming later")]
    [InlineData("/nl", "Geschiedenis", "/nl/hardware/geschiedenis", "Efficiëntie", "/nl/hardware/efficientie", "Komt later")]
    public async Task HardwareList_HoldsBothPagesWithAnIconNameAndLine(
        string path, string history, string historyPath, string efficiency, string efficiencyPath, string line)
    {
        var header = await GetHeaderAsync(path);

        var list = Regex.Match(header, "<div class=\"menu\" id=\"hardware-menu\"[^>]*>(?<list>.*?)</div>", RegexOptions.Singleline).Groups["list"].Value;
        var items = Regex.Matches(list, "<a [^>]*>.*?</a>", RegexOptions.Singleline).Select(match => WebUtility.HtmlDecode(match.Value)).ToList();
        Assert.Equal(2, items.Count);
        foreach (var (item, (name, href, drawing)) in items.Zip(new[]
        {
            (history, historyPath, "M12 7v5l3.5 2"),
            (efficiency, efficiencyPath, "M13 3 5 13.5h6L10 21l8-10.5h-6z"),
        }))
        {
            Assert.Contains($"href=\"{href}\"", item, StringComparison.Ordinal);
            Assert.Contains($"<strong>{name}</strong><span class=\"what\">{line}</span>", item, StringComparison.Ordinal);
            Assert.Contains("class=\"glyph\"", item, StringComparison.Ordinal);
            Assert.Contains(drawing, item, StringComparison.Ordinal);
            Assert.DoesNotContain("target=", item, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("/hardware/history", "/hardware/history")]
    [InlineData("/Hardware/Efficiency/", "/hardware/efficiency")]
    [InlineData("/nl/hardware/geschiedenis", "/nl/hardware/geschiedenis")]
    [InlineData("/nl/hardware/efficientie", "/nl/hardware/efficientie")]
    public async Task Bar_OnAHardwarePage_MarksTheHardwareListAndThePage(string path, string marked)
    {
        var header = await GetHeaderAsync(path);

        var current = Regex.Matches(header, "<[^>]*aria-current=[^>]*>").Select(match => match.Value).ToList();
        Assert.Equal(2, current.Count);
        Assert.Contains("popovertarget=\"hardware-menu\" aria-current=\"true\"", current[0], StringComparison.Ordinal);
        Assert.Contains($"href=\"{marked}\" aria-current=\"page\"", current[1], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/hello")]
    [InlineData("/a/b/c")]
    public async Task Bar_OnAPageThatIsNotInIt_MarksNothing(string path)
    {
        var header = await GetHeaderAsync(path);

        Assert.DoesNotContain("aria-current", header, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(Paths))]
    public async Task Header_HasNoContactButton(string path)
    {
        var header = await GetHeaderAsync(path);

        Assert.DoesNotContain("Contact", header, StringComparison.OrdinalIgnoreCase);
    }

    // An old link to /#contact still ends at the section.
    [Fact]
    public async Task Home_KeepsItsContactSection()
    {
        var html = await GetHtmlAsync("/");

        Assert.Matches("<section id=\"contact\">\\s*<h2>Contact</h2>", html);
    }

    // The language button comes after the bar, so it stands at the right of it.
    [Theory]
    [InlineData("/ai")]
    [InlineData("/principles")]
    [InlineData("/rsvp")]
    [InlineData("/nl/ai")]
    [InlineData("/nl/gone")]
    public async Task Header_OtherThanHome_HasTheLanguageButtonAfterTheBar(string path)
    {
        var header = await GetHeaderAsync(path);

        Assert.Matches(new Regex("</nav>.*?<ul class=\"links\">\\s*<li>\\s*<a class=\"language\"", RegexOptions.Singleline), header);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/nl")]
    public async Task Header_OfTheHomePage_HasTheLanguageButtonAfterLinkedIn(string path)
    {
        var header = await GetHeaderAsync(path);

        Assert.Matches(new Regex("linkedin\\.com(?:(?!</li>).)*</li>\\s*<li>\\s*<a class=\"language\"", RegexOptions.Singleline), header);
    }

    // The header, the Contact section and the footer.
    [Fact]
    public async Task Home_ShowsLinkedInsOwnLogoOnEveryLinkedInLink()
    {
        var html = await GetHtmlAsync("/");

        var links = Regex.Matches(html, "<a [^>]*href=\"https://www\\.linkedin\\.com/[^\"]*\"[^>]*>.*?</a>", RegexOptions.Singleline);
        Assert.Equal(3, links.Count);
        Assert.All(links, link => Assert.Contains("M0 1.146C0", link.Value, StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(OtherPaths))]
    public async Task Page_OtherThanHome_HasItsTitleBelowTheHeader(string path)
    {
        var html = await GetHtmlAsync(path);

        Assert.DoesNotContain("<h1", await GetHeaderAsync(path), StringComparison.Ordinal);
        Assert.Matches("<main id=\"content\" class=\"inner\">\\s*<div class=\"title\">(?:(?!</div>).)*?<h1>", Regex.Replace(html, "\\s+", " "));
    }

    // The items of the home page's list of the apps: one for every app, so a check on each of them checks all.
    private async Task<List<string>> GetListAsync(string path = "/")
    {
        var header = await GetHeaderAsync(path);
        var list = Regex.Match(header, "<div class=\"menu\" id=\"apps-menu\"[^>]*>(?<list>.*?)</div>", RegexOptions.Singleline).Groups["list"].Value;
        var items = Regex.Matches(list, "<a [^>]*>.*?</a>", RegexOptions.Singleline).Select(match => match.Value).ToList();
        Assert.Equal(Listed.Count, items.Count);
        return items;
    }

    // The same bar in Dutch: its own words, and every address under /nl.
    [Theory]
    [InlineData("/nl")]
    [InlineData("/nl/ai")]
    [InlineData("/nl/principes")]
    [InlineData("/nl/rsvp")]
    [InlineData("/nl/gone")]
    public async Task DutchPage_HasOneBarWithTheDutchListsAiAndPrincipes(string path)
    {
        var header = await GetHeaderAsync(path);

        var bar = Assert.Single(Regex.Matches(header, "<nav class=\"nav\" aria-label=\"Hoofdmenu\">.*?</nav>", RegexOptions.Singleline)).Value;
        Assert.Equal([("apps-menu", "Apps"), ("hardware-menu", "Hardware")], Openers(bar));
        Assert.Matches("<a href=\"/nl/ai\"[^>]*>AI</a>", bar);
        Assert.Matches("<a href=\"/nl/principes\"[^>]*>Principes</a>", bar);
    }

    [Theory]
    [InlineData("/nl/ai")]
    [InlineData("/nl/principes")]
    [InlineData("/nl/rsvp")]
    [InlineData("/nl/gone")]
    public async Task DutchPage_OtherThanHome_LinksItsLogoAndNameHome(string path)
    {
        var header = await GetHeaderAsync(path);

        Assert.Matches("<a class=\"own\" href=\"/nl\">\\s*<img class=\"brand\"[^>]*>\\s*<span class=\"name\">", header);
    }

    [Fact]
    public async Task DutchList_HoldsEveryAppWithItsDutchLineAndAddress()
    {
        var items = await GetListAsync("/nl");
        var listed = Profile.For(Language.Dutch).Apps.Select(app => (app.Name, app.Line, app.Url))
            .Concat(Profile.For(Language.Dutch).SelectedWork.Select(work => (work.Name, work.Line, work.Url)))
            .ToList();

        foreach (var (item, (name, line, url)) in items.Zip(listed))
        {
            var href = url.StartsWith("https://", StringComparison.Ordinal) ? url : Languages.PathIn(Language.Dutch, url);
            Assert.Contains($"href=\"{href}\"", item, StringComparison.Ordinal);
            Assert.Contains($"<strong>{name}</strong><span class=\"what\">{line}</span>", WebUtility.HtmlDecode(item), StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("/nl/ai", "/nl/ai")]
    [InlineData("/nl/principes", "/nl/principes")]
    public async Task Bar_OnADutchStoryPage_MarksItsLink(string path, string marked)
    {
        var header = await GetHeaderAsync(path);

        var current = Assert.Single(Regex.Matches(header, "<[^>]*aria-current=[^>]*>")).Value;
        Assert.Contains($"href=\"{marked}\" aria-current=\"page\"", current, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/nl/rsvp", "/nl/rsvp")]
    [InlineData("/nl/musikeys", "/nl/musikeys")]
    [InlineData("/nl/undimoled", "/nl/undimoled")]
    [InlineData("/NL/RSVP", "/nl/rsvp")]
    public async Task Bar_OnADutchAppPage_MarksTheListAndTheApp(string path, string marked)
    {
        var header = await GetHeaderAsync(path);

        var current = Regex.Matches(header, "<[^>]*aria-current=[^>]*>").Select(match => match.Value).ToList();
        Assert.Equal(2, current.Count);
        Assert.Contains("popovertarget=\"apps-menu\" aria-current=\"true\"", current[0], StringComparison.Ordinal);
        Assert.Contains($"href=\"{marked}\"", current[1], StringComparison.Ordinal);
        Assert.Contains("aria-current=\"page\"", current[1], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/nl")]
    [InlineData("/nl/gone")]
    public async Task Bar_OnADutchPageThatIsNotInIt_MarksNothing(string path)
    {
        var header = await GetHeaderAsync(path);

        Assert.DoesNotContain("aria-current", header, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/nl")]
    [InlineData("/nl/ai")]
    [InlineData("/nl/rsvp")]
    public async Task DutchHeader_HasNoContactButton(string path)
    {
        var header = await GetHeaderAsync(path);

        Assert.DoesNotContain("Contact", header, StringComparison.OrdinalIgnoreCase);
    }

    // The buttons that open a list, in their order: the list's id and the button's words.
    private static List<(string, string)> Openers(string bar) =>
        [.. Regex.Matches(bar, "<button [^>]*popovertarget=\"([^\"]+)\"[^>]*>([^<]*)<").Select(match => (match.Groups[1].Value, match.Groups[2].Value))];

    private async Task<string> GetHeaderAsync(string path) =>
        Regex.Match(await GetHtmlAsync(path), "<header.*?</header>", RegexOptions.Singleline).Value;

    // The unknown pages answer 404 with a page of their own, which has the same header.
    private async Task<string> GetHtmlAsync(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        return await response.Content.ReadAsStringAsync(Token);
    }
}
