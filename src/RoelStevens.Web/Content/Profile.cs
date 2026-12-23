namespace RoelStevens.Web.Content;

/// <summary>
/// All personal text on the site. Edit this file to update the site.
/// </summary>
/// <remarks>
/// Only publish what is meant to be public: no address, phone number, date of birth,
/// e-mail address or references.
/// </remarks>
public static class Profile
{
    public const string Name = "Roel Stevens";

    public const string Role = ".NET developer";

    public const string Tagline = "Roel Stevens, .NET developer. Portfolio and home of my own apps.";

    public static IReadOnlyList<string> Introduction { get; } =
    [
        "I'm a .NET developer at Salta Group in the Netherlands. I build integrations and back-end services in C# on Microsoft Azure, and I care about clear architecture and automated releases.",
        "In my own time I make apps that I want to use myself.",
    ];

    public static IReadOnlyList<ExternalLink> Links { get; } =
    [
        new("GitHub", IconName.Code, "https://github.com/RMWMStevens"),
        new("LinkedIn", IconName.Person, "https://www.linkedin.com/in/rmwmstevens/"),
    ];

    public static IReadOnlyList<OwnApp> Apps { get; } =
    [
        new(
            Name: "RSipe",
            Description: "A recipe app for family and friends, with a cooking mode, a week plan and a shopping list.",
            Icon: IconName.Pot,
            Url: "https://rsipe.com/"),
        new(
            Name: "RSVP",
            Description: "An Android widget that shows my calendar on the home screen, in several looks.",
            Icon: IconName.Calendar,
            Url: null),
    ];

    public static IReadOnlyList<TimelineEntry> Experience { get; } =
    [
        new(
            Period: "2021 – now",
            Title: ".NET Developer",
            Organisation: "Salta Group, Hilversum",
            Description: "I build integrations for and between companies. I also reworked the existing architecture on Microsoft Azure, split up or rebuilt projects where that helped, and set up CI/CD across the DEV, TST, ACC and PRD environments to automate releases.",
            Skills: ["C#", ".NET", "Azure Functions", "Logic Apps", "Azure DevOps", "CI/CD", "Architecture"]),
        new(
            Period: "2019 – 2020",
            Title: "Ionic/Angular developer (internship)",
            Organisation: "BENS Consultancy, Duiven",
            Description: "I finished both my exam project and my internship here. I moved an existing Ionic 3 app to Ionic 5 and refactored it at the same time. The app used Capacitor for GPS and file access, and had real-time tracking with a .NET back end.",
            Skills: ["JavaScript", "HTML/CSS", "Ionic", "Angular", "Capacitor", "Refactoring"]),
        new(
            Period: "2018 – 2019",
            Title: "Xamarin developer (internship)",
            Organisation: "EloPartner, Duiven",
            Description: "I built spikes to test parts of a larger project, such as calling the Nominatim (OpenStreetMap) API and reading data from the user's device. I also built several small apps for internal use.",
            Skills: ["C#", "Xamarin", "OpenStreetMap", "PHP"]),
        new(
            Period: "2015 – 2021",
            Title: "IT support and tutoring",
            Organisation: "Studentaanhuis",
            Description: "I visited customers at home to fix computer problems and to give computer lessons.",
            Skills: ["Troubleshooting", "Teaching"]),
    ];

    public static IReadOnlyList<TimelineEntry> Education { get; } =
    [
        new(
            Period: "2020 – now",
            Title: "HBO-ICT, Software Development",
            Organisation: "HAN University of Applied Sciences, Arnhem",
            Description: "Completed the shortened first year, chose the Software Development profile and continued part-time.",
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
            Name: "WindowsInstallAutomation",
            Description: "A script that turns a fresh Windows install into a PC I want to use. Others can use it too: the defaults are safe, general settings, and my personal ones are opt-in.",
            Technologies: "PowerShell",
            Icon: IconName.Code,
            Url: "https://github.com/RMWMStevens/WindowsInstallAutomation"),
        new(
            Name: "TN.HealthPortal",
            Description: "A portal for Topigs Norsvin that puts information about farms and protocols in one standard form, so vets and analysts speak the same language. Built around a multi-layered architecture and design patterns.",
            Technologies: "C# · Entity Framework · Blazor",
            Icon: IconName.Clipboard,
            Url: "https://github.com/RMWMStevens/TN.HealthPortal"),
        new(
            Name: "ScreenDimmer",
            Description: "A tray app that dims secondary screens and uses very little memory.",
            Technologies: "C#",
            Icon: IconName.Screen,
            Url: "https://github.com/RMWMStevens/ScreenDimmer"),
        new(
            Name: "NativeBlack",
            Description: "A dark theme that keeps the default text colours but makes the backgrounds close to pure black.",
            Technologies: "Theme",
            Icon: IconName.Contrast,
            Url: "https://github.com/RMWMStevens/NativeBlack"),
        new(
            Name: "Battleships v2",
            Description: "A new version of my school Battleships game, rebuilt within the original limits, with an opponent that aims smartly after a hit.",
            Technologies: "C# · WinForms",
            Icon: IconName.Target,
            Url: "https://github.com/RMWMStevens/A12-battleships-v2"),
    ];
}
