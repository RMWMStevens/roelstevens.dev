namespace RoelStevens.Web.Content;

/// <summary>
/// All personal text on the site. Edit this file to update the site.
/// </summary>
/// <remarks>
/// Only publish what is meant to be public: Roel's name, photo, work history, education,
/// hobbies without club or place names, home town (Drempt, Gelderland), GitHub, LinkedIn
/// and info@roelstevens.dev. Never a street address, phone number, date of birth,
/// another e-mail address or references.
/// </remarks>
public static class Profile
{
    public const string Name = "Roel Stevens";

    public const string Role = "Software Engineer";

    public const string Tagline = "Software engineer. Came for the games, stayed for the code.";

    public const string Email = "info@roelstevens.dev";

    public const string Area = "Drempt, Gelderland";

    public static IReadOnlyList<string> Introduction { get; } =
    [
        "I'm a software engineer at Salta Group, a group of education and training companies in the Netherlands. I build back-end and integration software in C# and .NET on Microsoft Azure, and I like it fast.",
        "It started with hardware and games. I build PCs, have opinions about laptops, and will happily spend an evening optimising something that was already fine. The software came after that. I still don't like bloat.",
        "For a long time, work and everything else left no room for apps of my own, until Claude Code got me building them again. I say what they should do, pick the designs, make the decisions and run the servers, while Claude Code and Vibe write most of the code.",
        "Away from the screen I'm a scout leader and percussion instructor, two hobbies that are noticeably louder than software.",
    ];

    public static IReadOnlyList<ExternalLink> Links { get; } =
    [
        new("GitHub", IconName.GitHub, "https://github.com/RMWMStevens"),
        new("LinkedIn", IconName.LinkedIn, "https://www.linkedin.com/in/rmwmstevens/"),
    ];

    public static IReadOnlyList<OwnApp> Apps { get; } =
    [
        new(
            Name: "RSipe",
            Line: "Recipe app for family and friends",
            Description: "A recipe app for family and friends, with a cooking mode, a week plan and a shopping list. It also works offline, for kitchens with bad Wi-Fi.",
            Logo: "rsipe.svg",
            Url: "https://rsipe.com/",
            GitHub: "https://github.com/RMWMStevens/RSipe"),
        new(
            Name: AppPages.Rsvp.Name,
            Line: "Calendar widget for Android",
            Description: "An Android widget that puts my calendar on the home screen, in several looks. No internet access: your appointments are none of my business.",
            Logo: AppPages.Rsvp.Logo!,
            Url: AppPages.Rsvp.Path,
            GitHub: AppPages.Rsvp.GitHub),
        new(
            Name: AppPages.NetWorth.Name,
            Line: "Keeps track of my money, on Windows",
            Description: "A desktop app that keeps track of my money: net worth, spending and fixed costs. Everything stays on my own PC in an encrypted database, because my bank already knows enough.",
            Logo: AppPages.NetWorth.Logo!,
            Url: AppPages.NetWorth.Path,
            GitHub: AppPages.NetWorth.GitHub),
    ];

    public static IReadOnlyList<TimelineEntry> Experience { get; } =
    [
        new(
            Period: "2021 – now",
            Title: "Software Engineer",
            Organisation: "Salta Group, Hilversum",
            Description: "I help build the new e-commerce platform for Salta Group's biggest brands: the back end that connects the webshop, content, search and order systems. Before that I built integrations between finance, procurement, student administration and course systems, reworked the architecture on Azure and automated the releases. Performance is my soft spot: with caching, a request that took hundreds of milliseconds went down to about 6 ms. I also help my team use Claude Code, and work on the tooling around it.",
            Skills: [".NET", "C#", "Azure Functions", "Claude Code", "Service Bus", "Application Insights", "Azure DevOps", "CI/CD"]),
        new(
            Period: "2019 – 2020",
            Title: "Ionic/Angular developer (internship)",
            Organisation: "BENS Consultancy, Duiven",
            Description: "I did both my internship and my exam project here. I moved an existing Ionic 3 app to Ionic 5 and refactored it along the way. The app used Capacitor for GPS and file access, and had real-time tracking with a .NET back end.",
            Skills: ["JavaScript", "HTML/CSS", "Ionic", "Angular", "Capacitor", "Refactoring"]),
        new(
            Period: "2018 – 2019",
            Title: "Xamarin developer (internship)",
            Organisation: "ICT@Work, Duiven",
            Description: "I built spikes, small try-outs for parts of a larger project, such as calling the Nominatim (OpenStreetMap) API and reading data from the user's device. I also built several small apps for internal use.",
            Skills: ["C#", "Xamarin", "OpenStreetMap", "PHP"]),
        new(
            Period: "2015 – 2021",
            Title: "IT support and tutoring",
            Organisation: "Studentaanhuis",
            Description: "I visited customers at home to fix their computers, or to teach them how to use one.",
            Skills: ["Troubleshooting", "Teaching"]),
    ];

    public static IReadOnlyList<TimelineEntry> Education { get; } =
    [
        new(
            Period: "2020 – 2024",
            Title: "BSc HBO-ICT, Software Development",
            Organisation: "HAN University of Applied Sciences, Arnhem",
            Description: "My MBO diploma let me fast-track the first year. After that I studied part-time, next to my job at Salta Group.",
            Skills: []),
        new(
            Period: "2017 – 2020",
            Title: "MBO 4 Application and Media Development",
            Organisation: "Astrum College (ROC A12), Velp",
            Description: "Completed in three years, with several internships.",
            Skills: []),
    ];

    public static IReadOnlyList<SelectedWork> SelectedWork { get; } =
    [
        new(
            Name: AppPages.WindowsInstallAutomation.Name,
            Line: "Sets up a new Windows PC",
            Description: "A script that turns a fresh Windows install into a PC I want to use. Others can use it too: the defaults are safe, general settings, and my personal ones are opt-in, because not everyone shares my taste.",
            Technologies: ["PowerShell"],
            Logo: AppPages.WindowsInstallAutomation.Logo,
            Url: AppPages.WindowsInstallAutomation.Path,
            GitHub: AppPages.WindowsInstallAutomation.GitHub),
        new(
            Name: AppPages.HealthPortal.Name,
            Line: "Farm information for vets",
            Description: "A portal for Topigs Norsvin that puts information about farms and protocols in one standard form, so a vet and an analyst read the same thing in it. It's built in separate layers, so each can change without the others.",
            Technologies: ["C#", "Entity Framework", "Blazor"],
            Icon: AppPages.HealthPortal.Icon,
            Url: AppPages.HealthPortal.Path,
            GitHub: AppPages.HealthPortal.GitHub),
        new(
            Name: AppPages.ScreenDimmer.Name,
            Line: "Dims the other screens",
            Description: "A tray app that turns every screen but the main one black, and uses very little memory.",
            Technologies: ["C#"],
            Logo: AppPages.ScreenDimmer.Logo,
            Url: AppPages.ScreenDimmer.Path,
            GitHub: AppPages.ScreenDimmer.GitHub),
    ];
}
