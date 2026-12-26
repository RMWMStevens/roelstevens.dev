namespace RoelStevens.Web.Content;

/// <summary>
/// The texts of the pages about how I work, and of their rows on the home page. Edit this file to
/// update them.
/// </summary>
/// <remarks>
/// The AI page says who designs, builds, reviews and merges. When that changes, change the page.
/// </remarks>
public static class HowIWork
{
    public const string AiStepsHeading = "From idea to app";

    public const string NeverHeading = "What you will never find in my apps";

    public const string NeverNote = "This site plays by the same rules: no ads, no cookies and no trackers.";

    public static StoryPage Ai { get; } = new(
        Path: "/ai",
        Icon: IconName.Chip,
        Title: "How I build with AI",
        Description: "Claude Code and Vibe write most of the code, in a pipeline that I designed and steer. This is who does what, and what I don't hand over.",
        About:
        [
            new("What it is", "RSipe, RSVP, NetWorth and this site are built with two AI coding tools: Claude Code from Anthropic and Vibe from Mistral. They write most of the code. I designed a pipeline around them that takes an idea all the way to a working app, and most of its steps run without me sitting next to them."),
            new("What I do", "I decide what gets built and what doesn't. I also pick the designs, answer the questions, set the rules for speed, security and privacy, and run the server it ends up on. The AI types a lot faster than I do, but I still decide what's good enough."),
        ],
        Groups:
        [
            new("Only for my own projects",
            [
                new("Here", "I only work this way on my hobby and personal projects, because when something goes wrong there, I'm the one who fixes it."),
                new("At work", "At work I do it the traditional way: nothing merges by itself, and every deploy is planned well, every time. Letting a pipeline merge is a choice I make for my own projects only."),
            ]),
            new("Why two tools",
            [
                new("Claude Code thinks", "It does the designs, asks the questions and keeps the overview. A mistake in the design costs the most, so I want the strongest model there."),
                new("Vibe builds", "With a good design, building is mostly a matter of doing the work. I tried both on that part, and Vibe did it at a fraction of the cost, while the reviews found about as much to fix."),
                new("One of them is European", "Mistral is a European company, and I like having a European tool next to an American one."),
                new("Less waiting", "When one of the two reaches its limit, the other can go on, because both follow the same rules. I keep those in one place."),
            ]),
            new("It looks after itself",
            [
                new("Self-improvement", "The pipeline keeps a list of its own mistakes, and of the times I had to correct it. Every so often I have it read back our recent sessions, and then it comes with a numbered list of changes to its own rules. I pick the good ones."),
                new("Auto-maintenance", "When the work is done, it goes back over everything that was added since the last time, with fresh eyes. It fixes the small things and brings the big ones to me. Updates of the packages my apps use go in too, but only once they pass the checks."),
            ]),
            new("Fast, safe and secure",
            [
                new("Fast", "Several pieces of work run next to each other, each in its own copy of the project. The apps have to stay fast too, so when a change makes one start slower, that gets fixed before the change goes in."),
                new("Safe", "Checks run before the AI changes a file or runs a command, and they stop things like deleting work that isn't saved. The session that builds something is also never the one that puts it live."),
                new("Secure", "The same checks look for passwords, keys and personal data where they don't belong. And a question about money, privacy, deleting data or the live server always waits for me, however sure the AI is of itself."),
            ]),
        ]);

    public static IReadOnlyList<TitledText> AiFacts { get; } =
    [
        new("Designs", "Me, with Claude Code"),
        new("Builds", "Vibe first, else Claude Code"),
        new("Has the last word", "Me"),
    ];

    public static IReadOnlyList<PipelineStep> AiSteps { get; } =
    [
        new("Me", "The idea", "I write down what I want and why, because the pipeline starts nothing new by itself. Bugs are the exception: those go first."),
        new("Claude Code and me", "The design", "Claude Code reads the code that's already there, works out what the idea touches, and asks me what only I can decide. When there's something to look at I get mockups first, and I send back what I don't like."),
        new("Vibe or Claude Code", "The build", "Vibe goes first: it makes a plan, writes the code and the tests, and runs them, all in its own copy of the project. When a job isn't for Vibe, or Vibe is at its limit, Claude Code builds it."),
        new("Vibe or Claude Code", "The review", "A new session reads the whole change and looks for mistakes. It didn't write the code, so it has no reason to be nice about it. What it finds gets fixed, and fixes in the code get another look."),
        new("The pipeline", "The merge", "A change goes in when the review is done and the tests pass. In those of my own projects where I allow it, the pipeline does that by itself, and in the others it waits for me."),
        new("The pipeline", "The check afterwards", "After a change to a website, the pipeline keeps an eye on the live site for half an hour. If something breaks, it's set to put the old version back first and look for the cause second."),
    ];

    public static StoryPage Principles { get; } = new(
        Path: "/principles",
        Icon: IconName.Blocked,
        Title: "No ads, no catch",
        Description: "What you'll never find in my apps, why everything has to be fast, and where it all runs.",
        About:
        [
            new("Why", "I hate ads. Not \"I find them a bit annoying\": hate. The banner that loads before the page does, the video nobody asked for, the shop that follows you around for a week because you looked at one pair of shoes. I don't want any of it on my own screen, so I'm not going to put it on yours."),
            new("What you get", "Exactly what I describe. If a page here says what an app does, that's what it does, and there's no second plan behind it to make money from you."),
        ],
        Groups:
        [
            new("Fast, in software and in hardware",
            [
                new("Software", "I'll happily spend an evening on something that was already fast enough. Waiting for a computer is time you don't get back, and most of that waiting isn't needed."),
                new("Hardware", "I pick my hardware the same way. My NAS, the storage box for my files, has only SSDs in it, and my home server is just an Intel NUC (13th gen), a computer you can hold in one hand. Both are very quiet and sip power. So fast doesn't have to mean a jet engine under your desk."),
            ]),
            new("Hosted by me, since 2020",
            [
                new("My own server", "This site and RSipe run on a VPS, a server I rent and look after myself: the setup, the updates and the security. I've done that since 2020."),
                new("Not only for me", "I also host a few websites of other people. I didn't build those, but I did help with them."),
                new("Why I do it myself", "I like knowing how it works, all the way down. It does mean that when something is slow or broken, I can't point at anyone else."),
            ]),
        ]);

    public static IReadOnlyList<TitledText> Never { get; } =
    [
        new("No ads", "Not in the app, not in your mail, and not \"just one small banner\" either."),
        new("No micro-transactions", "No coins, no gems, no packs. There's nothing to buy inside."),
        new("No paywalls", "If something is locked, you open it by making progress in the app, never by paying. I don't build something and then switch it off until you pay."),
        new("No subscriptions", "No trial that quietly turns into a monthly bill."),
    ];

    /// <summary>
    /// The pages, in the order of their rows on the home page.
    /// </summary>
    public static IReadOnlyList<StoryPage> All { get; } = [Ai, Principles];
}
