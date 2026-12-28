namespace RoelStevens.Web.Content;

/// <summary>
/// All personal text on the site, in English and in Dutch. Edit this file to update the site;
/// a changed text changes in both languages.
/// </summary>
/// <remarks>
/// Only publish what is meant to be public: Roel's name, photo, work history, education,
/// hobbies without club or place names, home town (Drempt, Gelderland), GitHub, LinkedIn
/// and info@roelstevens.dev. Never a street address, phone number, date of birth,
/// another e-mail address or references.
/// </remarks>
public static class Profile
{
    // The same in both languages, so they stand here once.
    public const string Name = "Roel Stevens";

    public const string Role = "Software Engineer";

    public const string Email = "info@roelstevens.dev";

    public const string Area = "Drempt, Gelderland";

    private static readonly ProfileTexts English = new(
        Tagline: "Software engineer. Came for the games, stayed for the code.",
        Intro1: "I'm a software engineer at Salta Group, a group of education and training companies in the Netherlands. I build back-end and integration software in C# and .NET on Microsoft Azure, and I like it fast.",
        Intro2: "It started with hardware and games. I build PCs, have opinions about laptops, and will happily spend an evening optimising something that was already fine. The software came after that. I still don't like bloat.",
        Intro3: "For a long time, work and everything else left no room for apps of my own, until Claude Code got me building them again. I say what they should do, pick the designs, make the decisions and run the servers, while Claude Code and Vibe write most of the code.",
        Intro4: "Away from the screen I'm a scout leader and percussion instructor, two hobbies that are noticeably louder than software.",
        App1: new(
            Name: "RSipe",
            Line: "Recipe app for family and friends",
            Description: "A recipe app for family and friends, with a cooking mode, a week plan and a shopping list. It also works offline, for kitchens with bad Wi-Fi.",
            Logo: "rsipe.svg",
            Url: "https://rsipe.com/",
            GitHub: "https://github.com/RMWMStevens/RSipe"),
        App2: new(
            Name: AppPages.Rsvp.Name,
            Line: "Calendar widget for Android",
            Description: "An Android widget that puts my calendar on the home screen, in several looks. No internet access: your appointments are none of my business.",
            Logo: AppPages.Rsvp.Logo!,
            Url: AppPages.Rsvp.Path,
            GitHub: AppPages.Rsvp.GitHub),
        App3: new(
            Name: AppPages.NetWorth.Name,
            Line: "Keeps track of my money, on Windows",
            Description: "A desktop app that keeps track of my money: net worth, spending and fixed costs. Everything stays on my own PC in an encrypted database, because my bank already knows enough.",
            Logo: AppPages.NetWorth.Logo!,
            Url: AppPages.NetWorth.Path,
            GitHub: AppPages.NetWorth.GitHub),
        App4: new(
            Name: AppPages.MusiKeys.Name,
            Line: "Piano tiles game for Android",
            Description: "A piano game for Android: tap the falling tiles in time with well-known piano music. You play the melody, the rest plays by itself.",
            Logo: AppPages.MusiKeys.Logo!,
            Url: AppPages.MusiKeys.Path,
            GitHub: AppPages.MusiKeys.GitHub),
        App5: new(
            Name: AppPages.WindowsInstallAutomation.Name,
            Line: "Sets up a new Windows PC",
            Description: "A script that turns a fresh Windows install into a PC I want to use. Others can use it too: the defaults are safe, general settings, and my personal ones are opt-in, because not everyone shares my taste.",
            Logo: AppPages.WindowsInstallAutomation.Logo!,
            Url: AppPages.WindowsInstallAutomation.Path,
            GitHub: AppPages.WindowsInstallAutomation.GitHub),
        App6: new(
            Name: AppPages.UndimOled.Name,
            Line: "For an OLED screen that dims itself",
            Description: "A tray app for an OLED monitor that dims itself while you work: a flash over the screen brings the brightness back. I made it for my own monitor.",
            Logo: AppPages.UndimOled.Logo!,
            Url: AppPages.UndimOled.Path,
            GitHub: AppPages.UndimOled.GitHub),
        Job1: new(
            Period: "2021 – now",
            Title: "Software Engineer",
            Organisation: "Salta Group, Hilversum",
            Description: "I help build the new e-commerce platform for Salta Group's biggest brands: the back end that connects the webshop, content, search and order systems. Before that I built integrations between finance, procurement, student administration and course systems, reworked the architecture on Azure and automated the releases. Performance is my soft spot: with caching, a request that took hundreds of milliseconds went down to about 6 ms. I also help my team use Claude Code, and work on the tooling around it.",
            Skills: [".NET", "C#", "Azure Functions", "Claude Code", "Service Bus", "Application Insights", "Azure DevOps", "CI/CD"]),
        Job2: new(
            Period: "2019 – 2020",
            Title: "Ionic/Angular developer (internship)",
            Organisation: "BENS Consultancy, Duiven",
            Description: "I did both my internship and my exam project here. I moved an existing Ionic 3 app to Ionic 5 and refactored it along the way. The app used Capacitor for GPS and file access, and had real-time tracking with a .NET back end.",
            Skills: ["JavaScript", "HTML/CSS", "Ionic", "Angular", "Capacitor", "Refactoring"]),
        Job3: new(
            Period: "2018 – 2019",
            Title: "Xamarin developer (internship)",
            Organisation: "ICT@Work, Duiven",
            Description: "I built spikes, small try-outs for parts of a larger project, such as calling the Nominatim (OpenStreetMap) API and reading data from the user's device. I also built several small apps for internal use.",
            Skills: ["C#", "Xamarin", "OpenStreetMap", "PHP"]),
        Job4: new(
            Period: "2015 – 2021",
            Title: "IT support and tutoring",
            Organisation: "Studentaanhuis",
            Description: "I visited customers at home to fix their computers, or to teach them how to use one.",
            Skills: ["Troubleshooting", "Teaching"]),
        School1: new(
            Period: "2020 – 2024",
            Title: "BSc HBO-ICT, Software Development",
            Organisation: "HAN University of Applied Sciences, Arnhem",
            Description: "My MBO diploma let me fast-track the first year. After that I studied part-time, next to my job at Salta Group.",
            Skills: []),
        School2: new(
            Period: "2017 – 2020",
            Title: "MBO 4 Application and Media Development",
            Organisation: "Astrum College (ROC A12), Velp",
            Description: "Completed in three years, with several internships.",
            Skills: []),
        Work1: new(
            Name: AppPages.HealthPortal.Name,
            Line: "Farm information for vets",
            Description: "A portal for Topigs Norsvin that puts information about farms and protocols in one standard form, so a vet and an analyst read the same thing in it. Built around a multi-layered architecture and design patterns.",
            Technologies: ["C#", "Entity Framework", "Blazor"],
            Icon: AppPages.HealthPortal.Icon,
            Url: AppPages.HealthPortal.Path,
            GitHub: AppPages.HealthPortal.GitHub),
        Work2: new(
            Name: AppPages.ScreenDimmer.Name,
            Line: "Dims the other screens",
            Description: "A tray app that turns every screen but the main one black, and uses very little memory.",
            Technologies: ["C#"],
            Logo: AppPages.ScreenDimmer.Logo,
            Url: AppPages.ScreenDimmer.Path,
            GitHub: AppPages.ScreenDimmer.GitHub),
        GitHub: new("GitHub", IconName.GitHub, "https://github.com/RMWMStevens"),
        LinkedIn: new("LinkedIn", IconName.LinkedIn, "https://www.linkedin.com/in/rmwmstevens/"));

    private static readonly ProfileTexts Dutch = new(
        Tagline: "Software engineer. Begonnen om de games, gebleven om de code.",
        Intro1: "Ik ben software engineer bij Salta Group, een groep van opleiders. Ik bouw back-ends en integraties in C# en .NET op Microsoft Azure, en die moeten vooral snel zijn.",
        Intro2: "Het begon met hardware en games. Ik bouw zelf pc's, heb een mening over laptops en kan rustig een avond zitten optimaliseren aan iets dat al prima was. De software kwam pas daarna, maar aan bloat heb ik nog steeds een hekel.",
        Intro3: "Lange tijd bleef er naast werk en de rest geen ruimte over voor eigen apps, tot Claude Code me weer aan het bouwen kreeg. Ik zeg wat ze moeten doen, kies de ontwerpen, hak de knopen door en beheer de servers, en Claude Code en Vibe schrijven de meeste code.",
        Intro4: "Naast het scherm ben ik scoutingleider en slagwerkinstructeur, twee hobby's die een stuk meer lawaai maken dan software.",
        App1: new(
            Name: "RSipe",
            Line: "Receptenapp voor familie en vrienden",
            Description: "Een receptenapp voor familie en vrienden, met een kookstand, een weekplanning en een boodschappenlijst. Hij werkt ook offline, want in de keuken is de wifi vaak belabberd.",
            Logo: "rsipe.svg",
            Url: "https://rsipe.com/",
            GitHub: "https://github.com/RMWMStevens/RSipe"),
        App2: new(
            Name: AppPages.For(Language.Dutch).Rsvp.Name,
            Line: "Agendawidget voor Android",
            Description: "Een Android-widget die mijn agenda op het beginscherm zet, in verschillende looks. Geen internettoegang: jouw afspraken gaan mij niks aan.",
            Logo: AppPages.For(Language.Dutch).Rsvp.Logo!,
            Url: AppPages.For(Language.Dutch).Rsvp.Path,
            GitHub: AppPages.For(Language.Dutch).Rsvp.GitHub),
        App3: new(
            Name: AppPages.For(Language.Dutch).NetWorth.Name,
            Line: "Houdt mijn geld bij, op Windows",
            Description: "Een desktopapp die mijn geld bijhoudt: vermogen, uitgaven en vaste lasten. Alles blijft in een versleutelde database op mijn eigen pc, want mijn bank weet al genoeg.",
            Logo: AppPages.For(Language.Dutch).NetWorth.Logo!,
            Url: AppPages.For(Language.Dutch).NetWorth.Path,
            GitHub: AppPages.For(Language.Dutch).NetWorth.GitHub),
        App4: new(
            Name: AppPages.For(Language.Dutch).MusiKeys.Name,
            Line: "Pianotegelspel voor Android",
            Description: "Een pianospel voor Android: tik op de vallende tegels op het ritme van bekende pianomuziek. Jij speelt de melodie, de rest speelt vanzelf.",
            Logo: AppPages.For(Language.Dutch).MusiKeys.Logo!,
            Url: AppPages.For(Language.Dutch).MusiKeys.Path,
            GitHub: AppPages.For(Language.Dutch).MusiKeys.GitHub),
        App5: new(
            Name: AppPages.For(Language.Dutch).WindowsInstallAutomation.Name,
            Line: "Richt een nieuwe Windows-pc in",
            Description: "Een script dat van een kale Windows-installatie een pc maakt waar ik op wil werken. Anderen kunnen het ook gebruiken: standaard krijg je veilige, algemene instellingen, en mijn eigen voorkeuren zet je er zelf bij aan, want niet iedereen deelt mijn smaak.",
            Logo: AppPages.For(Language.Dutch).WindowsInstallAutomation.Logo!,
            Url: AppPages.For(Language.Dutch).WindowsInstallAutomation.Path,
            GitHub: AppPages.For(Language.Dutch).WindowsInstallAutomation.GitHub),
        App6: new(
            Name: AppPages.For(Language.Dutch).UndimOled.Name,
            Line: "Voor een OLED-scherm dat zelf dimt",
            Description: "Een tray-app voor een OLED-monitor die zichzelf dimt terwijl je werkt: een flits over het scherm brengt de helderheid terug. Ik heb hem voor mijn eigen monitor gemaakt.",
            Logo: AppPages.For(Language.Dutch).UndimOled.Logo!,
            Url: AppPages.For(Language.Dutch).UndimOled.Path,
            GitHub: AppPages.For(Language.Dutch).UndimOled.GitHub),
        Job1: new(
            Period: "2021 – nu",
            Title: "Software Engineer",
            Organisation: "Salta Group, Hilversum",
            Description: "Ik bouw mee aan het nieuwe e-commerceplatform voor de grootste merken van Salta Group: de back-end die de webshop, de content, het zoeken en de ordersystemen aan elkaar knoopt. Daarvoor bouwde ik koppelingen tussen de systemen voor financiën, inkoop, studentenadministratie en cursussen, nam ik de architectuur op Azure op de schop en automatiseerde ik de releases. Voor performance heb ik een zwak: met caching ging een request van honderden milliseconden naar zo'n 6 ms. Ook help ik mijn team met Claude Code en werk ik aan de tooling eromheen.",
            Skills: [".NET", "C#", "Azure Functions", "Claude Code", "Service Bus", "Application Insights", "Azure DevOps", "CI/CD"]),
        Job2: new(
            Period: "2019 – 2020",
            Title: "Ionic/Angular-developer (stage)",
            Organisation: "BENS Consultancy, Duiven",
            Description: "Hier heb ik zowel mijn stage als mijn examenproject gedaan. Ik heb een bestaande app van Ionic 3 naar Ionic 5 gebracht en meteen gerefactord. De app gebruikte Capacitor voor gps en bestanden, en had realtime tracking met een back-end in .NET.",
            Skills: ["JavaScript", "HTML/CSS", "Ionic", "Angular", "Capacitor", "Refactoring"]),
        Job3: new(
            Period: "2018 – 2019",
            Title: "Xamarin-developer (stage)",
            Organisation: "ICT@Work, Duiven",
            Description: "Ik bouwde spikes, kleine probeersels voor onderdelen van een groter project, zoals het aanroepen van de API van Nominatim (OpenStreetMap) en het uitlezen van gegevens van het apparaat. Daarnaast maakte ik een aantal kleine apps voor intern gebruik.",
            Skills: ["C#", "Xamarin", "OpenStreetMap", "PHP"]),
        Job4: new(
            Period: "2015 – 2021",
            Title: "Computerhulp en computerles",
            Organisation: "Studentaanhuis",
            Description: "Ik ging bij klanten thuis langs om hun computer te repareren, of om ze te leren hoe je ermee omgaat.",
            Skills: ["Troubleshooting", "Lesgeven"]),
        School1: new(
            Period: "2020 – 2024",
            Title: "Bachelor HBO-ICT, Software Development",
            Organisation: "Hogeschool van Arnhem en Nijmegen (HAN), Arnhem",
            Description: "Met mijn mbo-diploma mocht ik het eerste jaar versneld doen. Daarna studeerde ik in deeltijd, naast mijn baan bij Salta Group.",
            Skills: []),
        School2: new(
            Period: "2017 – 2020",
            Title: "Mbo 4 Applicatie- en mediaontwikkelaar",
            Organisation: "Astrum College (ROC A12), Velp",
            Description: "In drie jaar afgerond, met meerdere stages.",
            Skills: []),
        Work1: new(
            Name: AppPages.For(Language.Dutch).HealthPortal.Name,
            Line: "Boerderijgegevens voor dierenartsen",
            Description: "Een portaal voor Topigs Norsvin dat gegevens over boerderijen en protocollen in één vaste vorm zet, zodat een dierenarts en een analist er hetzelfde in lezen. Opgebouwd rond een meerlagige architectuur en designpatterns.",
            Technologies: ["C#", "Entity Framework", "Blazor"],
            Icon: AppPages.For(Language.Dutch).HealthPortal.Icon,
            Url: AppPages.For(Language.Dutch).HealthPortal.Path,
            GitHub: AppPages.For(Language.Dutch).HealthPortal.GitHub),
        Work2: new(
            Name: AppPages.For(Language.Dutch).ScreenDimmer.Name,
            Line: "Dimt de andere schermen",
            Description: "Een tray-app die elk scherm behalve het hoofdscherm zwart maakt, en bijna geen geheugen gebruikt.",
            Technologies: ["C#"],
            Logo: AppPages.For(Language.Dutch).ScreenDimmer.Logo,
            Url: AppPages.For(Language.Dutch).ScreenDimmer.Path,
            GitHub: AppPages.For(Language.Dutch).ScreenDimmer.GitHub),
        GitHub: new("GitHub", IconName.GitHub, "https://github.com/RMWMStevens"),
        LinkedIn: new("LinkedIn", IconName.LinkedIn, "https://www.linkedin.com/in/rmwmstevens/"));

    /// <summary>The personal texts in the language of the page.</summary>
    public static ProfileTexts For(Language language) => language == Language.Dutch ? Dutch : English;

    // The English texts, for the tests.
    public static string Tagline => English.Tagline;

    public static IReadOnlyList<string> Introduction => English.Introduction;

    public static IReadOnlyList<ExternalLink> Links => English.Links;

    public static IReadOnlyList<OwnApp> Apps => English.Apps;

    public static IReadOnlyList<TimelineEntry> Experience => English.Experience;

    public static IReadOnlyList<TimelineEntry> Education => English.Education;

    public static IReadOnlyList<SelectedWork> SelectedWork => English.SelectedWork;
}
