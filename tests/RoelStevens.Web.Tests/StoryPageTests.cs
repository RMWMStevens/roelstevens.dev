using System.Globalization;
using System.Text.RegularExpressions;
using RoelStevens.Web.Content;
using RoelStevens.Web.Tests.Support;

namespace RoelStevens.Web.Tests;

public sealed class StoryPageTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task AiPage_ShowsEveryTextInOrder()
    {
        await AssertInOrderAsync(
            HowIWork.Ai,
            HowIWork.Ai.Path,
            [.. HowIWork.AiFacts.SelectMany(fact => new[] { fact.Title, fact.Text }), HowIWork.AiStepsHeading, .. HowIWork.AiSteps.SelectMany(step => new[] { step.Who, step.Title, step.Text })]);
    }

    [Fact]
    public async Task EthosPage_ShowsEveryTextInOrder()
    {
        await AssertInOrderAsync(
            HowIWork.Ethos,
            HowIWork.Ethos.Path,
            [HowIWork.NeverHeading, .. HowIWork.Never.SelectMany(never => new[] { never.Title, never.Text }), HowIWork.NeverNote]);
    }

    [Fact]
    public async Task DutchAiPage_ShowsEveryTextInOrder()
    {
        var dutch = HowIWork.For(Language.Dutch);
        await AssertInOrderAsync(
            dutch.Ai,
            Languages.PathIn(Language.Dutch, dutch.Ai.Path),
            [.. dutch.AiFacts.SelectMany(fact => new[] { fact.Title, fact.Text }), dutch.AiStepsHeading, .. dutch.AiSteps.SelectMany(step => new[] { step.Who, step.Title, step.Text })]);
    }

    [Fact]
    public async Task DutchEthosPage_ShowsEveryTextInOrder()
    {
        var dutch = HowIWork.For(Language.Dutch);
        await AssertInOrderAsync(
            dutch.Ethos,
            Languages.PathIn(Language.Dutch, dutch.Ethos.Path),
            [dutch.NeverHeading, .. dutch.Never.SelectMany(never => new[] { never.Title, never.Text }), dutch.NeverNote]);
    }

    [Theory]
    [InlineData("/ai", "How I build with (RS.)AI", "RSipe, RSVP, NetWorth and this site are built with two AI coding tools: Claude Code from Anthropic and Vibe from Mistral.")]
    [InlineData("/ethos", "Ethos: No ads, no catch", "I hate ads.")]
    [InlineData("/nl/ai", "Hoe ik bouw met (RS.)AI", "RSipe, RSVP, NetWorth en deze site zijn gebouwd met twee AI-tools: Claude Code van Anthropic en Vibe van Mistral.")]
    [InlineData("/nl/ethos", "Ethos: Geen reclame, geen kleine lettertjes", "Ik haat reclame.")]
    public async Task Page_HasItsOwnTitleAndDescription(string path, string title, string description)
    {
        var html = await GetHtmlAsync(path);

        Assert.Contains($"<title>{title} · {Profile.Name}</title>", html, StringComparison.Ordinal);
        var meta = Assert.Single(Regex.Matches(html, "<meta name=\"description\" content=\"(?<text>[^\"]*)\""));
        Assert.Equal(description, meta.Groups["text"].Value);
    }

    // The title bar of the AI page: the GitHub button of an app page opens the repo, and the words
    // (RS.)AI in the title are a link to it, with the orange line of the links in the texts. The
    // address of the mark in the title and of the repo agree.
    [Theory]
    [InlineData("/ai", Language.English)]
    [InlineData("/nl/ai", Language.Dutch)]
    public async Task AiPage_LinksItsTitleAndButtonToTheRepo(string path, Language language)
    {
        var page = HowIWork.For(language).Ai;
        var repo = page.Repo!;
        var words = TextMarkup.Parse(page.Title).First(part => part.Link is not null);
        Assert.Equal(repo.Url, words.Link);
        var html = await GetHtmlAsync(path);

        var title = Regex.Match(html, "<h1>(?<title>.*?)</h1>", RegexOptions.Singleline);
        Assert.True(title.Success, "The page has a title.");
        Assert.Contains($"<a class=\"credit\" href=\"{repo.Url}\" target=\"_blank\" rel=\"noopener noreferrer\" aria-describedby=\"new-tab\">{words.Text}</a>", title.Groups["title"].Value, StringComparison.Ordinal);
        Assert.Contains(TextMarkup.Plain(page.Title), PageText.Unmarked(title.Value), StringComparison.Ordinal);

        var buttons = Regex.Match(html, "<div class=\"title\">.*?<ul class=\"links\">(?<links>.*?)</ul>", RegexOptions.Singleline);
        Assert.True(buttons.Success, "The title has the button list.");
        Assert.Contains($"<a href=\"{repo.Url}\" target=\"_blank\" rel=\"noopener noreferrer\" aria-describedby=\"new-tab\">", buttons.Groups["links"].Value, StringComparison.Ordinal);
        Assert.Contains("M10.226", buttons.Groups["links"].Value, StringComparison.Ordinal);
        Assert.Contains($"<span class=\"label\">{Texts.For(language).GitHubLabel}</span>", buttons.Groups["links"].Value, StringComparison.Ordinal);
    }

    // What the page says about merging by itself is never read without what it is like at work.
    [Fact]
    public async Task AiPage_SaysRightAfterTheStepsThatItIsOnlyForHisOwnProjects()
    {
        var html = PageText.Unmarked(await GetHtmlAsync("/ai"));

        var headings = Regex.Matches(html, "<h2>(?<title>[^<]+)</h2>").Select(match => match.Groups["title"].Value).ToList();
        Assert.Equal("Only for my own projects", headings[headings.IndexOf(HowIWork.AiStepsHeading) + 1]);
        Assert.Contains("I only work this way on my hobby and personal projects, because when something goes wrong there, I'm the one who fixes it.", html, StringComparison.Ordinal);
        Assert.Contains("At work I do it the traditional way: nothing merges by itself, and every deploy is planned well, every time.", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DutchAiPage_SaysRightAfterTheStepsThatItIsOnlyForHisOwnProjects()
    {
        var html = await GetHtmlAsync("/nl/ai");
        var dutch = HowIWork.For(Language.Dutch);

        var headings = Regex.Matches(html, "<h2>(?<title>[^<]+)</h2>").Select(match => match.Groups["title"].Value).ToList();
        Assert.Equal("Alleen voor mijn eigen projecten", headings[headings.IndexOf(dutch.AiStepsHeading) + 1]);
        Assert.Contains("Zo werk ik alleen aan mijn hobby- en privéprojecten, want gaat daar iets mis, dan ben ik zelf degene die het mag oplossen.", html, StringComparison.Ordinal);
    }

    // A row to a page of this site: its icon, title and text, the arrow that points right, the same
    // tab. A page with a repo has the GitHub icon next to its row and the hidden words link the nerd
    // version draws as a link of its own; the other rows have neither.
    [Theory]
    [InlineData("/", "How I work")]
    [InlineData("/nl", "Hoe ik werk")]
    public async Task Home_HasARowToEveryPageAfterTheApps(string path, string heading)
    {
        var language = Languages.OfPath(path);
        var howIWork = HowIWork.For(language);
        var html = await GetHtmlAsync(path);

        var section = Regex.Match(html, $"<h2>{heading}</h2>(?<body>.*?)</section>", RegexOptions.Singleline);
        Assert.True(section.Success, $"The home page has a section {heading}.");
        var body = section.Groups["body"].Value;
        var rows = Regex.Matches(body, "<li[ >].*?</li>", RegexOptions.Singleline).Select(row => row.Value).ToList();

        Assert.Equal(howIWork.All.Count, rows.Count);
        Assert.All(howIWork.All.Zip(rows), pair =>
        {
            var (page, row) = pair;
            Assert.Contains($"<a class=\"row\" href=\"{Languages.PathIn(language, page.Path)}\">", row, StringComparison.Ordinal);
            Assert.Contains("<span class=\"glyph\">", row, StringComparison.Ordinal);
            Assert.Contains($"<strong>{TextMarkup.Plain(page.Title)}</strong>", row, StringComparison.Ordinal);
            Assert.Contains($"<span>{TextMarkup.Plain(page.Description)}</span>", PageText.Unmarked(row), StringComparison.Ordinal);
            Assert.Contains("M4 12h16M13 5l7 7-7 7", row, StringComparison.Ordinal);
            if (page.Repo is { } repo)
            {
                var onGitHub = string.Format(CultureInfo.InvariantCulture, Texts.For(language).OnGitHub, repo.Label);
                Assert.Contains($"<a class=\"repo\" href=\"{repo.Url}\" target=\"_blank\" rel=\"noopener noreferrer\" aria-describedby=\"new-tab\" aria-label=\"{onGitHub}\">", row, StringComparison.Ordinal);
                Assert.Contains($"<a class=\"words\" href=\"{repo.Url}\" target=\"_blank\" rel=\"noopener noreferrer\" aria-describedby=\"new-tab\" hidden", row, StringComparison.Ordinal);
            }
            else
            {
                Assert.DoesNotContain("class=\"repo\"", row, StringComparison.Ordinal);
                Assert.DoesNotContain(" target=", row, StringComparison.Ordinal);
            }
        });
        var apps = html.IndexOf("<h2>Apps & tools</h2>", StringComparison.Ordinal);
        Assert.InRange(apps, 0, section.Index - 1);
    }

    // The title, the two blocks at the top, the page's own middle part and then the lists.
    private async Task AssertInOrderAsync(StoryPage page, string path, string[] middle)
    {
        var html = PageText.Unmarked(await GetHtmlAsync(path));
        string[] texts =
        [
            page.Title,
            .. page.About.SelectMany(block => new[] { block.Title, block.Text }),
            .. middle,
            .. page.Groups.SelectMany(group => new[] { group.Title }.Concat(group.Items.SelectMany(item => new[] { item.Title, item.Text }))),
        ];

        var from = html.IndexOf("<h1>", StringComparison.Ordinal);
        Assert.True(from >= 0, "The page has no title.");
        foreach (var text in texts.Select(TextMarkup.Plain))
        {
            // Each text is the whole content of its element.
            var at = html.IndexOf($">{text}<", from, StringComparison.Ordinal);
            Assert.True(at >= 0, $"The page does not show, in this place: {text}");
            from = at + text.Length;
        }
    }

    private async Task<string> GetHtmlAsync(string path)
    {
        var response = await factory.CreateClient().GetAsync(new Uri(path, UriKind.Relative), Token);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(Token));
    }
}
