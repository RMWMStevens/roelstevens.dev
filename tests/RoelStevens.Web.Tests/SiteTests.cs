using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.TestHost;
using RoelStevens.Web.Content;
using RoelStevens.Web.Hosting;
using RoelStevens.Web.Tests.Support;
using HelloProject = RoelStevens.Projects.Hello.HelloProject;

namespace RoelStevens.Web.Tests;

public sealed class SiteTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    // One pattern for what a card is, so the tests that read cards cannot drift apart.
    private const string CardPattern = """<a class="(?:app|row)"[^>]*>.*?</a>""";

    private ProjectRegistry Registry => factory.Services.GetRequiredService<ProjectRegistry>();

    // The site-wide tests also run on every app page and on every page about how I work, in both
    // languages.
    public static TheoryData<string> AppPaths => new(AppPages.All.Select(app => app.Path));

    public static TheoryData<string> DutchAppPaths => new(AppPages.For(Language.Dutch).All.Select(app => Languages.PathIn(Language.Dutch, app.Path)));

    // Every spelling that shows an app page: the canonical path, in upper case, and with a trailing slash.
    public static TheoryData<string> AppPathSpellings => new(AppPages.All.SelectMany(app =>
        new[] { app.Path, app.Path.ToUpperInvariant(), app.Path + "/" }
        .Concat(new[] { Languages.PathIn(Language.Dutch, app.Path), Languages.PathIn(Language.Dutch, app.Path).ToUpperInvariant(), Languages.PathIn(Language.Dutch, app.Path) + "/" })));

    public static TheoryData<string> StoryPaths => new(HowIWork.All.Select(page => page.Path));

    public static TheoryData<string> DutchStoryPaths => new(HowIWork.For(Language.Dutch).All.Select(page => Languages.PathIn(Language.Dutch, page.Path)));

    public static TheoryData<string> TextPaths => new(new[] { "/", "/hardware" }
        .Concat(AppPages.All.Select(app => app.Path))
        .Concat(HowIWork.All.Select(page => page.Path))
        .SelectMany(path => new[] { path, Languages.PathIn(Language.Dutch, path) }));

    // A term's mark that a page shows as it is written, or a term explained twice on one page (two
    // elements with the same id), is a mistake in the text.
    [Theory]
    [MemberData(nameof(TextPaths))]
    public async Task Page_ShowsNoRawMark_AndExplainsATermOnce(string path)
    {
        var html = await GetHtmlAsync(path);

        Assert.DoesNotContain("]{", html, StringComparison.Ordinal);
        var terms = Regex.Matches(html, "id=\"term-(?<term>[A-Za-z0-9]+)\"").Select(match => match.Groups["term"].Value).ToList();
        Assert.Equal(terms.Distinct(), terms);
    }

    // The site writes a plain "-", never an en dash, so the page and the nerd version show the same sign.
    // Decoded first: Blazor sends a non-ASCII character as an entity (&#x2013;), not as the character.
    [Theory]
    [MemberData(nameof(TextPaths))]
    public async Task Page_HoldsNoEnDash(string path)
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync(path));

        Assert.DoesNotContain("–", html, StringComparison.Ordinal);
    }

    // The deploy job reads the commit from the end of this line.
    [Fact]
    public async Task Health_ReturnsHealthyWithVersionAndCommit()
    {
        var response = await factory.CreateClient().GetAsync(new Uri("/health", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Matches(@"^Healthy \d+\.\d+\.\d+\+[0-9a-f]{7}$", await response.Content.ReadAsStringAsync(Token));
    }

    [Theory]
    [InlineData("0.1.0+1234567890abcdef", "0.1.0+1234567")]
    [InlineData("0.1.0+123", "0.1.0+123")]
    [InlineData("0.1.0", "0.1.0")]
    [InlineData(null, "unknown")]
    public void HealthResponse_ShortVersion_CutsTheCommit(string? informationalVersion, string expected)
    {
        Assert.Equal(expected, HealthResponse.ShortVersion(informationalVersion));
    }

    [Theory]
    [InlineData("/", HttpStatusCode.OK)]
    [InlineData("/hello", HttpStatusCode.OK)]
    [InlineData("/does-not-exist", HttpStatusCode.NotFound)]
    [InlineData("/a/b/c", HttpStatusCode.NotFound)]
    [InlineData("/rsvp", HttpStatusCode.OK)]
    [InlineData("/RSVP", HttpStatusCode.OK)]
    [InlineData("/rsvp/", HttpStatusCode.OK)]
    [InlineData("/networth", HttpStatusCode.OK)]
    [InlineData("/windowsinstallautomation", HttpStatusCode.OK)]
    [InlineData("/tnhealthportal", HttpStatusCode.OK)]
    [InlineData("/screendimmer", HttpStatusCode.OK)]
    [InlineData("/musikeys", HttpStatusCode.OK)]
    [InlineData("/MUSIKEYS", HttpStatusCode.OK)]
    [InlineData("/musikeys/", HttpStatusCode.OK)]
    [InlineData("/undimoled", HttpStatusCode.OK)]
    [InlineData("/nl/undimoled", HttpStatusCode.OK)]
    [InlineData("/ai", HttpStatusCode.OK)]
    [InlineData("/ethos", HttpStatusCode.OK)]
    [InlineData("/nl", HttpStatusCode.OK)]
    [InlineData("/nl/ai", HttpStatusCode.OK)]
    [InlineData("/nl/ethos", HttpStatusCode.OK)]
    [InlineData("/nl/rsvp", HttpStatusCode.OK)]
    [InlineData("/nl/networth", HttpStatusCode.OK)]
    [InlineData("/nl/windowsinstallautomation", HttpStatusCode.OK)]
    [InlineData("/nl/tnhealthportal", HttpStatusCode.OK)]
    [InlineData("/nl/screendimmer", HttpStatusCode.OK)]
    [InlineData("/nl/musikeys", HttpStatusCode.OK)]
    [InlineData("/nl/hello", HttpStatusCode.NotFound)]
    [InlineData("/nl/gone", HttpStatusCode.NotFound)]
    [InlineData("/nl/principles", HttpStatusCode.NotFound)]
    [InlineData("/principes", HttpStatusCode.NotFound)]
    [InlineData("/hardware", HttpStatusCode.OK)]
    [InlineData("/nl/hardware", HttpStatusCode.OK)]
    [InlineData("/nl/hardware/history", HttpStatusCode.NotFound)]
    [InlineData("/hardware/geschiedenis", HttpStatusCode.NotFound)]
    public async Task Head_OnAPage_AnswersAsGet(string path, HttpStatusCode expected)
    {
        using var request = new HttpRequestMessage(HttpMethod.Head, path);

        var response = await factory.CreateClient().SendAsync(request, Token);

        // Kestrel leaves out the body of a HEAD answer; the test server does not.
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/hello")]
    [InlineData("/not-found")]
    [InlineData("/nl")]
    [MemberData(nameof(AppPaths))]
    [MemberData(nameof(DutchAppPaths))]
    [MemberData(nameof(StoryPaths))]
    [MemberData(nameof(DutchStoryPaths))]
    [InlineData("/hardware")]
    [InlineData("/nl/hardware")]
    public async Task Post_OnAPage_Returns405(string path)
    {
        using var content = new FormUrlEncodedContent([]);

        var response = await factory.CreateClient().PostAsync(new Uri(path, UriKind.Relative), content, Token);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    // Blazor runs without its own script files; menu.js, nerd.js and pictures.js are static files of the site's own.
    [Theory]
    [InlineData("/_framework/blazor.web.js")]
    [InlineData("/_framework/blazor.server.js")]
    public async Task BlazorScript_IsNotServed(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ProjectPage_ForHello_HasNoSourceLink()
    {
        var html = await GetHtmlAsync("/hello");

        Assert.DoesNotContain("<dt>Source</dt>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("github.com/RMWMStevens/roelstevens.dev", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/hello/api/whoami", "200,401,403,429")]
    [InlineData("/hello/api/greetings/{language}", "200,400,404,429")]
    public async Task OpenApiDocument_ListsTheAnswersOfTheHost(string path, string expected)
    {
        var document = await factory.CreateClient().GetFromJsonAsync<JsonElement>(
            new Uri("/openapi/hello.json", UriKind.Relative), Token);

        var responses = document.GetProperty("paths").GetProperty(path).GetProperty("get").GetProperty("responses");

        Assert.Equal(expected, string.Join(',', responses.EnumerateObject().Select(response => response.Name).Order(StringComparer.Ordinal)));
    }

    // The APIs are only for when they are needed, so the home page does not show them.
    [Fact]
    public async Task Home_ShowsNoHostedProject()
    {
        var html = await GetHtmlAsync("/");

        Assert.NotEmpty(Registry.Projects);
        foreach (var project in Registry.Projects)
        {
            Assert.DoesNotContain(project.Name, html, StringComparison.Ordinal);
            Assert.DoesNotContain(project.ApiPath, html, StringComparison.Ordinal);
            Assert.DoesNotContain($"href=\"{project.Slug}\"", html, StringComparison.Ordinal);
            Assert.DoesNotContain($"href=\"/{project.Slug}\"", html, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task Home_EveryCardAndRow_IsALinkWithAnArrow()
    {
        var html = await GetHtmlAsync("/");

        var cards = Regex.Matches(html, CardPattern, RegexOptions.Singleline);

        Assert.Equal(Profile.Apps.Count + Profile.SelectedWork.Count + HowIWork.All.Count, cards.Count);
        Assert.All(cards, card => Assert.Contains("class=\"icon arrow\"", card.Value, StringComparison.Ordinal));
    }

    // RSipe has its own site: its card opens it in a new tab, with the arrow that points out. Every
    // other card and row goes to its page here, in the same tab, with the arrow that points right.
    [Fact]
    public async Task Home_CardsAndRowsGoToTheirPage()
    {
        var html = await GetHtmlAsync("/");

        var cards = Regex.Matches(html, CardPattern, RegexOptions.Singleline).Select(card => card.Value).ToList();
        var pages = AppPages.All.Select(app => app.Path).Concat(HowIWork.All.Select(page => page.Path)).ToList();

        var local = cards.Where(card => card.Contains("href=\"/", StringComparison.Ordinal)).ToList();
        Assert.Equal(pages.Order(), local.Select(card => Regex.Match(card, "href=\"([^\"]*)\"").Groups[1].Value).Order());
        Assert.All(local, card =>
        {
            Assert.DoesNotContain(" target=", card, StringComparison.Ordinal);
            Assert.Contains("M4 12h16M13 5l7 7-7 7", card, StringComparison.Ordinal);
        });

        var away = Assert.Single(cards.Except(local));
        Assert.Contains("href=\"https://rsipe.com/\" target=\"_blank\"", away, StringComparison.Ordinal);
        Assert.Contains("M7 17 17 7M9 7h8v8", away, StringComparison.Ordinal);
    }

    // The icon is a link of its own next to the card's link, never inside it. The row of a page
    // about how I work has one too, when that page has a repo.
    [Fact]
    public async Task Home_EveryAppAndWork_HasAGitHubIcon()
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync("/"));

        var icons = Regex.Matches(html, "<a class=\"repo\"[^>]*>").Select(match => match.Value).ToList();
        var expected = Profile.Apps.Select(app => (app.Name, app.GitHub))
            .Concat(Profile.SelectedWork.Select(work => (work.Name, work.GitHub)))
            .Concat(HowIWork.All.Where(page => page.Repo is not null).Select(page => (Name: page.Repo!.Label, GitHub: page.Repo.Url)))
            .ToList();

        Assert.Equal(expected.Count, icons.Count);
        Assert.All(expected, app => Assert.Single(icons, icon =>
            icon.Contains($"href=\"{app.GitHub}\"", StringComparison.Ordinal)
            && icon.Contains($"aria-label=\"{app.Name} on GitHub\"", StringComparison.Ordinal)));
        Assert.All(Regex.Matches(html, CardPattern, RegexOptions.Singleline), card => Assert.DoesNotContain("class=\"repo\"", card.Value, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Home_PageTitleIsNameAndRole()
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync("/"));

        Assert.Contains($"<title>{Profile.Name} · {Profile.Role}</title>", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Home_ShowsEveryIntroductionParagraph()
    {
        var html = PageText.Unmarked(WebUtility.HtmlDecode(await GetHtmlAsync("/")));

        Assert.All(Profile.Introduction, paragraph => Assert.Contains(TextMarkup.Plain(paragraph), html, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Home_TaglineIsOnlyInTheDescription()
    {
        var html = await GetHtmlAsync("/");

        Assert.Contains($"<meta name=\"description\" content=\"{Profile.Tagline}\" />", html, StringComparison.Ordinal);
        var decoded = WebUtility.HtmlDecode(html);
        Assert.Single(Regex.Matches(decoded, Regex.Escape(Profile.Tagline)));
    }

    [Theory]
    [InlineData("/", new[] { "Apps & tools", "How I work", "Experience", "Education", "Previous work", "Contact" })]
    [InlineData("/nl", new[] { "Apps & tools", "Hoe ik werk", "Werkervaring", "Opleiding", "Eerdere projecten", "Contact" })]
    public async Task Home_SectionsAreInOrder(string path, string[] expected)
    {
        var html = await GetHtmlAsync(path);

        var headings = Regex.Matches(html, "<h2>(?<title>[^<]+)</h2>").Select(match => WebUtility.HtmlDecode(match.Groups["title"].Value));

        Assert.Equal(expected, headings);
    }

    // WindowsInstallAutomation is one of the tools, so it has a card with the apps and no row.
    [Theory]
    [InlineData("/", Language.English)]
    [InlineData("/nl", Language.Dutch)]
    public async Task Home_HasSixCardsAndTwoRowsOfPreviousWork(string path, Language language)
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync(path));

        var cards = Regex.Matches(html, """<a class="app"[^>]*>.*?</a>""", RegexOptions.Singleline)
            .Select(card => Regex.Replace(Regex.Match(card.Value, "<h3>(?<name>.*?)</h3>", RegexOptions.Singleline).Groups["name"].Value, "<wbr ?/?>", string.Empty));

        var heading = Regex.Escape($"<h2>{Texts.For(language).SelectedWork}</h2>");
        var previous = Regex.Match(html, heading + ".*?</section>", RegexOptions.Singleline).Value;
        var rows = Regex.Matches(previous, "<strong>(?<name>.*?)</strong>")
            .Select(row => Regex.Replace(row.Groups["name"].Value, "<wbr ?/?>", string.Empty));

        Assert.Equal(["RSipe", "RSVP", "NetWorth", "MusiKeys", "WindowsInstallAutomation", "UndimOLED"], cards);
        Assert.Equal(["TN.HealthPortal", "ScreenDimmer"], rows);
    }

    [Fact]
    public async Task Home_AppCardsShowNameTextAndLink()
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync("/"));

        var cards = Regex.Matches(html, CardPattern, RegexOptions.Singleline);

        foreach (var app in Profile.Apps)
        {
            var card = CardByName(cards, app.Name);
            Assert.Contains($"href=\"{app.Url}\"", card, StringComparison.Ordinal);
            Assert.Contains(TextMarkup.Plain(app.Description), PageText.Unmarked(card), StringComparison.Ordinal);
        }

        Assert.Contains("A desktop app that keeps track of my money: net worth, spending and fixed costs, with an optional Household view.", html, StringComparison.Ordinal);
    }

    // The site describes each app as it will be, never what is missing.
    [Theory]
    [InlineData("/")]
    [InlineData("/hello")]
    [InlineData("/not-found")]
    [InlineData("/nl")]
    [MemberData(nameof(AppPaths))]
    [MemberData(nameof(DutchAppPaths))]
    [MemberData(nameof(StoryPaths))]
    [MemberData(nameof(DutchStoryPaths))]
    [InlineData("/hardware")]
    [InlineData("/nl/hardware")]
    public async Task Pages_SayNothingIsUnfinished(string path)
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync(path, allowNotFound: true));

        string[] phrases = ["work in progress", "is in development", "still in development", "early version", "so far", "coming soon", "coming later", "komt later", "class=\"status\""];
        Assert.All(phrases, phrase => Assert.DoesNotContain(phrase, html, StringComparison.OrdinalIgnoreCase));
    }

    // Each card and row shows its project's own logo, or the line icon when it has none.
    [Fact]
    public async Task Home_CardsAndRowsShowTheirOwnLogo()
    {
        var html = await GetHtmlAsync("/");
        var cards = Regex.Matches(html, CardPattern, RegexOptions.Singleline);

        foreach (var app in Profile.Apps)
        {
            Assert.Matches(LogoPattern(app.Logo), CardByName(cards, app.Name));
        }

        foreach (var work in Profile.SelectedWork)
        {
            var row = RowByName(cards, work.Name);
            if (work.Logo is not null)
            {
                Assert.Matches(LogoPattern(work.Logo), row);
                Assert.DoesNotContain("class=\"glyph\"", row, StringComparison.Ordinal);
            }
            else
            {
                Assert.Contains("class=\"glyph\"", row, StringComparison.Ordinal);
                Assert.DoesNotContain("class=\"logo\"", row, StringComparison.Ordinal);
            }
        }
    }

    // A card or row is found by its name, which may carry a <wbr> between its words. Only the tag
    // is stripped, never whitespace: a name rendered with spaces must not match, because nerd.js
    // reads it as text and would show the spaces.
    private static string CardByName(MatchCollection cards, string name) => ByName(cards, $"<h3>{name}</h3>");

    private static string RowByName(MatchCollection cards, string name) => ByName(cards, $"<strong>{name}</strong>");

    private static string ByName(MatchCollection cards, string title) =>
        Assert.Single(cards, card => Regex.Replace(card.Value, "<wbr ?/?>", string.Empty).Contains(title, StringComparison.Ordinal)).Value;

    // The technologies of a work row are labels, and a long name breaks between its words, not in one.
    [Fact]
    public async Task Home_WorkRowsShowLabelsAndBreakLongNamesBetweenWords()
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync("/"));
        var cards = Regex.Matches(html, CardPattern, RegexOptions.Singleline);

        foreach (var work in Profile.SelectedWork)
        {
            var row = RowByName(cards, work.Name);
            foreach (var technology in work.Technologies)
            {
                Assert.Contains($"<span>{technology}</span>", row, StringComparison.Ordinal);
            }

            Assert.DoesNotContain("·", row, StringComparison.Ordinal);

            // The name stands in one piece of text, with a <wbr> between its words and no spaces:
            // nerd.js reads the row as text and would show the spaces. The split pattern is repeated
            // here on purpose, as the oracle: reusing WordSplit would let a broken split pass.
            var brokenName = Regex.Replace(work.Name, "(?<=[a-z.])(?=[A-Z])", "<wbr>");
            Assert.Contains($"<strong>{brokenName}</strong>", row, StringComparison.Ordinal);
        }
    }

    // One img of 48 px with an empty alt (the name stands next to it), served from the site itself.
    // The address may carry the fingerprint that MapStaticAssets adds, and Blazor writes an empty
    // alt as the bare attribute.
    private static string LogoPattern(string file) =>
        $"<img class=\"logo\" src=\"/logos/{Regex.Escape(file[..^4])}(\\.[a-z0-9]+)?\\.svg\" alt(=\"\")? width=\"48\" height=\"48\"";

    [Fact]
    public async Task Home_HasNoRemovedSelectedWork()
    {
        var html = await GetHtmlAsync("/");

        Assert.DoesNotContain("NativeBlack", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Battleships", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Home_ContactSectionShowsAreaAndButtons()
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync("/"));

        var section = Regex.Match(html, "<h2>Contact</h2>(?<body>.*?)</section>", RegexOptions.Singleline);
        Assert.True(section.Success, "The home page has a Contact section.");
        var body = section.Groups["body"].Value;

        Assert.Contains(Profile.Area, body, StringComparison.Ordinal);
        Assert.Contains("class=\"photo\"", body, StringComparison.Ordinal);
        Assert.Single(Regex.Matches(body, Regex.Escape($"href=\"mailto:{Profile.Email}\"")));
        Assert.Single(Regex.Matches(body, "href=\"https://github.com/RMWMStevens\""));
        Assert.Single(Regex.Matches(body, "href=\"https://www.linkedin.com/in/rmwmstevens/\""));

        // The header, the Contact section and the footer each keep their own GitHub and LinkedIn buttons.
        Assert.Equal(3, Regex.Matches(html, "href=\"https://github.com/RMWMStevens\"").Count);
        Assert.Equal(3, Regex.Matches(html, "href=\"https://www.linkedin.com/in/rmwmstevens/\"").Count);
    }

    [Fact]
    public async Task Home_ContactButtonsSitBetweenEmailOffComments()
    {
        var html = await GetHtmlAsync("/");

        var match = Regex.Match(html, "<!--email_off-->(?<buttons>.*?)<!--/email_off-->", RegexOptions.Singleline);

        Assert.True(match.Success, "The Contact buttons sit between the email_off comments.");
        Assert.Contains($"mailto:{Profile.Email}", match.Groups["buttons"].Value, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/", true)]
    [InlineData("/nl", true)]
    [InlineData("/hello", false)]
    [InlineData("/a/b/c", false)]
    [InlineData("/rsvp", false)]
    [InlineData("/nl/rsvp", false)]
    [InlineData("/networth", false)]
    [InlineData("/windowsinstallautomation", false)]
    [InlineData("/tnhealthportal", false)]
    [InlineData("/screendimmer", false)]
    [InlineData("/musikeys", false)]
    [InlineData("/nl/musikeys", false)]
    [InlineData("/undimoled", false)]
    [InlineData("/ai", false)]
    [InlineData("/ethos", false)]
    [InlineData("/nl/ethos", false)]
    [InlineData("/hardware", false)]
    [InlineData("/nl/hardware", false)]
    public async Task Photo_IsOnlyOnTheHomePage(string path, bool expected)
    {
        var html = await GetHtmlAsync(path, allowNotFound: true);

        Assert.Equal(expected, html.Contains("class=\"photo\"", StringComparison.Ordinal));
        if (expected)
        {
            var portrait = Languages.OfPath(path) == Language.Dutch ? "Portret van" : "Portrait of";
            Assert.Contains($"alt=\"{portrait} {Profile.Name}\"", WebUtility.HtmlDecode(html), StringComparison.Ordinal);
        }
    }

    // Every page with a version in the other language has the language button, last in the header's
    // row of links: the flag and the letters of the other language, named for a screen reader.
    [Theory]
    [InlineData("/", "/nl", "nl", "NL, Nederlands")]
    [InlineData("/ai", "/nl/ai", "nl", "NL, Nederlands")]
    [InlineData("/ethos", "/nl/ethos", "nl", "NL, Nederlands")]
    [InlineData("/rsvp", "/nl/rsvp", "nl", "NL, Nederlands")]
    [InlineData("/nl", "/", "en", "EN, English")]
    [InlineData("/nl/ai", "/ai", "en", "EN, English")]
    [InlineData("/nl/ethos", "/ethos", "en", "EN, English")]
    [InlineData("/nl/rsvp", "/rsvp", "en", "EN, English")]
    [InlineData("/nl/networth", "/networth", "en", "EN, English")]
    [InlineData("/musikeys", "/nl/musikeys", "nl", "NL, Nederlands")]
    [InlineData("/nl/musikeys", "/musikeys", "en", "EN, English")]
    [InlineData("/undimoled", "/nl/undimoled", "nl", "NL, Nederlands")]
    [InlineData("/nl/undimoled", "/undimoled", "en", "EN, English")]
    [InlineData("/hardware", "/nl/hardware", "nl", "NL, Nederlands")]
    [InlineData("/nl/hardware", "/hardware", "en", "EN, English")]
    public async Task Pages_HaveTheLanguageButtonLastInTheHeader(string path, string target, string code, string name)
    {
        var html = await GetHtmlAsync(path);

        var button = Regex.Match(html, "<ul class=\"links\">(?<links>.*?)</ul>\\s*<nav", RegexOptions.Singleline);
        if (!button.Success)
        {
            button = Regex.Match(html, "<ul class=\"links\">(?<links>.*?)</ul>", RegexOptions.Singleline);
        }

        var links = Regex.Matches(button.Groups["links"].Value, "<li>.*?</li>", RegexOptions.Singleline);
        var last = links[^1].Value;
        Assert.Contains("class=\"language\"", last, StringComparison.Ordinal);
        Assert.Contains($"href=\"{target}\"", last, StringComparison.Ordinal);
        Assert.Contains($"lang=\"{code}\"", last, StringComparison.Ordinal);
        Assert.Contains($"hreflang=\"{code}\"", last, StringComparison.Ordinal);
        Assert.Contains($"aria-label=\"{name}\"", last, StringComparison.Ordinal);
        Assert.Contains("class=\"flag\"", last, StringComparison.Ordinal);
        Assert.Contains("aria-hidden=\"true\"", last, StringComparison.Ordinal);
        Assert.Single(Regex.Matches(html, "class=\"language\""));
    }

    // An API page has no version in the other language, so it has no button.
    [Fact]
    public async Task ApiPage_HasNoLanguageButton()
    {
        var html = await GetHtmlAsync("/hello");

        Assert.DoesNotContain("class=\"language\"", html, StringComparison.Ordinal);
    }

    // The not-found and error pages have the button too, to the other language's home page.
    [Theory]
    [InlineData("/not-found", "/nl")]
    [InlineData("/a/b/c", "/nl")]
    [InlineData("/nl/gone", "/")]
    [InlineData("/Error", "/nl")]
    public async Task ErrorPages_HaveTheButtonToTheOtherHome(string path, string target)
    {
        var html = await GetHtmlAsync(path, allowNotFound: true);

        var button = Regex.Match(html, "<a class=\"language\" href=\"(?<target>[^\"]*)\"");
        Assert.True(button.Success, "The page has the language button.");
        Assert.Equal(target, button.Groups["target"].Value);
    }

    [Fact]
    public async Task Photo_IsASmallSquareJpegWithoutMetadata()
    {
        var html = await GetHtmlAsync("/");
        var file = Regex.Match(html, "src=\"(?<file>[^\"]*\\.jpg)\"").Groups["file"].Value;
        Assert.NotEmpty(file);

        var response = await factory.CreateClient().GetAsync(new Uri(file, UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("image/jpeg", response.Content.Headers.ContentType?.MediaType);
        var bytes = await response.Content.ReadAsByteArrayAsync(Token);
        Assert.True(bytes.Length <= 50 * 1024, $"photo.jpg is {bytes.Length} bytes, at most 50 KB is allowed.");

        var (width, height) = ReadSizeAndRejectMetadata(bytes);
        Assert.Equal((336, 336), (width, height));
    }

    [Fact]
    public void ReadSizeAndRejectMetadata_ReadsTheSizeAndAllowsApp0()
    {
        var (width, height) = ReadSizeAndRejectMetadata(JpegBytes(0xE0, 0xC0));

        Assert.Equal((336, 336), (width, height));
    }

    // APP1 is EXIF, APP2 a colour profile, APP13 Photoshop/IPTC (city and location), 0xFE a comment.
    [Theory]
    [InlineData(0xE1)]
    [InlineData(0xE2)]
    [InlineData(0xED)]
    [InlineData(0xEF)]
    [InlineData(0xFE)]
    public void ReadSizeAndRejectMetadata_RejectsMetadataBeforeTheSize(int marker)
    {
        var exception = Record.Exception(() => ReadSizeAndRejectMetadata(JpegBytes((byte)marker, 0xC0)));

        Assert.NotNull(exception);
        Assert.Contains("metadata", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(0xE1)]
    [InlineData(0xED)]
    [InlineData(0xFE)]
    public void ReadSizeAndRejectMetadata_RejectsMetadataAfterTheSize(int marker)
    {
        var exception = Record.Exception(() => ReadSizeAndRejectMetadata(JpegBytes(0xC0, (byte)marker)));

        Assert.NotNull(exception);
        Assert.Contains("metadata", exception.Message, StringComparison.Ordinal);
    }

    // A phone can add a second image, with its own metadata, after the first one.
    [Fact]
    public void ReadSizeAndRejectMetadata_RejectsWhatFollowsTheImage()
    {
        byte[][] files = [[.. JpegBytes(0xC0), 0x00], [.. JpegBytes(0xC0), .. JpegBytes(0xE1)]];

        Assert.All(files, file =>
        {
            var exception = Record.Exception(() => ReadSizeAndRejectMetadata(file));

            Assert.NotNull(exception);
            Assert.Contains("after the first scan", exception.Message, StringComparison.Ordinal);
        });
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/nl")]
    [InlineData("/hello")]
    [InlineData("/a/b/c")]
    [MemberData(nameof(AppPaths))]
    [MemberData(nameof(DutchAppPaths))]
    [MemberData(nameof(StoryPaths))]
    [MemberData(nameof(DutchStoryPaths))]
    public async Task Pages_HoldNoEmailAddressButTheContactOne(string path)
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync(path, allowNotFound: true));

        var addresses = Regex.Matches(html, "[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}")
            .Select(match => match.Value)
            .Distinct()
            .ToList();

        Assert.All(addresses, address => Assert.Equal(Profile.Email, address));
        Assert.Equal(path is "/" or "/nl", addresses.Count > 0);
    }

    // Every page but the home page, the app pages and the hardware page loads one script of the
    // site's own, menu.js (the list of the bar, and Escape on a term), and nothing inline.
    [Theory]
    [InlineData("/hello")]
    [InlineData("/not-found")]
    [InlineData("/a/b/c")]
    [InlineData("/Error")]
    [InlineData("/nl/gone")]
    [MemberData(nameof(StoryPaths))]
    [MemberData(nameof(DutchStoryPaths))]
    public async Task Pages_LoadOnlyTheMenuScript(string path)
    {
        var html = await GetHtmlAsync(path, allowNotFound: true);

        var scripts = Regex.Matches(html, "<script[^>]*>", RegexOptions.IgnoreCase).Cast<Match>().ToList();
        var script = Assert.Single(scripts);
        Assert.Matches(@"^<script type=""module"" src=""/menu(\.[a-z0-9]+)?\.js"">$", script.Value);
        Assert.DoesNotContain("<style", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(" style=", html, StringComparison.OrdinalIgnoreCase);
    }

    // The pages with popups, the app pages and the hardware page, load two scripts of the site's
    // own, pictures.js for the arrow keys, a swipe and the arrow buttons in the popups, and menu.js
    // for the list of the bar and Escape on a term, and nothing inline. Every spelling that shows
    // the page loads them.
    [Theory]
    [MemberData(nameof(AppPathSpellings))]
    [InlineData("/hardware")]
    [InlineData("/Hardware/")]
    [InlineData("/nl/hardware")]
    public async Task PagesWithPictures_LoadOnlyTheirOwnScripts(string path)
    {
        var html = await GetHtmlAsync(path);

        var scripts = Regex.Matches(html, "<script[^>]*>", RegexOptions.IgnoreCase).Select(match => match.Value).ToList();
        Assert.Equal(2, scripts.Count);
        Assert.Contains(scripts, script => Regex.IsMatch(script, @"^<script type=""module"" src=""/pictures(\.[a-z0-9]+)?\.js"">$"));
        Assert.Contains(scripts, script => Regex.IsMatch(script, @"^<script type=""module"" src=""/menu(\.[a-z0-9]+)?\.js"">$"));
        Assert.DoesNotContain("<style", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(" style=", html, StringComparison.OrdinalIgnoreCase);
    }

    // The home page loads two scripts of the site's own, the nerd version and menu.js, and nothing inline.
    [Theory]
    [InlineData("/")]
    [InlineData("/nl")]
    public async Task Home_LoadsOnlyItsOwnScripts(string path)
    {
        var html = await GetHtmlAsync(path);

        var scripts = Regex.Matches(html, "<script[^>]*>", RegexOptions.IgnoreCase).Select(match => match.Value).ToList();
        Assert.Equal(2, scripts.Count);
        Assert.Contains(scripts, script => Regex.IsMatch(script, @"^<script type=""module"" src=""/nerd(\.[a-z0-9]+)?\.js"">$"));
        Assert.Contains(scripts, script => Regex.IsMatch(script, @"^<script type=""module"" src=""/menu(\.[a-z0-9]+)?\.js"">$"));
        Assert.DoesNotContain("<style", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(" style=", html, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("/", "Whatever you do, don't tap me")]
    [InlineData("/nl", "Wat je ook doet, klik niet hier!")]
    public async Task Home_TopBarHasTheNerdVersionTriggers(string path, string hint)
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync(path));

        Assert.Matches("<a class=\"top\" href=\"#\" aria-label=\"[^\"]+\">\\s*<img class=\"brand\"", html);
        Assert.Contains($"<h1><a class=\"top\" href=\"#\">{Profile.Name}</a></h1>", html, StringComparison.Ordinal);
        Assert.Contains(hint, html, StringComparison.Ordinal);
    }

    // The first two taps change some words of the page. A text that is edited here but not in the
    // script would quietly keep its own words. Each language has its own phrases.
    [Theory]
    [InlineData("/", "swapsEnglish")]
    [InlineData("/nl", "swapsDutch")]
    public async Task Home_HasEveryPhraseThatATapChanges(string path, string table)
    {
        var html = await GetHtmlAsync(path);
        var script = await factory.CreateClient().GetStringAsync(new Uri("/nerd.js", UriKind.Relative), Token);

        var block = Regex.Match(script, $"const {table} = \\[(?<swaps>.*?)\\];", RegexOptions.Singleline);
        Assert.True(block.Success, $"nerd.js holds the table {table}.");
        var swaps = Regex.Matches(block.Groups["swaps"].Value, "where: '\\.(?<class>[a-z]+)[^']*', real: (?<quote>['\"])(?<real>.+?)\\k<quote>");

        Assert.NotEmpty(swaps);
        Assert.Equal(Regex.Count(block.Groups["swaps"].Value, "\\btap: \\d"), swaps.Count);
        Assert.All(swaps, swap =>
        {
            var blocks = Regex.Matches(html, $"<(?<tag>p|div) class=\"{swap.Groups["class"].Value}\">(?<text>.*?)</\\k<tag>>", RegexOptions.Singleline);
            // The script looks for the phrase in one piece of text, so no tag may split it.
            var texts = blocks.SelectMany(block => Regex.Split(block.Groups["text"].Value, "<[^>]*>")).Select(WebUtility.HtmlDecode);
            Assert.Contains(texts, text => text!.Contains(swap.Groups["real"].Value, StringComparison.Ordinal));
        });
    }

    // The nerd script finds its texts and cards by these class names, so each one must stay in the HTML.
    [Fact]
    public async Task Home_HasThePartsTheNerdScriptReads()
    {
        var html = await GetHtmlAsync("/");

        string[] parts =
        [
            "band", "home", "top", "brand", "role", "links", "water", "intro", "app", "timeline",
            "period", "at", "skills", "row", "body", "foot", "contact", "area", "panel",
            "nav", "menu", "repo", "words", "term",
        ];
        Assert.All(parts, part => Assert.Matches($"class=\"[^\"]*\\b{part}\\b[^\"]*\"", html));

        // The script clones a term's markup for its overlay, so a term holds a button and a tooltip.
        Assert.Matches("<span class=\"term\"><span role=\"button\"[^>]*>[^<]+</span><span role=\"tooltip\"[^>]*>[^<]+</span></span>", html);
    }

    // Only links to other sites open a new tab and say so; the mail address, the API description,
    // the language button and the links within the site do not. A link of another kind fails here
    // until it has a choice.
    [Theory]
    [InlineData("/", 9, 25)]
    [InlineData("/ai", 2, 13)]
    [InlineData("/ethos", 0, 13)]
    [InlineData("/hardware", 3, 13)]
    [InlineData("/hello", 0, 13)]
    [InlineData("/not-found", 0, 13)]
    [InlineData("/rsvp", 0, 13)]
    [InlineData("/networth", 1, 13)]
    [InlineData("/windowsinstallautomation", 1, 13)]
    [InlineData("/tnhealthportal", 2, 13)]
    [InlineData("/screendimmer", 1, 13)]
    [InlineData("/musikeys", 1, 13)]
    [InlineData("/undimoled", 0, 13)]
    [InlineData("/nl", 9, 25)]
    [InlineData("/nl/ai", 2, 13)]
    [InlineData("/nl/ethos", 0, 13)]
    [InlineData("/nl/hardware", 3, 13)]
    [InlineData("/nl/rsvp", 0, 13)]
    [InlineData("/nl/networth", 1, 13)]
    [InlineData("/nl/musikeys", 1, 13)]
    [InlineData("/nl/undimoled", 0, 13)]
    [InlineData("/nl/gone", 0, 13)]
    public async Task Links_ToOtherSites_OpenInANewTab(string path, int credits, int sameTab)
    {
        // Every page has the profile links in its footer, and RSipe in the list of the apps. The home
        // page has the profile links in the header and Contact too, plus RSipe's card, a GitHub icon
        // for each app and each selected work, and for a page with a repo the icon and the hidden
        // words link of its row. An app page has one GitHub button, and one more for its latest
        // release when it has one; a page with a repo has the button next to its title and the link
        // in its title. A project page's OpenAPI link stays in the same tab, like every link within
        // the site. The language button stays in the same tab too. On top of those come the links to
        // other sites in the page's texts.
        var language = Languages.OfPath(path);
        var appPaths = AppPages.For(language).All.Select(app => Languages.PathIn(language, app.Path)).ToList();
        var storyPaths = HowIWork.For(language).All.Select(page => Languages.PathIn(language, page.Path)).ToList();
        var hardwarePath = Languages.PathIn(language, HardwareStory.Path);
        var home = Languages.PathIn(language, "/");
        var app = AppPages.For(language).All.FirstOrDefault(page => Languages.PathIn(language, page.Path) == path);
        var story = HowIWork.For(language).All.FirstOrDefault(page => Languages.PathIn(language, page.Path) == path);

        var newTab = Profile.Links.Count + 1 + (path is "/" or "/nl" ? (2 * Profile.Links.Count) + 1 + Profile.Apps.Count + Profile.SelectedWork.Count + 2 * HowIWork.For(language).All.Count(page => page.Repo is not null) : app is not null ? 1 + (app.Release is not null ? 1 : 0) : story?.Repo is not null ? 2 : 0);

        var html = await GetHtmlAsync(path, allowNotFound: true);

        var links = Regex.Matches(html, "<a\\s[^>]*>").Select(match => match.Value).ToList();
        var opened = new List<string>();
        var kept = new List<string>();
        foreach (var link in links)
        {
            var href = Regex.Match(link, "\\shref=\"(?<href>[^\"]*)\"").Groups["href"].Value;
            if (href.StartsWith("https://", StringComparison.Ordinal))
            {
                Assert.Contains(" target=\"_blank\"", link, StringComparison.Ordinal);
                Assert.Contains(" rel=\"noopener noreferrer\"", link, StringComparison.Ordinal);
                Assert.Contains(" aria-describedby=\"new-tab\"", link, StringComparison.Ordinal);
                opened.Add(link);
            }
            else
            {
                Assert.True(href is "#" or "#content" || href == home || appPaths.Contains(href) || storyPaths.Contains(href) || href == hardwarePath || href.StartsWith("mailto:", StringComparison.Ordinal) || href.StartsWith("/openapi/", StringComparison.Ordinal) || link.Contains("class=\"language\"", StringComparison.Ordinal), $"Choose whether this link opens a new tab: {link}");
                Assert.DoesNotContain(" target=", link, StringComparison.Ordinal);
                Assert.DoesNotContain(" aria-describedby=", link, StringComparison.Ordinal);
                kept.Add(link);
            }
        }

        Assert.Equal((newTab + credits, sameTab), (opened.Count, kept.Count));
        Assert.Single(Regex.Matches(html, "<p id=\"new-tab\" hidden(=\"\")?>(Opens in a new tab|Opent in een nieuw tabblad)</p>"));
    }

    // Every page has one footer with the name and the GitHub and LinkedIn buttons.
    [Theory]
    [InlineData("/")]
    [InlineData("/nl")]
    [InlineData("/hello")]
    [InlineData("/not-found")]
    [InlineData("/a/b/c")]
    [MemberData(nameof(AppPaths))]
    [MemberData(nameof(DutchAppPaths))]
    [MemberData(nameof(StoryPaths))]
    [MemberData(nameof(DutchStoryPaths))]
    public async Task Pages_EndInOneFooterWithNameAndButtons(string path)
    {
        var html = WebUtility.HtmlDecode(await GetHtmlAsync(path, allowNotFound: true));

        var footer = Assert.Single(Regex.Matches(html, "<footer class=\"end\">.*?</footer>", RegexOptions.Singleline));
        Assert.Contains($"<p>© {Profile.Name}</p>", footer.Value, StringComparison.Ordinal);
        Assert.Equal(Profile.Links.Count, Regex.Matches(footer.Value, "<li><a ").Count);
        foreach (var link in Profile.Links)
        {
            Assert.Contains($"href=\"{link.Url}\" target=\"_blank\" rel=\"noopener noreferrer\" aria-describedby=\"new-tab\"", footer.Value, StringComparison.Ordinal);
        }
    }

    // GitHub's own mark stands on every link to GitHub, except the words of a title that link to a
    // repo (class "credit") and the hidden words link the nerd version reads (class "words"): those
    // keep the orange line of the links in the texts, and the button next to them has the mark.
    [Theory]
    [InlineData("/")]
    [InlineData("/nl")]
    [InlineData("/hello")]
    [InlineData("/not-found")]
    [InlineData("/a/b/c")]
    [MemberData(nameof(AppPaths))]
    [MemberData(nameof(DutchAppPaths))]
    [MemberData(nameof(StoryPaths))]
    [MemberData(nameof(DutchStoryPaths))]
    public async Task Pages_ShowGitHubMarkOnEveryGitHubLink(string path)
    {
        var html = await GetHtmlAsync(path, allowNotFound: true);

        var gitHubLinks = Regex.Matches(html, "<a [^>]*href=\"https://github\\.com/RMWMStevens[^\"]*\"[^>]*>.*?</a>", RegexOptions.Singleline)
            .Where(match => !match.Value.Contains("class=\"credit\"", StringComparison.Ordinal) && !match.Value.Contains("class=\"words\"", StringComparison.Ordinal))
            .ToList();
        Assert.NotEmpty(gitHubLinks);
        Assert.All(gitHubLinks, link => Assert.Contains("M10.226", link.Value, StringComparison.Ordinal));
    }

    // Every address of a file on a page starts at the root, so it also works on /a/b/c.
    [Theory]
    [InlineData("/", new[] { "image/jpeg", "image/svg+xml", "text/css", "text/javascript" })]
    [InlineData("/nl", new[] { "image/jpeg", "image/svg+xml", "text/css", "text/javascript" })]
    [InlineData("/a/b/c", new[] { "image/svg+xml", "text/css", "text/javascript" })]
    [InlineData("/rsvp", new[] { "image/svg+xml", "image/webp", "text/css", "text/javascript" })]
    [InlineData("/nl/rsvp", new[] { "image/svg+xml", "image/webp", "text/css", "text/javascript" })]
    [InlineData("/networth", new[] { "image/svg+xml", "image/webp", "text/css", "text/javascript" })]
    [InlineData("/nl/networth", new[] { "image/svg+xml", "image/webp", "text/css", "text/javascript" })]
    [InlineData("/windowsinstallautomation", new[] { "image/svg+xml", "image/webp", "text/css", "text/javascript" })]
    [InlineData("/tnhealthportal", new[] { "image/svg+xml", "image/webp", "text/css", "text/javascript" })]
    [InlineData("/screendimmer", new[] { "image/svg+xml", "text/css", "text/javascript" })]
    [InlineData("/musikeys", new[] { "image/svg+xml", "image/webp", "text/css", "text/javascript" })]
    [InlineData("/nl/musikeys", new[] { "image/svg+xml", "image/webp", "text/css", "text/javascript" })]
    [InlineData("/undimoled", new[] { "image/svg+xml", "text/css", "text/javascript" })]
    [InlineData("/nl/undimoled", new[] { "image/svg+xml", "text/css", "text/javascript" })]
    [InlineData("/ai", new[] { "image/svg+xml", "text/css", "text/javascript" })]
    [InlineData("/ethos", new[] { "image/svg+xml", "text/css", "text/javascript" })]
    [InlineData("/nl/ethos", new[] { "image/svg+xml", "text/css", "text/javascript" })]
    [InlineData("/hardware", new[] { "image/svg+xml", "image/webp", "text/css", "text/javascript" })]
    [InlineData("/nl/hardware", new[] { "image/svg+xml", "image/webp", "text/css", "text/javascript" })]
    public async Task Pages_LinkOnlyFilesThatAreServed(string path, string[] expectedTypes)
    {
        var html = await GetHtmlAsync(path, allowNotFound: true);
        var client = factory.CreateClient();

        var files = Regex.Matches(html, "(?:src|href)=\"(?<file>[^\"]+\\.(?:css|svg|jpg|js|webp))\"")
            .Select(match => match.Groups["file"].Value)
            .Distinct()
            .ToList();

        Assert.All(files, file => Assert.StartsWith("/", file, StringComparison.Ordinal));
        var types = new List<string?>();
        foreach (var file in files)
        {
            var response = await client.GetAsync(new Uri(file, UriKind.Relative), Token);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            types.Add(response.Content.Headers.ContentType?.MediaType);
        }

        Assert.Equal(expectedTypes, types.Distinct().Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("/chakra-petch-600.woff2")]
    [InlineData("/caveat-400-hints.woff2")]
    public async Task Font_OfTheStyleSheet_IsServed(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("font/woff2", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Example_OfEveryProject_AnswersAsShown()
    {
        var client = factory.CreateClient();
        var examples = Registry.Projects.Where(project => project.Example is not null).ToList();
        Assert.NotEmpty(examples);

        foreach (var project in examples)
        {
            var response = await client.GetAsync(new Uri(project.ApiPath + project.Example!.Path, UriKind.Relative), Token);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var actual = await response.Content.ReadFromJsonAsync<JsonElement>(Token);
            var shown = JsonSerializer.Deserialize<JsonElement>(project.Example.Response);
            Assert.True(JsonElement.DeepEquals(shown, actual), $"Example of '{project.Slug}' answers {actual}");

            var page = WebUtility.HtmlDecode(await GetHtmlAsync($"/{project.Slug}"));
            Assert.Contains($"{project.ApiPath}{project.Example.Path}\"", page, StringComparison.Ordinal);
            Assert.Contains(project.Example.Response, page, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Example_IsSetForExactlyTheProjectsWithAPublicEndpoint()
    {
        using var client = factory.CreateClient();
        var publicRoutes = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .Select(endpoint => endpoint.RoutePattern.RawText ?? string.Empty)
            .ToList();

        Assert.All(Registry.Projects, project => Assert.True(
            publicRoutes.Any(route => route == project.ApiPath || route.StartsWith(project.ApiPath + "/", StringComparison.Ordinal)) == project.Example is not null,
            $"Project '{project.Slug}' needs ProjectInfo.Example exactly when it has a public endpoint."));
    }

    [Fact]
    public async Task ProjectPage_WithoutExample_HasNoTryIt()
    {
        var quiet = new TestProject("quiet", api => api.MapGet("/ping", () => "pong"));
        await using var withQuiet = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(
            services => services.AddSingleton(new ProjectRegistry([new HelloProject(), quiet]))));

        var response = await withQuiet.CreateClient().GetAsync(new Uri("/quiet", UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain("Try it", await response.Content.ReadAsStringAsync(Token), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/does-not-exist", "Not found")]
    [InlineData("/a/b/c", "Not found")]
    [InlineData("/favicon.ico", "Not found")]
    [InlineData("/openapi", "Not found")]
    [InlineData("/openapi/", "Not found")]
    [InlineData("/nl/gone", "Niet gevonden")]
    [InlineData("/nl/a/b", "Niet gevonden")]
    [InlineData("/nl/x.png", "Niet gevonden")]
    [InlineData("/nl/hello", "Niet gevonden")]
    [InlineData("/nl/api", "Niet gevonden")]
    [InlineData("/nl/principles", "Niet gevonden")]
    [InlineData("/principes", "Not found")]
    [InlineData("/nl/hardware/history", "Niet gevonden")]
    [InlineData("/hardware/geschiedenis", "Not found")]
    public async Task UnknownPage_ReturnsHtmlNotFound(string path, string title)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains(title, await response.Content.ReadAsStringAsync(Token), StringComparison.Ordinal);
    }

    // The address decides the language, never the browser: / stays English with a Dutch
    // Accept-Language, and /nl is Dutch. /nl/principles and /principes do not exist.
    [Theory]
    [InlineData("/", "en")]
    [InlineData("/ai", "en")]
    [InlineData("/ethos", "en")]
    [InlineData("/rsvp", "en")]
    [InlineData("/musikeys", "en")]
    [InlineData("/undimoled", "en")]
    [InlineData("/nl/undimoled", "nl")]
    [InlineData("/hello", "en")]
    [InlineData("/nl", "nl")]
    [InlineData("/nl/ai", "nl")]
    [InlineData("/nl/ethos", "nl")]
    [InlineData("/nl/rsvp", "nl")]
    [InlineData("/nl/musikeys", "nl")]
    [InlineData("/nl/gone", "nl")]
    [InlineData("/hardware", "en")]
    [InlineData("/nl/hardware", "nl")]
    public async Task Pages_AnswerInTheLanguageOfTheirAddress(string path, string code)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("Accept-Language", "nl-NL,nl;q=0.9,en;q=0.8");

        var response = await factory.CreateClient().SendAsync(request, Token);
        var html = await response.Content.ReadAsStringAsync(Token);

        Assert.Contains($"<html lang=\"{code}\">", html, StringComparison.Ordinal);
    }

    // Every page with two versions lists both addresses for search engines, with the English one
    // as the default; the API pages and the error pages list none.
    [Theory]
    [InlineData("/", "https://roelstevens.dev/", "https://roelstevens.dev/nl")]
    [InlineData("/nl", "https://roelstevens.dev/", "https://roelstevens.dev/nl")]
    [InlineData("/ai", "https://roelstevens.dev/ai", "https://roelstevens.dev/nl/ai")]
    [InlineData("/nl/ai", "https://roelstevens.dev/ai", "https://roelstevens.dev/nl/ai")]
    [InlineData("/ethos", "https://roelstevens.dev/ethos", "https://roelstevens.dev/nl/ethos")]
    [InlineData("/nl/ethos", "https://roelstevens.dev/ethos", "https://roelstevens.dev/nl/ethos")]
    [InlineData("/rsvp", "https://roelstevens.dev/rsvp", "https://roelstevens.dev/nl/rsvp")]
    [InlineData("/nl/rsvp", "https://roelstevens.dev/rsvp", "https://roelstevens.dev/nl/rsvp")]
    [InlineData("/musikeys", "https://roelstevens.dev/musikeys", "https://roelstevens.dev/nl/musikeys")]
    [InlineData("/nl/musikeys", "https://roelstevens.dev/musikeys", "https://roelstevens.dev/nl/musikeys")]
    [InlineData("/undimoled", "https://roelstevens.dev/undimoled", "https://roelstevens.dev/nl/undimoled")]
    [InlineData("/nl/undimoled", "https://roelstevens.dev/undimoled", "https://roelstevens.dev/nl/undimoled")]
    [InlineData("/hardware", "https://roelstevens.dev/hardware", "https://roelstevens.dev/nl/hardware")]
    [InlineData("/nl/hardware", "https://roelstevens.dev/hardware", "https://roelstevens.dev/nl/hardware")]
    public async Task Pages_ListBothLanguagesForSearchEngines(string path, string english, string dutch)
    {
        var html = await GetHtmlAsync(path);

        Assert.Contains($"<link rel=\"alternate\" hreflang=\"en\" href=\"{english}\" />", html, StringComparison.Ordinal);
        Assert.Contains($"<link rel=\"alternate\" hreflang=\"nl\" href=\"{dutch}\" />", html, StringComparison.Ordinal);
        Assert.Contains($"<link rel=\"alternate\" hreflang=\"x-default\" href=\"{english}\" />", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/hello")]
    [InlineData("/not-found")]
    [InlineData("/Error")]
    [InlineData("/nl/gone")]
    public async Task PagesWithoutTwoVersions_ListNoAlternate(string path)
    {
        var html = await GetHtmlAsync(path, allowNotFound: true);

        Assert.DoesNotContain("rel=\"alternate\"", html, StringComparison.Ordinal);
    }

    // On a Dutch page every link within the site stays Dutch, except the language button.
    [Theory]
    [InlineData("/nl")]
    [InlineData("/nl/ai")]
    [InlineData("/nl/ethos")]
    [InlineData("/nl/rsvp")]
    [InlineData("/nl/networth")]
    [InlineData("/nl/windowsinstallautomation")]
    [InlineData("/nl/tnhealthportal")]
    [InlineData("/nl/screendimmer")]
    [InlineData("/nl/musikeys")]
    [InlineData("/nl/undimoled")]
    [InlineData("/nl/gone")]
    [InlineData("/nl/hardware")]
    public async Task DutchPages_KeepTheirLinksDutch(string path)
    {
        var html = await GetHtmlAsync(path, allowNotFound: true);

        var links = Regex.Matches(html, "<a\\s[^>]*href=\"/(?<href>[^\"]*)\"[^>]*>").Cast<Match>()
            .Where(match => !match.Value.Contains("class=\"language\"", StringComparison.Ordinal));
        Assert.NotEmpty(links);
        Assert.All(links, link => Assert.Matches("^nl([/#]|$)", link.Groups["href"].Value));
    }

    // One text per Dutch page, from the Dutch content, so a page cannot quietly stay English.
    [Theory]
    [InlineData("/nl", "Naar de inhoud")]
    [InlineData("/nl/ai", "Hoe ik bouw met (RS.)AI")]
    [InlineData("/nl/ethos", "Ethos: Geen reclame, geen kleine lettertjes")]
    [InlineData("/nl/hardware", "Wat ik nu gebruik")]
    [InlineData("/nl/rsvp", "Waarom ik het gemaakt heb")]
    [InlineData("/nl/networth", "De mensen en bedragen op deze afbeeldingen zijn verzonnen.")]
    [InlineData("/nl/windowsinstallautomation", "Eén regel in PowerShell")]
    [InlineData("/nl/tnhealthportal", "Waarom we het gemaakt hebben")]
    [InlineData("/nl/screendimmer", "Uitpakken en starten")]
    [InlineData("/nl/musikeys", "De APK op GitHub")]
    [InlineData("/nl/undimoled", "Eén .exe op GitHub, zonder installatie")]
    [InlineData("/nl/gone", "Deze pagina bestaat niet.")]
    public async Task DutchPages_ShowTheirOwnTexts(string path, string text)
    {
        var html = WebUtility.HtmlDecode(PageText.Unmarked(await GetHtmlAsync(path, allowNotFound: true)));

        Assert.Contains(text, html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/hello/api/nope")]
    [InlineData("/hello/api/greetings/english")]
    [InlineData("/nope/api")]
    [InlineData("/nope/api/anything")]
    public async Task UnknownApiRoute_ReturnsProblemNotFound(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task ProjectPage_ForEveryProject_ShowsTheProject()
    {
        foreach (var project in Registry.Projects)
        {
            var html = await GetHtmlAsync($"/{project.Slug}");

            Assert.Contains(project.Name, html, StringComparison.Ordinal);
            Assert.Contains(project.ApiPath, html, StringComparison.Ordinal);
            Assert.Contains($"/openapi/{project.Slug}.json", html, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task OpenApiDocument_ForEveryProject_OnlyDescribesThatProject()
    {
        var client = factory.CreateClient();
        foreach (var project in Registry.Projects)
        {
            var response = await client.GetAsync(new Uri($"/openapi/{project.Slug}.json", UriKind.Relative), Token);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var document = await response.Content.ReadFromJsonAsync<JsonElement>(Token);
            Assert.Equal(project.Name, document.GetProperty("info").GetProperty("title").GetString());

            var paths = document.GetProperty("paths").EnumerateObject().Select(path => path.Name).ToList();
            Assert.All(paths, path => Assert.StartsWith(project.ApiPath + "/", path + "/", StringComparison.Ordinal));
        }
    }

    [Fact]
    public async Task ProjectPage_ForHello_ListsEndpointsWithAccess()
    {
        var html = await GetHtmlAsync("/hello");

        Assert.Contains("/hello/api/greetings/{language}", html, StringComparison.Ordinal);
        Assert.Contains("/hello/api/whoami", html, StringComparison.Ordinal);
        Assert.Contains("Public", html, StringComparison.Ordinal);
        Assert.Contains("API key", html, StringComparison.Ordinal);
    }

    // The OpenAPI address is a button in its tile: the link stays in the same tab and carries the
    // arrow that points right, like the links to a page of the site.
    [Fact]
    public async Task ProjectPage_OpenApiLink_HasTheArrowOfALinkWithinTheSite()
    {
        var html = await GetHtmlAsync("/hello");

        var link = Regex.Match(html, "<dd><a href=\"/openapi/hello\\.json\"[^>]*>.*?</a>", RegexOptions.Singleline);
        Assert.True(link.Success, "The OpenAPI address is a link in its tile.");
        Assert.Contains("M4 12h16M13 5l7 7-7 7", link.Value, StringComparison.Ordinal);
        Assert.DoesNotContain(" target=", link.Value, StringComparison.Ordinal);
        Assert.DoesNotContain(" aria-describedby=", link.Value, StringComparison.Ordinal);
    }

    // The request ID stands in a tile of its own, with its label above it, not in a loose line.
    [Fact]
    public async Task ErrorPage_RequestIdStandsInATile()
    {
        var html = await GetHtmlAsync("/Error");

        Assert.Matches("<dl class=\"panel facts one\">\\s*<div>\\s*<dt>Request ID</dt>\\s*<dd><code>[^<]+</code></dd>\\s*</div>\\s*</dl>", html);
        Assert.DoesNotContain("Request ID:", html, StringComparison.Ordinal);
    }

    // Reads the dimensions from the SOF marker and checks that the file holds nothing extra.
    // A metadata block (APP1 to APP15, or a comment) fails the test: a phone photo can hold
    // the place where it was taken. APP0 (JFIF) is allowed.
    private static (int Width, int Height) ReadSizeAndRejectMetadata(byte[] bytes)
    {
        Assert.Equal(0xFF, bytes[0]);
        Assert.Equal(0xD8, bytes[1]);
        var width = 0;
        var height = 0;
        var i = 2;
        for (; bytes[i + 1] != 0xDA; i += 2 + ((bytes[i + 2] << 8) | bytes[i + 3]))
        {
            Assert.Equal(0xFF, bytes[i]);
            var marker = bytes[i + 1];
            if (marker is (>= 0xE1 and <= 0xEF) or 0xFE)
            {
                Assert.Fail($"photo.jpg holds a metadata block (marker 0x{marker:X2}).");
            }

            if (marker is >= 0xC0 and <= 0xC3)
            {
                width = (bytes[i + 7] << 8) | bytes[i + 8];
                height = (bytes[i + 5] << 8) | bytes[i + 6];
            }
        }

        // The photo is a baseline JPEG, with one scan that runs to the end marker, the last two
        // bytes. Inside the scan FF 00 and FF D0 to D7 are data: any other marker is not allowed.
        for (i += 2; i < bytes.Length - 2; i++)
        {
            Assert.False(
                bytes[i] == 0xFF && bytes[i + 1] is not (0x00 or (>= 0xD0 and <= 0xD7)),
                "photo.jpg holds something after the first scan of its image data.");
        }

        Assert.Equal<byte>([0xFF, 0xD9], bytes[^2..]);
        Assert.True(width > 0, "photo.jpg has no SOF marker.");
        return (width, height);
    }

    // A minimal JPEG: SOI, one segment per marker (0xC0 becomes a SOF0 of 336x336), then SOS and EOI.
    private static byte[] JpegBytes(params byte[] markers)
    {
        var bytes = new List<byte> { 0xFF, 0xD8 };
        foreach (var marker in markers)
        {
            if (marker == 0xC0)
            {
                bytes.AddRange([0xFF, 0xC0, 0x00, 0x11, 0x08, 0x01, 0x50, 0x01, 0x50, 0x03, 0x01, 0x11, 0x00, 0x02, 0x11, 0x00, 0x03, 0x11, 0x00]);
            }
            else
            {
                bytes.AddRange([0xFF, marker, 0x00, 0x02]);
            }
        }

        bytes.AddRange([0xFF, 0xDA, 0x00, 0x02, 0xFF, 0xD9]);
        return bytes.ToArray();
    }

    private async Task<string> GetHtmlAsync(string path, bool allowNotFound = false)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);
        if (!allowNotFound)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        return await response.Content.ReadAsStringAsync(Token);
    }
}
