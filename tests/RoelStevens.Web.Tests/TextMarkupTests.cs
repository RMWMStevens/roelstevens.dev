using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using RoelStevens.Web.Components.Shared;
using RoelStevens.Web.Content;

namespace RoelStevens.Web.Tests;

// The links and the emphasis in the texts of the site, and how a page shows them.
public sealed class TextMarkupTests
{
    [Fact]
    public void Parse_TextWithoutMarks_IsOnePiece()
    {
        Assert.Equal([new TextPart("Small, quiet and fast (mostly).")], TextMarkup.Parse("Small, quiet and fast (mostly)."));
    }

    [Fact]
    public void Parse_TwoLinksAndEmphasis_KeepsEveryPieceInOrder()
    {
        var parts = TextMarkup.Parse("See [one](https://example.com/a) and [two](/ethos), *never* more.");

        Assert.Equal(
            [
                new TextPart("See "),
                new TextPart("one", "https://example.com/a"),
                new TextPart(" and "),
                new TextPart("two", "/ethos"),
                new TextPart(", "),
                new TextPart("never", Emphasis: true),
                new TextPart(" more."),
            ],
            parts);
        Assert.Equal("See one and two, never more.", TextMarkup.Plain("See [one](https://example.com/a) and [two](/ethos), *never* more."));
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("data:text/html,hello")]
    [InlineData("http://example.com/")]
    [InlineData("//example.com/")]
    [InlineData("/\\example.com/")]
    [InlineData("example.com")]
    public void Parse_LinkThatIsNeitherHttpsNorAPageOfTheSite_Throws(string address)
    {
        Assert.Throws<InvalidOperationException>(() => TextMarkup.Parse($"[words]({address})"));
    }

    [Theory]
    [InlineData(Language.English, "/ethos")]
    [InlineData(Language.Dutch, "/nl/ethos")]
    public async Task LinkedText_LinkToAPageOfTheSite_StaysInTheLanguageAndTheTab(Language language, string href)
    {
        var html = await RenderAsync("[my Ethos](/ethos)", language);

        Assert.Equal($"<a class=\"credit\" href=\"{href}\">my Ethos</a>", html);
    }

    [Fact]
    public async Task LinkedText_LinkToAnotherSite_OpensInANewTabAndSaysSo()
    {
        var html = await RenderAsync("[words](https://example.com/)");

        Assert.Equal("<a class=\"credit\" href=\"https://example.com/\" target=\"_blank\" rel=\"noopener noreferrer\" aria-describedby=\"new-tab\">words</a>", html);
    }

    [Fact]
    public async Task LinkedText_Emphasis_IsAnEmElement()
    {
        Assert.Equal("what will <em>never</em> bother you", await RenderAsync("what will *never* bother you"));
    }

    [Fact]
    public async Task LinkedText_HtmlInAText_ShowsAsText()
    {
        var html = await RenderAsync("<script>alert(1)</script> and [<b>](https://example.com/)");

        Assert.DoesNotContain("<script>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<b>", html, StringComparison.Ordinal);
        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", html, StringComparison.Ordinal);
    }

    // A card or row is one link itself, so a link in its text shows as its words.
    [Fact]
    public async Task LinkedText_WithoutLinks_ShowsTheWordsAndTheEmphasis()
    {
        var html = await RenderAsync("*All* of [this](https://example.com/).", links: false);

        Assert.Equal("<em>All</em> of this.", html);
    }

    private static async Task<string> RenderAsync(string text, Language language = Language.English, bool links = true)
    {
        await using var services = new ServiceCollection()
            .AddSingleton<ILoggerFactory, NullLoggerFactory>()
            .AddCascadingValue(_ => language)
            .BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
            {
                [nameof(LinkedText.Text)] = text,
                [nameof(LinkedText.Links)] = links,
            });
            return (await renderer.RenderComponentAsync<LinkedText>(parameters)).ToHtmlString();
        });
    }
}
