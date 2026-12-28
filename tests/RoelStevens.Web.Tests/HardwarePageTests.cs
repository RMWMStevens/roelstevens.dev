using System.Globalization;
using System.Text.RegularExpressions;
using RoelStevens.Web.Content;
using RoelStevens.Web.Tests.Support;

namespace RoelStevens.Web.Tests;

public sealed class HardwarePageTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/hardware", Language.English)]
    [InlineData("/nl/hardware", Language.Dutch)]
    public async Task Page_ShowsEveryTextInOrder(string path, Language language)
    {
        var story = HardwareStory.For(language);
        var html = PageText.Unmarked(WebUtility.HtmlDecode(await GetHtmlAsync(path)));

        var texts = new[] { story.Title }
            .Concat(story.About.SelectMany(block => new[] { block.Title, block.Text }))
            .Append(story.NowHeading)
            .Concat(story.Now.SelectMany(fact => new[] { fact.Title, fact.Text }))
            .Concat(story.Timelines.SelectMany(timeline => new[] { timeline.Heading }.Concat(timeline.Entries.SelectMany(entry =>
                new[] { entry.Period, entry.Title, entry.At, entry.Text, story.PartsHeading }
                    .Concat(entry.Parts.SelectMany(part => new[] { part.Title, part.Text }))))))
            .Append(story.EfficiencyHeading)
            .Concat(story.Efficiency.SelectMany(item => new[] { item.Title, item.Text }));

        var from = html.IndexOf("<h1>", StringComparison.Ordinal);
        Assert.True(from >= 0, "The page has no title.");
        foreach (var text in texts.Select(TextMarkup.Plain))
        {
            // Each text is the whole content of its element; the title stands on lines of its own.
            var found = Regex.Match(html[from..], $">\\s*{Regex.Escape(text)}\\s*<");
            Assert.True(found.Success, $"The page does not show, in this place: {text}");
            from += found.Index + found.Length - 1;
        }

        Assert.Contains($"<title>{story.Title} · {Profile.Name}</title>", html, StringComparison.Ordinal);
        Assert.Contains($"<meta name=\"description\" content=\"{story.Description}\"", html, StringComparison.Ordinal);
    }

    // All photos of the page are one row, so the arrow keys go through them in page order. Each one
    // is a button with a popup of its own.
    [Theory]
    [InlineData("/hardware", Language.English)]
    [InlineData("/nl/hardware", Language.Dutch)]
    public async Task Page_EveryPhotoOpensAPopupInOneRow(string path, Language language)
    {
        var photos = Photos(language);
        var texts = Texts.For(language);
        var html = WebUtility.HtmlDecode(await GetHtmlAsync(path));

        var ids = Regex.Matches(html, "<button type=\"button\" class=\"picture\" popovertarget=\"(?<id>[a-z0-9-]+)\"")
            .Select(match => match.Groups["id"].Value).ToList();
        Assert.Equal(photos.Count, ids.Distinct().Count());
        var popups = Regex.Matches(html, "<div id=\"(?<id>[a-z0-9-]+)\" class=\"whole\"").Select(match => match.Groups["id"].Value).ToList();
        Assert.Equal(ids, popups);
        Assert.Equal(photos.Count, Regex.Count(html, "data-row=\"hardware\""));
        foreach (var (at, photo) in photos.Index())
        {
            Assert.Contains($"aria-label=\"{string.Format(CultureInfo.InvariantCulture, texts.ShowLarger, photo.Alt)}\"", html, StringComparison.Ordinal);
            Assert.Contains($"alt=\"{photo.Alt}\"", html, StringComparison.Ordinal);
            Assert.Contains($"<span class=\"count\">{string.Format(CultureInfo.InvariantCulture, texts.OfTotal, at + 1, photos.Count)}</span>", html, StringComparison.Ordinal);
        }
    }

    // How much the home servers can hold is nobody's business: it would make them a target.
    [Theory]
    [InlineData(Language.English)]
    [InlineData(Language.Dutch)]
    public void Page_SaysNothingAboutHowMuchTheHomeServersHold(Language language)
    {
        var story = HardwareStory.For(language);
        var servers = story.Timelines.SelectMany(timeline => timeline.Entries)
            .Where(entry => (entry.Title + entry.At + entry.Text).Contains("server", StringComparison.OrdinalIgnoreCase)
                || (entry.Title + string.Concat(entry.Parts.Select(part => part.Text))).Contains("NAS", StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(servers);
        var said = servers.SelectMany(entry => new[] { entry.Title, entry.At, entry.Text }
                .Concat(entry.Parts.SelectMany(part => new[] { part.Title, part.Text }))
                .Concat(entry.Photos.Select(photo => photo.Alt)))
            .Concat(story.Now.Select(fact => fact.Text));

        // "4 TB", "4TB" and "four drives"; the memory of a computer is in GB.
        Assert.All(said, text => Assert.DoesNotMatch("\\d\\s?TB\\b|terabyte|\\b(\\d+|two|three|four|five|six|twee|drie|vier|vijf|zes) (drives|disks|bays|schijven)\\b", text));
    }

    private static List<AppPicture> Photos(Language language) =>
        [.. HardwareStory.For(language).Timelines.SelectMany(timeline => timeline.Entries).SelectMany(entry => entry.Photos)];

    private async Task<string> GetHtmlAsync(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsStringAsync(Token);
    }
}
