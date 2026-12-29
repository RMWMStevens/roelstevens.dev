using System.Buffers.Binary;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.TestHost;
using RoelStevens.Web.Content;
using RoelStevens.Web.Hosting;
using RoelStevens.Web.Tests.Support;
using HelloProject = RoelStevens.Projects.Hello.HelloProject;

namespace RoelStevens.Web.Tests;

public sealed class AppPageTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private const int MaxPictureBytes = 350 * 1024;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public static TheoryData<string> Slugs => new(AppPages.All.Select(app => app.Slug));

    // Every app page in both languages.
    public static TheoryData<string, Language> SlugsAndLanguages => new(
        AppPages.All.SelectMany(app => new[] { (app.Slug, Language.English), (app.Slug, Language.Dutch) }));

    [Fact]
    public void Pages_AreTheSevenApps_WithAddressesWithoutHyphens()
    {
        Assert.Equal(
            ["rsvp", "networth", "windowsinstallautomation", "tnhealthportal", "screendimmer", "musikeys", "undimoled"],
            AppPages.All.Select(app => app.Slug));
        Assert.All(AppPages.All, app => Assert.Matches("^[a-z]+$", app.Slug));
    }

    [Theory]
    [MemberData(nameof(Slugs))]
    public async Task Page_HasItsPartsInOrder(string slug)
    {
        var app = App(slug);
        var html = await GetHtmlAsync(app.Path);

        // The logo, or the icon of an app without one, comes before the name.
        var mark = app.Logo is null ? "<span class=\"glyph\">" : "<img class=\"logo\"";
        List<string> parts = [mark, "<h1>", ">GitHub</span></a>", "<h2>What it is</h2>", $"<h2>{app.WhyHeading}</h2>", "<dl class=\"panel facts three\">", "<h2>What it does</h2>"];
        if (app.Example is not null)
        {
            parts.Add("<h2>Try it</h2>");
        }

        parts.Add("<h2>How it works</h2>");

        var positions = parts.Select(part => html.IndexOf(part, StringComparison.Ordinal)).ToList();
        Assert.All(parts.Zip(positions), part => Assert.True(part.Second >= 0, $"The page has no {part.First}."));
        Assert.Equal(positions.Order(), positions);
        Assert.Equal(app.Example is not null, html.Contains("<h2>Try it</h2>", StringComparison.Ordinal));
        Assert.Equal(app.WhyHeading, app.Name == "TN.HealthPortal" ? "Why we made it" : "Why I made it");
    }

    [Theory]
    [MemberData(nameof(Slugs))]
    public async Task Page_ShowsEveryText(string slug)
    {
        var app = App(slug);

        var html = PageText.Unmarked(WebUtility.HtmlDecode(await GetHtmlAsync(app.Path)));

        var texts = new[] { app.What, app.Why, app.PictureNote, app.Example?.Caption, app.Example?.Command }
            .Concat(app.Facts.Concat(app.How).SelectMany(item => new[] { item.Title, item.Text }))
            .Concat(app.Features.SelectMany(feature => new[] { feature.Title, feature.Text }))
            .OfType<string>();
        Assert.All(texts, text => Assert.Contains(TextMarkup.Plain(text), html, StringComparison.Ordinal));
        Assert.Contains($"href=\"{app.GitHub}\" target=\"_blank\"", html, StringComparison.Ordinal);
        if (app.Release is not null)
        {
            Assert.Contains($"href=\"{app.Release}\" target=\"_blank\"", html, StringComparison.Ordinal);
            // Its words have no "label" class, which hides them on a narrow screen: two GitHub marks alone look the same.
            Assert.Matches("<a class=\"release\"(?:(?!</a>).)*<span>[^<]+</span></a>", html);
        }
        // A long name can break between its words, with a <wbr> and no spaces (BrokenName). Only
        // the tags are stripped here, never whitespace: a name rendered with spaces must not match.
        Assert.Contains(app.Name, Regex.Replace(Regex.Match(html, "<h1>(.*?)</h1>", RegexOptions.Singleline).Groups[1].Value, "<wbr ?/?>", string.Empty), StringComparison.Ordinal);
    }

    [Fact]
    public async Task WindowsInstallAutomation_ShowsTheShortLinkToTheScript()
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync("/windowsinstallautomation"));

        Assert.Contains("<b>& ([scriptblock]::Create((irm https://rapps.dev/run-wia))) -WhatIf</b>", html, StringComparison.Ordinal);
    }

    // What the command does stands below it, outside the code, in the normal font.
    [Fact]
    public async Task WindowsInstallAutomation_CaptionStandsOutsideTheCode()
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync("/windowsinstallautomation"));
        var example = App("windowsinstallautomation").Example!;

        Assert.Matches($"<code><b>{Regex.Escape(example.Command)}</b></code><span class=\"caption\">{Regex.Escape(example.Caption)}</span>", html);
    }

    [Theory]
    [MemberData(nameof(Slugs))]
    public async Task Page_HasItsOwnTitleAndDescription(string slug)
    {
        var app = App(slug);

        var html = WebUtility.HtmlDecode(await GetHtmlAsync(app.Path));

        Assert.Contains($"<title>{app.Name} · {Profile.Name}</title>", html, StringComparison.Ordinal);
        var description = Assert.Single(Regex.Matches(html, "<meta name=\"description\" content=\"(?<text>[^\"]*)\"")).Groups["text"].Value;
        Assert.Equal(app.Summary, description);
        Assert.StartsWith(description, TextMarkup.Plain(app.What), StringComparison.Ordinal);
        Assert.EndsWith(".", description, StringComparison.Ordinal);
        Assert.DoesNotContain(". ", description, StringComparison.Ordinal);
    }

    // The popup opens and closes through the popover attributes alone; the script only adds the
    // way through the pictures of a row.
    [Theory]
    [MemberData(nameof(Slugs))]
    public async Task Page_EveryPictureOpensAPopup(string slug)
    {
        var app = App(slug);
        var html = await GetHtmlAsync(app.Path);

        var pictures = app.Features.Sum(feature => feature.Pictures.Count);
        var buttons = Regex.Matches(html, "<button type=\"button\" class=\"picture (?:wide|tall)\" popovertarget=\"(?<id>[a-z0-9-]+)\"");
        Assert.Equal(pictures, buttons.Count);
        Assert.Equal(pictures, buttons.Select(button => button.Groups["id"].Value).Distinct().Count());
        Assert.All(buttons, button =>
        {
            var id = button.Groups["id"].Value;
            var popup = Regex.Match(html, $"<div id=\"{id}\" class=\"whole\" popover[^>]*>\\s*<div class=\"frame\">\\s*<div class=\"whole-bar\">.*?</div>\\s*<img[^>]*>\\s*</div>", RegexOptions.Singleline);
            Assert.True(popup.Success, $"The picture {id} has no popup.");
            Assert.Matches($"<button type=\"button\" popovertarget=\"{id}\" popovertargetaction=\"hide\" aria-label=\"Close\" autofocus", popup.Value);
        });
    }

    // A block with more than one picture is a row of its own; the blocks with one picture form one
    // row together, in page order. The bar shows the title, the count in the row and the close
    // button, and a row of more than one picture has two arrow buttons, hidden until the script
    // shows them. A row of one picture has no count and no buttons. The row sizes are literal, so
    // a wrong grouping rule in AppView.razor cannot pass here.
    [Theory]
    [InlineData("rsvp", new[] { 3, 8 }, Language.English)]
    [InlineData("rsvp", new[] { 3, 8 }, Language.Dutch)]
    [InlineData("networth", new[] { 4 }, Language.English)]
    [InlineData("networth", new[] { 4 }, Language.Dutch)]
    [InlineData("windowsinstallautomation", new[] { 3 }, Language.English)]
    [InlineData("windowsinstallautomation", new[] { 3 }, Language.Dutch)]
    [InlineData("tnhealthportal", new[] { 3 }, Language.English)]
    [InlineData("tnhealthportal", new[] { 3 }, Language.Dutch)]
    [InlineData("screendimmer", new[] { 1 }, Language.English)]
    [InlineData("screendimmer", new[] { 1 }, Language.Dutch)]
    [InlineData("musikeys", new[] { 3 }, Language.English)]
    [InlineData("musikeys", new[] { 3 }, Language.Dutch)]
    [InlineData("undimoled", new[] { 1 }, Language.English)]
    [InlineData("undimoled", new[] { 1 }, Language.Dutch)]
    public async Task Page_PopupRowsShowTheirCountAndHiddenButtons(string slug, int[] expectedRows, Language language)
    {
        var app = AppPages.For(language).All.Single(page => page.Slug == slug);
        var texts = Texts.For(language);
        var html = await GetHtmlAsync(Languages.PathIn(language, app.Path));

        // Each popup with its own HTML only. A popup is a div with two divs in it (the frame and
        // its bar), so it ends at the third </div> after its start; what follows on the page is
        // not its text, so a check cannot read a neighbour's part or the rest of the page.
        var starts = Regex.Matches(html, "<div id=\"(?<id>[a-z0-9-]+)\" class=\"whole\"")
            .Select(match => (Id: match.Groups["id"].Value, At: match.Index)).ToList();
        var bodies = starts.Select(popup =>
        {
            var end = popup.At;
            for (var div = 0; div < 3; div++)
            {
                end = html.IndexOf("</div>", end, StringComparison.Ordinal);
                Assert.True(end >= 0, $"The popup {popup.Id} has fewer than three </div>.");
                end += "</div>".Length;
            }

            return WebUtility.HtmlDecode(html[popup.At..end]);
        }).ToList();

        var popups = starts.Select((popup, at) => (
            popup.Id,
            Row: Regex.Match(bodies[at], "data-row=\"(?<row>[^\"]*)\"").Groups["row"].Value,
            Body: bodies[at])).ToList();
        Assert.Equal(app.Features.Sum(feature => feature.Pictures.Count), popups.Count);

        // The rows in the order they first appear, with the number of popups the HTML puts in each.
        var rows = popups.GroupBy(popup => popup.Row).ToList();
        Assert.Equal(expectedRows, rows.Select(row => row.Count()).ToArray());

        foreach (var row in rows)
        {
            var size = row.Count();
            foreach (var (at, popup) in row.Index())
            {
                // The id is {slug}-{feature}-{picture}, and the slug has no hyphens.
                var parts = popup.Id.Split('-');
                var feature = app.Features[int.Parse(parts[1], CultureInfo.InvariantCulture)];
                var picture = feature.Pictures[int.Parse(parts[2], CultureInfo.InvariantCulture)];
                Assert.Contains($"aria-label=\"{feature.Title}: {picture.Alt}\" data-row=\"{popup.Row}\"", popup.Body, StringComparison.Ordinal);
                Assert.Contains($"popovertarget=\"{popup.Id}\" popovertargetaction=\"hide\" aria-label=\"{texts.Close}\"", popup.Body, StringComparison.Ordinal);

                if (size > 1)
                {
                    Assert.Contains($"<span class=\"count\">{string.Format(CultureInfo.InvariantCulture, texts.OfTotal, at + 1, size)}</span>", popup.Body, StringComparison.Ordinal);
                    Assert.Contains($"class=\"step previous\" aria-label=\"{texts.PreviousPicture}\" hidden", popup.Body, StringComparison.Ordinal);
                    Assert.Contains($"class=\"step next\" aria-label=\"{texts.NextPicture}\" hidden", popup.Body, StringComparison.Ordinal);
                }
                else
                {
                    Assert.DoesNotContain("class=\"count\"", popup.Body, StringComparison.Ordinal);
                    Assert.DoesNotContain("class=\"step", popup.Body, StringComparison.Ordinal);
                }
            }
        }
    }

    // A small picture is named by its button, the whole picture by its alt text, in both languages.
    [Theory]
    [MemberData(nameof(SlugsAndLanguages))]
    public async Task Page_EveryPictureIsNamedSizedAndLazy(string slug, Language language)
    {
        var app = AppPages.For(language).All.Single(page => page.Slug == slug);
        var texts = Texts.For(language);
        var html = WebUtility.HtmlDecode(await GetHtmlAsync(Languages.PathIn(language, app.Path)));

        var pictures = app.Features.SelectMany(feature => feature.Pictures).ToList();
        var images = Regex.Matches(html, "<img[^>]*src=\"/pictures/[^>]*>").Select(match => match.Value).ToList();
        Assert.Equal(2 * pictures.Count, images.Count);
        Assert.All(images, image =>
        {
            Assert.Matches(" width=\"[1-9][0-9]*\" height=\"[1-9][0-9]*\"", image);
            Assert.Contains(" loading=\"lazy\"", image, StringComparison.Ordinal);
        });
        Assert.All(pictures, picture =>
        {
            Assert.NotEmpty(picture.Alt);
            Assert.Contains($"aria-label=\"{string.Format(CultureInfo.InvariantCulture, texts.ShowLarger, picture.Alt)}\"", html, StringComparison.Ordinal);
            Assert.Contains($"alt=\"{picture.Alt}\"", html, StringComparison.Ordinal);
        });
    }

    // Every picture of both languages, each file once: every app but NetWorth shares its
    // pictures between the languages. The photos of the hardware page follow the same rules.
    [Fact]
    public async Task Pictures_AreSmallWithoutMetadata_AndHaveTheStatedSize()
    {
        var client = factory.CreateClient();

        var pictures = AppPages.For(Language.English).All.Concat(AppPages.For(Language.Dutch).All)
            .SelectMany(app => app.Features.SelectMany(feature => feature.Pictures)
                .Select(picture => (File: $"{app.Slug}/{picture.File}", picture.Width, picture.Height)))
            .Concat(HardwareStory.For(Language.English).Timelines.SelectMany(timeline => timeline.Entries)
                .SelectMany(entry => entry.Photos)
                .Select(photo => (File: $"hardware/{photo.File}", photo.Width, photo.Height)))
            .Distinct()
            .ToList();
        Assert.Equal(13, pictures.Count(picture => picture.File.StartsWith("hardware/", StringComparison.Ordinal)));

        foreach (var (file, width, height) in pictures)
        {
            var response = await client.GetAsync(new Uri($"/pictures/{file}", UriKind.Relative), Token);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var bytes = await response.Content.ReadAsByteArrayAsync(Token);

            Assert.True(bytes.Length <= MaxPictureBytes, $"{file} is {bytes.Length} bytes, at most {MaxPictureBytes} is allowed.");
            if (file.EndsWith(".svg", StringComparison.Ordinal))
            {
                Assert.Equal("image/svg+xml", response.Content.Headers.ContentType?.MediaType);
                var svg = Encoding.UTF8.GetString(bytes);
                Assert.DoesNotContain("<metadata", svg, StringComparison.OrdinalIgnoreCase);
                Assert.Contains($"width=\"{width}\" height=\"{height}\"", svg, StringComparison.Ordinal);
            }
            else
            {
                Assert.Equal("image/webp", response.Content.Headers.ContentType?.MediaType);
                Assert.Equal((width, height), ReadWebpSizeAndRejectMetadata(bytes));
            }
        }
    }

    // The Dutch page of every app shows the Dutch texts and the Dutch words of the site's own parts.
    [Theory]
    [MemberData(nameof(Slugs))]
    public async Task DutchPage_ShowsEveryText(string slug)
    {
        var app = AppPages.For(Language.Dutch).All.Single(page => page.Slug == slug);
        var texts = Texts.For(Language.Dutch);

        var html = PageText.Unmarked(WebUtility.HtmlDecode(await GetHtmlAsync(Languages.PathIn(Language.Dutch, app.Path))));

        var all = new[] { app.What, app.Why, app.WhyHeading, app.PictureNote, app.Example?.Caption, app.Example?.Command }
            .Concat(app.Facts.Concat(app.How).SelectMany(item => new[] { item.Title, item.Text }))
            .Concat(app.Features.SelectMany(feature => new[] { feature.Title, feature.Text }
                .Concat(feature.Pictures.Select(picture => picture.Alt))))
            .OfType<string>();
        Assert.All(all, text => Assert.Contains(TextMarkup.Plain(text), html, StringComparison.Ordinal));
        Assert.Contains($"<h2>{texts.WhatItIs}</h2>", html, StringComparison.Ordinal);
        Assert.Contains($"<h2>{texts.WhatItDoes}</h2>", html, StringComparison.Ordinal);
        Assert.Contains($"<h2>{texts.HowItWorks}</h2>", html, StringComparison.Ordinal);
        Assert.Contains($"aria-label=\"{texts.Close}\"", html, StringComparison.Ordinal);
        Assert.Contains($"href=\"{app.GitHub}\" target=\"_blank\"", html, StringComparison.Ordinal);
        if (app.Release is not null)
        {
            Assert.Contains($"href=\"{app.Release}\" target=\"_blank\"", html, StringComparison.Ordinal);
        }
        Assert.DoesNotContain("<h2>What it is</h2>", html, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(Slugs))]
    public async Task DutchPage_HasItsOwnTitleAndDescription(string slug)
    {
        var app = AppPages.For(Language.Dutch).All.Single(page => page.Slug == slug);

        var html = WebUtility.HtmlDecode(await GetHtmlAsync(Languages.PathIn(Language.Dutch, app.Path)));

        Assert.Contains($"<title>{app.Name} · {Profile.Name}</title>", html, StringComparison.Ordinal);
        var description = Assert.Single(Regex.Matches(html, "<meta name=\"description\" content=\"(?<text>[^\"]*)\"")).Groups["text"].Value;
        Assert.Equal(app.Summary, description);
    }

    // NetWorth has its own pictures per language; the other apps keep theirs on both.
    [Fact]
    public async Task DutchNetWorth_ShowsItsOwnPictures()
    {
        var dutch = WebUtility.HtmlDecode(await GetHtmlAsync("/nl/networth"));
        var english = WebUtility.HtmlDecode(await GetHtmlAsync("/networth"));

        Assert.Contains("src=\"/pictures/networth/nl/", dutch, StringComparison.Ordinal);
        Assert.DoesNotContain("src=\"/pictures/networth/nl/", english, StringComparison.Ordinal);
        Assert.Contains("src=\"/pictures/networth/overview", english, StringComparison.Ordinal);

        var client = factory.CreateClient();
        foreach (var file in Regex.Matches(dutch, "src=\"(?<file>/pictures/networth/nl/[^\"]+[.]webp)\"").Select(match => match.Groups["file"].Value).Distinct())
        {
            var response = await client.GetAsync(new Uri(file, UriKind.Relative), Token);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("image/webp", response.Content.Headers.ContentType?.MediaType);
        }
    }

    // A later API project of an app shares the address of its page; the Dutch page shows the app only.
    [Fact]
    public async Task DutchPage_OfAnAppWithAnApi_ShowsOnlyTheApp()
    {
        var api = new TestProject("rsvp", group => group.MapGet("/ping", () => "pong"));
        await using var withApi = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(
            services => services.AddSingleton(new ProjectRegistry([new HelloProject(), api]))));

        var response = await withApi.CreateClient().GetAsync(new Uri("/nl/rsvp", UriKind.Relative), Token);
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Token));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("<h2>Wat het is</h2>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<h2>API</h2>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("/rsvp/api", html, StringComparison.Ordinal);
    }

    // A later API project of an app shares the address of its page.
    [Fact]
    public async Task Page_OfAnAppWithAnApi_ShowsTheAppAndTheApi()
    {
        var api = new TestProject("rsvp", group => group.MapGet("/ping", () => "pong"));
        await using var withApi = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(
            services => services.AddSingleton(new ProjectRegistry([new HelloProject(), api]))));

        var response = await withApi.CreateClient().GetAsync(new Uri("/rsvp", UriKind.Relative), Token);
        var html = await response.Content.ReadAsStringAsync(Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("<h2>What it is</h2>", html, StringComparison.Ordinal);
        Assert.Contains("/rsvp/api/ping", html, StringComparison.Ordinal);
        Assert.Contains("/openapi/rsvp.json", html, StringComparison.Ordinal);
        Assert.True(html.IndexOf("<h2>How it works</h2>", StringComparison.Ordinal) < html.IndexOf("<h2>API</h2>", StringComparison.Ordinal));
    }

    // The app's page does not open the API: it needs its project's key, as every project does.
    [Fact]
    public async Task Api_OfAProjectWithAnAppSlug_StillNeedsItsKey()
    {
        await using var app = await ApiTestHost.StartAsync(
            new Dictionary<string, string?> { ["RateLimiting:PermitsPerMinute"] = "100" },
            new TestProject("rsvp", group => group.MapGet("/ping", () => "pong")));

        var response = await app.GetTestClient().GetAsync(new Uri("/rsvp/api/ping", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Page_OfAProjectWithoutAnApp_HasNoAppPart()
    {
        var html = await GetHtmlAsync("/hello");

        Assert.DoesNotContain("What it is", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<h2>API</h2>", html, StringComparison.Ordinal);
        Assert.Contains("<h1>Hello API</h1>", html, StringComparison.Ordinal);
    }

    [Fact]
    public void ReadWebpSizeAndRejectMetadata_RejectsMetadata()
    {
        Assert.All(["EXIF", "XMP "], chunk =>
        {
            var exception = Record.Exception(() => ReadWebpSizeAndRejectMetadata(Webp(chunk)));

            Assert.NotNull(exception);
            Assert.Contains("metadata", exception.Message, StringComparison.Ordinal);
        });
    }

    // RIFF chunks: a lossy (VP8) or lossless (VP8L) image holds its size; EXIF and XMP are refused.
    private static (int Width, int Height) ReadWebpSizeAndRejectMetadata(byte[] bytes)
    {
        Assert.Equal("RIFF", Encoding.ASCII.GetString(bytes, 0, 4));
        Assert.Equal("WEBP", Encoding.ASCII.GetString(bytes, 8, 4));
        Assert.Equal(bytes.Length - 8, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(4)));

        var width = 0;
        var height = 0;
        for (var at = 12; at + 8 <= bytes.Length;)
        {
            var chunk = Encoding.ASCII.GetString(bytes, at, 4);
            var length = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(at + 4));
            var data = at + 8;
            switch (chunk)
            {
                case "VP8 ":
                    width = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(data + 6)) & 0x3FFF;
                    height = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(data + 8)) & 0x3FFF;
                    break;
                case "VP8L":
                    var bits = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(data + 1));
                    width = (int)(bits & 0x3FFF) + 1;
                    height = (int)((bits >> 14) & 0x3FFF) + 1;
                    break;
                default:
                    Assert.Fail($"The picture holds a metadata or unknown chunk: '{chunk}'.");
                    break;
            }

            // A chunk of an odd length has one byte of padding.
            at = data + length + (length & 1);
        }

        Assert.True(width > 0, "The picture has no image chunk.");
        return (width, height);
    }

    private static byte[] Webp(string chunk)
    {
        byte[] body = [.. Encoding.ASCII.GetBytes("WEBP" + chunk), 2, 0, 0, 0, 0, 0];
        var length = new byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(length, body.Length);
        return [.. Encoding.ASCII.GetBytes("RIFF"), .. length, .. body];
    }

    private static AppPage App(string slug) => AppPages.All.Single(app => app.Slug == slug);

    private async Task<string> GetHtmlAsync(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsStringAsync(Token);
    }
}
