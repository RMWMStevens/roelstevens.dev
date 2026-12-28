using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using RoelStevens.Web.Content;

namespace RoelStevens.Web.Components.Shared;

/// <summary>
/// A text with its links, terms and emphasis. A class and not a Razor file, so no space of the file's
/// own comes between the pieces.
/// </summary>
public sealed class LinkedText : ComponentBase
{
    [CascadingParameter]
    private Language Language { get; set; }

    [Parameter, EditorRequired]
    public string Text { get; set; } = string.Empty;

    /// <summary>False in a card or row, which is one link itself: a link or term in its text shows as its words.</summary>
    [Parameter]
    public bool Links { get; set; } = true;

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        foreach (var part in TextMarkup.Parse(Text))
        {
            if (part.Emphasis)
            {
                builder.OpenElement(0, "em");
                builder.AddContent(1, part.Text);
                builder.CloseElement();
            }
            else if (part.Link is { } link && Links)
            {
                builder.OpenElement(2, "a");
                builder.AddAttribute(3, "class", "credit");
                if (link.StartsWith('/'))
                {
                    builder.AddAttribute(4, "href", Languages.PathIn(Language, link));
                }
                else
                {
                    builder.AddAttribute(5, "href", link);
                    builder.AddAttribute(6, "target", "_blank");
                    builder.AddAttribute(7, "rel", "noopener noreferrer");
                    builder.AddAttribute(8, "aria-describedby", "new-tab");
                }

                builder.AddContent(9, part.Text);
                builder.CloseElement();
            }
            else if (part.Meaning is { } meaning && Links)
            {
                // A button takes the focus by keyboard and by tap, so the style sheet alone shows the explanation.
                var id = "term-" + string.Concat(part.Text.Where(char.IsAsciiLetterOrDigit));
                builder.OpenElement(10, "span");
                builder.AddAttribute(11, "class", "term");
                builder.OpenElement(12, "button");
                builder.AddAttribute(13, "type", "button");
                builder.AddAttribute(14, "aria-describedby", id);
                builder.AddContent(15, part.Text);
                builder.CloseElement();
                builder.OpenElement(16, "span");
                builder.AddAttribute(17, "role", "tooltip");
                builder.AddAttribute(18, "id", id);
                builder.AddContent(19, meaning);
                builder.CloseElement();
                builder.CloseElement();
            }
            else
            {
                builder.AddContent(20, part.Text);
            }
        }
    }
}
