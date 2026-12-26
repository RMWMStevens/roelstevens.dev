using System.Diagnostics.CodeAnalysis;

namespace RoelStevens.Web.Content;

/// <summary>
/// The text and pictures of the app pages. Edit this file to update them.
/// </summary>
/// <remarks>
/// The site describes each app as it will be: never say or imply that something is unfinished.
/// Pictures show made-up data only.
/// </remarks>
public static class AppPages
{
    public static AppPage Rsvp { get; } = new(
        Slug: "rsvp",
        Name: "RSVP",
        Logo: "rsvp.svg",
        GitHub: "https://github.com/RMWMStevens/RSVP",
        What: "An Android widget that puts your calendar on the home screen: today, the days after it, and how much time is left of what's on now. You choose which calendars it shows, how many days, and how it looks. Tap an event and it opens in your calendar app.",
        Why: "I want to see my own appointments at a glance, and not every calendar I can open. For years I used another widget for that, which gave me the idea for this one. I wrote it from scratch, so I can keep it working and make it look the way I like.",
        Facts:
        [
            new("Runs on", "Android 12 or newer"),
            new("Get it", "The app file (APK) on GitHub"),
            new("Internet access", "None"),
        ],
        Features:
        [
            new(
                "Today and the days after it",
                "The widget lists today and the next two weeks, but you can make that fewer days, or more. Tap an event to open it.",
                [new("events-synth.webp", "The widget in the Synth look: a list of events for today and tomorrow, one of them with 1h15m left", 720, 1060)]),
            new(
                "Settings on top of the widget",
                "Each widget has its own settings, and you see a change at once. Labels such as \"me\" and \"work\" filter the list with one tap.",
                [new("edit-look.webp", "The settings panel below the widget, with the eight looks and the background slider", 720, 1531)]),
            new(
                "From one row to the whole screen",
                "The list fits itself to the size you give it. If you only care about today, a second widget shows just that, one line per event.",
                [new("sizes.webp", "Small and narrow versions of the widget next to each other", 720, 1478)]),
            // The pictures are in the order of the names in the text.
            new(
                "Eight looks",
                "Synth, Clean, Classic, Sunset, Ticket, Board, Material and Metro, because picking one was too hard. The background goes from solid to see-through.",
                [
                    new("events-synth.webp", "The Synth look: cards with a glowing border", 720, 1060),
                    new("events-clean.webp", "The Clean look: Synth without the bright line", 720, 1060),
                    new("events-classic.webp", "The Classic look: plain grey cards without a border", 720, 1060),
                    new("events-sunset.webp", "The Sunset look: plum cards with an orange to pink edge", 720, 1060),
                    new("events-ticket.webp", "The Ticket look: white paper tickets with a stub for the time", 720, 1060),
                    new("events-board.webp", "The Board look: a departures board with yellow times", 720, 1060),
                    new("events-material.webp", "The Material look: rounded cards in the colours of the wallpaper", 720, 1060),
                    new("events-metro.webp", "The Metro look: flat square tiles, blue for today", 720, 1060),
                ]),
        ],
        How:
        [
            new("No internet access", "RSVP may read your calendars and set exact alarms, and nothing else, so it can't send anything from your phone."),
            new("It draws only when something changes", "That is when an event starts or ends, at midnight, and when your calendar changes. Only while an event shows its time left, it draws every minute."),
            new("Kotlin, without extra libraries", "It uses the widget system that's part of Android, so the whole app is only about 0.3 MB."),
        ]);

    public static AppPage NetWorth { get; } = new(
        Slug: "networth",
        Name: "NetWorth",
        Logo: "networth.svg",
        GitHub: "https://github.com/RMWMStevens/NetWorth",
        What: "A desktop app that shows the money of a household in one place: what there is, what comes in, where it goes and what changes. It reads the files you download from your bank, sorts the payments into categories, and shows the result in charts and tables, for one person or for everyone together.",
        Why: "My money is in several bank and investment accounts, and none of them shows the whole picture. I also don't want to hand that picture to one more company, so NetWorth never goes online and everything stays on my own PC.",
        Facts:
        [
            new("Runs on", "Windows"),
            new("Get it", "From the code on GitHub"),
            new("Languages", "English and Dutch"),
        ],
        PictureNote: "The people and amounts in these pictures are made up.",
        Features:
        [
            new(
                "The whole picture on one screen",
                "Net worth month by month, with accounts, savings, investments, the house and the mortgage.",
                [new("overview.webp", "The Overview screen, with the net worth per month in a chart", 3360, 2026)]),
            new(
                "Where the money goes",
                "Spending per category, next to the 12 months before. The payments behind each number are there too, so \"where did it all go\" has an answer.",
                [new("spending.webp", "The Spending screen, with an amount per category", 3360, 2610)]),
            new(
                "Fixed costs, found by the app",
                "It finds the payments that come back, adds them up per month and per year, and points out when a price went up. Companies tend to be a bit quiet about that last part.",
                [new("fixed-costs.webp", "The Fixed costs screen, with the cost per month and per year", 3360, 2020)]),
            new(
                "Rules sort the payments",
                "Each payment says why it's in its category. If that's wrong you correct it, for one payment or for everything from that shop.",
                [new("transactions.webp", "The Transactions screen, with a category for each payment", 3360, 2020)]),
        ],
        How:
        [
            new("It never goes online", "The app opens no network connection, and a test fails as soon as its code uses a part of .NET that could."),
            new("Encrypted on disk", "All data is in one encrypted database. Windows unlocks it when I sign in, and when Windows can't, a recovery key on paper opens it."),
            new("C#, .NET and Avalonia", "It's compiled ahead of time to machine code, so it starts fast. The screens are made with Avalonia, a toolkit for desktop apps."),
        ]);

    public static AppPage WindowsInstallAutomation { get; } = new(
        Slug: "windowsinstallautomation",
        Name: "WindowsInstallAutomation",
        Logo: "windows-install-automation.svg",
        GitHub: "https://github.com/RMWMStevens/WindowsInstallAutomation",
        What: "A script that sets up a fresh Windows PC. It installs the apps you pick, removes the ones you never asked for, and applies settings. It asks its questions first and then runs by itself, so you can go and get a coffee.",
        Why: "Setting up a PC by hand is a lot of clicking, and a Windows update will happily bring back what you just removed. With this script it goes the same way every time, and I run it again when something has come back. Others can use it too: the defaults are safe, general settings, and my personal ones are opt-in.",
        Facts:
        [
            new("Runs on", "Windows 11, or Windows 10 22H2"),
            new("Get it", "One line in PowerShell"),
            new("Licence", "MIT"),
        ],
        Features:
        [
            new(
                "Pick your apps",
                "The apps are in a menu, in groups. Pick them by number, by range or a whole group at once, and the script installs them.",
                [new("app-menu.webp", "The app menu in PowerShell, with numbered apps in groups", 1500, 1269)]),
            new(
                "You decide what changes",
                "Apps to remove, general settings, privacy, and my own taste: each is a question. The general ones default to yes and my taste defaults to no, which is probably for the best.",
                [new("questions.webp", "The questions of the script, with their answers", 1500, 1089)]),
            new(
                "Try it without changing anything",
                "A dry run says what would change and changes nothing. A real run makes a restore point first, and the script can also put its settings back.",
                [new("dry-run.webp", "A dry run that lists what the script would change", 1500, 1119)]),
        ],
        Example: new(
            "A dry run: it shows what would change, and changes nothing.",
            "& ([scriptblock]::Create((irm https://rapps.dev/run-wia))) -WhatIf"),
        How:
        [
            new("Only what is in Windows", "It runs in Windows PowerShell 5.1, which is part of Windows, and gets the apps from winget, the package manager of Windows."),
            new("You can run it again", "It compares first and only changes what's different, and it remembers your answers from last time."),
            new("The choices are data", "Apps and settings are in lists, apart from the code, so it's easy to make them your own."),
        ]);

    public static AppPage HealthPortal { get; } = new(
        Slug: "tnhealthportal",
        Name: "TN.HealthPortal",
        Icon: IconName.Clipboard,
        GitHub: "https://github.com/RMWMStevens/TN.HealthPortal",
        What: "A web portal for Topigs Norsvin, a pig breeding company. It keeps the health information of farms in one place: disease status, and the protocols for vaccination and deworming. Vets keep the pages of their own farms up to date.",
        WhyHeading: "Why we made it",
        Why: "Health information is only useful when everyone writes it down the same way, and that rarely happens by itself. The portal puts it in one standard form, so a vet and an analyst read the same thing in it. Two of us built it as a school project at HAN.",
        Facts:
        [
            new("Runs in", "The browser"),
            new("Code", "On GitHub"),
            new("Made", "2022 – 2023, at HAN"),
        ],
        PictureNote: "The farms in these pictures are made up.",
        Features:
        [
            new(
                "The farms a vet looks after",
                "Each vet sees their own farms, countries and regions. One button shows the farms whose protocols are more than a year old.",
                [new("farm-list.webp", "A list of twelve made-up farms", 1920, 1179)]),
            new(
                "One page per farm",
                "Address, kinds of production, disease status and history are in the same place for every farm, and there's a health report as PDF.",
                [new("farm.webp", "The page of one farm, with its disease status", 1920, 1185)]),
            new(
                "Protocols in one form",
                "Vaccination and deworming plans have the same columns everywhere, and a vet adds a line with a known product or a new one.",
                [new("vaccination-protocol.webp", "The vaccination protocol of a farm as a table", 1920, 1067)]),
        ],
        How:
        [
            new("C# from front to back", "Blazor WebAssembly in the browser, an ASP.NET Core API behind it, and SQL Server through Entity Framework."),
            new("In layers", "The screens, the API, the rules and the data are separate projects, so each can change without the others."),
        ]);

    public static AppPage ScreenDimmer { get; } = new(
        Slug: "screendimmer",
        Name: "ScreenDimmer",
        Logo: "screendimmer.svg",
        GitHub: "https://github.com/RMWMStevens/ScreenDimmer",
        What: "A small tray app for people with more than one screen. Double-click it and every screen but the main one goes black, double-click again and they're back. The screens stay on, so your windows stay where they are. Good for a film or a game in the dark.",
        Why: "For years I used DisplayFusion for only this. It can do much more, so I had to switch all of that off, on every PC and for every Windows user. In the end I wrote an app that does this one thing, and uses very little memory.",
        Facts:
        [
            new("Runs on", "Windows"),
            new("Get it", "Unzip it and run it"),
            new("Made with", "C#"),
        ],
        Features:
        [
            new(
                "Only your main screen is left",
                "Double-click the icon in the tray, or press Ctrl and the decimal point of the number pad. Put the app in the Startup folder if you want it to start with Windows.",
                [new("before-after.svg", "Drawing: two screens that are both on, and the same two screens with the second one black", 960, 220)]),
        ],
        How:
        [
            new("A black window per screen", "It covers each of the other screens with a black window that stays on top, and that you don't see in the taskbar or in Alt+Tab."),
            new("No main window", "The app is an icon in the tray and four small classes in C#, without packages from others."),
        ]);

    public static IReadOnlyList<AppPage> All { get; } = [Rsvp, NetWorth, WindowsInstallAutomation, HealthPortal, ScreenDimmer];

    /// <summary>
    /// Returns whether an app has a page at this slug. The case does not matter, as in the routes.
    /// </summary>
    public static bool TryGet(string slug, [NotNullWhen(true)] out AppPage? page)
    {
        page = All.FirstOrDefault(app => string.Equals(app.Slug, slug, StringComparison.OrdinalIgnoreCase));
        return page is not null;
    }
}
