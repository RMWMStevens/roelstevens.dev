namespace RoelStevens.Web.Content;

/// <summary>
/// The text and pictures of the app pages, in English and in Dutch. Edit this file to update them;
/// a changed text changes in both languages.
/// </summary>
/// <remarks>
/// The site describes each app as it will be: never say or imply that something is unfinished.
/// Pictures show made-up data only. NetWorth has its own pictures per language, under
/// wwwroot/pictures/networth and wwwroot/pictures/networth/nl; the other apps keep their English
/// pictures on both.
/// </remarks>
public static class AppPages
{
    private static readonly AppPagesTexts English = new(
        Rsvp: new(
            Slug: "rsvp",
            Name: "RSVP",
            Logo: "rsvp.svg",
            GitHub: "https://github.com/RMWMStevens/RSVP",
            Release: "https://github.com/RMWMStevens/RSVP/releases/latest",
            What: "An Android widget that puts your calendar on the home screen: today, the days after it, and how much time is left of what's on now. You choose which calendars it shows, for how many upcoming days, and how it looks. Tap an event and it opens in your calendar app.",
            Why: "I want to see my own appointments at a glance, and not every calendar under all of my accounts. For years I used another widget for that, which worked great but isn't working well anymore. RSVP was written from scratch, so I can keep it working and make it look the way I like.",
            WhyHeading: "Why I made it",
            Facts:
            [
                new("Runs on", "Android 12 or newer"),
                new("Get it", "The [APK]{The file that installs an Android app.} on GitHub"),
                new("Internet access", "None"),
            ],
            Features:
            [
                new(
                    "Today, tomorrow, and so on",
                    "The widget lists today and the next two weeks, but you can make that fewer days, or more. Tap an event to open it.",
                    [new("events.webp", "The widget in the RSVP look: a list of events for today, tomorrow and the days after, one of them with 1h15m left", 720, 1504)]),
                new(
                    "Settings on top of the widget",
                    "Each widget has its own settings, and you see a change at once. Cycle through labeled filters such as \"Me\" and \"Work\" with one tap.",
                    [new("edit-look.webp", "The settings panel below the widget, with the eight looks", 720, 1531)]),
                new(
                    "From one row to the whole screen",
                    "The list fits itself to the size you give it. If you only care about today, a second widget shows just that, one line per event.",
                    [new("sizes.webp", "Small and narrow versions of the widget next to each other", 720, 1478)]),
                // The pictures are in the order of the names in the text.
                new(
                    "Eight looks",
                    "RSVP, Synth, Classic, Sunset, Ticket, Board, Material, and Metro. The widget's background can go from fully see-through to almost solid with a slider.",
                    [
                        new("events-rsvp.webp", "The RSVP look: Synth in the colours of the logo", 720, 1060),
                        new("events-synth.webp", "The Synth look: cards with a glowing border", 720, 1060),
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
                new("No internet access", "RSVP may read your calendars and set exact alarms, and nothing else, so it can't send anything from your phone or modify your calendar events."),
                new("It draws only when something changes", "Only when an event starts or ends, at midnight, when your calendar changes, and when an event is currently active, where it optionally shows the time remaining in minutes."),
                new("Kotlin, without extra libraries", "It uses the widget system that's part of Android, so the whole app is only about 0.4 MB."),
            ],
            PictureNote: null,
            Example: null),
        NetWorth: new(
            Slug: "networth",
            Name: "NetWorth",
            Logo: "networth.svg",
            GitHub: "https://github.com/RMWMStevens/NetWorth",
            What: "A desktop app that shows the financial situation of a household in one place: what there is, what comes in, where it goes and what changes. It reads the files you download from your bank, sorts the payments into categories, and shows the result in charts and tables, for one person or for the whole household.",
            Why: "My money is in several bank and investment accounts, and none of them shows the whole picture. I'd prefer to do this kind of analysis myself, without risking anyone running off with my sensitive data, so NetWorth never goes online and everything in it stays encrypted on my own PC.",
            WhyHeading: "Why I made it",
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
                    [new("overview.webp", "The Overview screen, with the net worth per month in a chart", 3360, 2020)]),
                new(
                    "Where the money goes",
                    "Spending per category, next to the 12 months before. The payments behind each number are there too, so \"where did it all go\" is then finally answered!",
                    [new("spending.webp", "The Spending screen, with an amount per category", 3360, 2356)]),
                new(
                    "Fixed costs, found by the app",
                    "It finds the payments that come back, adds them up per month and per year, and points out when a price went up. That way, you actually see the differences, instead of it just being a nagging suspicion.",
                    [new("fixed-costs.webp", "The Fixed costs screen, with the cost per month and per year", 3360, 2020)]),
                new(
                    "Rules sort the payments",
                    "Each payment says why it's in its category. If that's wrong, you can correct it, for one payment or for everything from that shop.",
                    [new("transactions.webp", "The Transactions screen, with a category for each payment", 3360, 2020)]),
            ],
            How:
            [
                new("It never goes online", "The app opens no network connection, and a test fails as soon as its code uses a part of .NET that could."),
                new("Encrypted on disk", "All data is in one encrypted database. Windows unlocks it when I sign in, and when Windows can't, a recovery key on paper opens it."),
                new("C#, .NET and Avalonia", "It's [compiled ahead of time]{Turned into processor instructions before release, not while it runs.} to machine code, so it starts fast. The screens are made with [Avalonia](https://avaloniaui.net/), a toolkit for desktop apps."),
            ],
            Example: null),
        WindowsInstallAutomation: new(
            Slug: "windowsinstallautomation",
            Name: "WindowsInstallAutomation",
            Logo: "windows-install-automation.svg",
            GitHub: "https://github.com/RMWMStevens/WindowsInstallAutomation",
            What: "A script that sets up a fresh Windows PC. It installs the apps you pick, removes the ones you never asked for, and applies more optimal settings. It asks its questions first and then runs by itself, so you can go and get a coffee.",
            Why: "Setting up a PC by hand is a lot of clicking, and a Windows update will happily bring back what you just removed. With this script it goes the same way every time, and I run it again when something has come back. It's not just for me: the defaults are safe, general settings, and my personal ones are [opt-in]{Off unless you switch them on yourself.}, and you can try it in a [dry run]{It shows what would change, and changes nothing.} first.",
            WhyHeading: "Why I made it",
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
                    "The apps are in a menu, in groups, mainly based on what my friends or I would personally want. Pick them by number, by range or a whole group at once, and the script installs them for you.",
                    [new("app-menu.webp", "The app menu in PowerShell, with numbered apps in groups", 1500, 1269)]),
                new(
                    "You decide what changes",
                    "What apps to remove, general settings to change, privacy to reclaim, and applying my own taste: each is a question. The general ones default to yes and the less safe or desirable ones default to no, so it's difficult to mess anything up.",
                    [new("questions.webp", "The questions of the script, with their answers", 1500, 1089)]),
                new(
                    "Try it without changing anything",
                    "Start with a dry run. A real run makes a [restore point]{A saved state of Windows you can go back to.} first, and the script can also put its settings back.",
                    [new("dry-run.webp", "A dry run that lists what the script would change", 1500, 1119)]),
            ],
            Example: new(
                "This is a dry run, from PowerShell.",
                "& ([scriptblock]::Create((irm https://rapps.dev/run-wia))) -WhatIf"),
            How:
            [
                new("On Windows, with Windows", "It runs in [Windows PowerShell 5.1]{A tool for running commands, built into Windows.}, and gets the apps from [winget](https://learn.microsoft.com/en-us/windows/package-manager/winget/), its default [package manager]{A tool that installs and updates programs for you.}."),
                new("You can run it again", "It remembers your answers from last time, runs a compare, and only changes what's different this time."),
                new("The choices are data", "Apps and settings are in lists, apart from the code, so it's easy to make them your own."),
            ],
            PictureNote: null),
        HealthPortal: new(
            Slug: "tnhealthportal",
            Name: "TN.HealthPortal",
            Icon: IconName.Clipboard,
            GitHub: "https://github.com/RMWMStevens/TN.HealthPortal",
            What: "A web portal for [Topigs Norsvin](https://topigsnorsvin.com/), a pig breeding company. It keeps the health information of farms in one place: disease status, and the protocols for vaccination and deworming. Vets look up farms and add to protocols.",
            WhyHeading: "Why we made it",
            Why: "Health information is only useful when everyone writes it down the same way, and that rarely happens by itself. The portal puts it in one standard form, so a vet and an analyst read the same thing in it. Two of us built it as a school project at [HAN](https://www.han.nl/).",
            Facts:
            [
                new("Runs in", "The browser"),
                new("Code", "On GitHub"),
                new("Made", "2022 - 2023, at HAN"),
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
                new("In layers", "The screens, the API, the rules and the data are separate projects, so each has its own job."),
            ],
            Example: null),
        ScreenDimmer: new(
            Slug: "screendimmer",
            Name: "ScreenDimmer",
            Logo: "screendimmer.svg",
            GitHub: "https://github.com/RMWMStevens/ScreenDimmer",
            What: "A small [tray app]{An app that sits as a small icon next to the clock.} for people with more than one monitor on Windows. Double-click it and every screen but the main one goes black, double-click again and they're back. The screens stay on, so your windows stay where they are. Perfect for during a film or a game in dark rooms.",
            Why: "For years I used [DisplayFusion](https://www.displayfusion.com/) for only this purpose. It can do much more than what I needed it for, so every new install I turned all of that off, yet it still used hundreds of megabytes of [RAM]{The computer's working memory, for what is open right now.}. In the end I wrote an app that does the one thing I actually wanted, while using very little memory.",
            WhyHeading: "Why I made it",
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
                new("A black window per screen", "It covers each of the other screens with a black window that stays on top, while staying out of your taskbar and your Alt+Tab."),
                new("No main window", "The app is an icon in the tray and a few small classes in C#, without any dependencies on other people's packages."),
            ],
            PictureNote: null,
            Example: null),
        MusiKeys: new(
            Slug: "musikeys",
            Name: "MusiKeys",
            Logo: "musikeys.svg",
            GitHub: "https://github.com/RMWMStevens/MusiKeys",
            Release: "https://github.com/RMWMStevens/MusiKeys/releases/latest",
            What: "A piano game for Android: tap the falling tiles in time with well-known piano music. Nothing new here; it's the same idea as other apps you've seen, but this time without all the stuff you never asked for. Nine songs are open from the start, and you earn the rest exclusively by playing.",
            Why: "I made it for my partner initially, who was fed up with not being able to play this game without constant interruptions or annoyances. MusiKeys is an original game: the look, the note patterns and the way songs open are all its own, so nothing in it comes from another game.",
            WhyHeading: "Why I made it",
            Facts:
            [
                new("Runs on", "Android 12 or newer"),
                new("Get it", "The [APK]{The file that installs an Android app.} on GitHub"),
                new("Internet access", "None"),
            ],
            Features:
            [
                new(
                    "You play the melody",
                    "Tap a tile when it touches the red line, anywhere in its column. A chord plays all its notes with one tap. A missed tile or a wrong tap ends the song.",
                    [new("playing.webp", "A song playing: tiles falling in four columns towards the red line", 720, 1600)]),
                new(
                    "Earn songs by playing",
                    "Nine songs are open from the start, and the app keeps your best result of each. Every 3 stars opens one more song of your choice, and you can listen to a song before you pick it.",
                    [new("songs.webp", "The song list, with the stars of each song and a button to choose a new one", 720, 1600)]),
                new(
                    "Set it to your hands",
                    "You set the song speed (Slow, Normal or Fast) and the timing. You also set the height of the red line, so it sits where your thumbs are comfortable.",
                    [new("settings.webp", "The settings, with the song speed, the height of the red line and the timing", 720, 1600)]),
            ],
            How:
            [
                new("No permissions at all", "The app asks for nothing on your phone, and its build fails as soon as any permission appears (also [transitive]{Brought in by a library the app uses, not asked for by the app itself.} ones from libraries)."),
                new("Kotlin and C++", "The menus are Kotlin, and the sound and the falling tiles are C++: [Oboe](https://github.com/google/oboe) for the sound and OpenGL ES for the drawing. This way a tap sounds with as little delay as possible."),
                new("Your best results stay with you", "The app keeps your best result of each song, and a new phone set up from the old one takes your results and unlocked songs along."),
            ],
            PictureNote: null,
            Example: null),
        UndimOled: new(
            Slug: "undimoled",
            Name: "UndimOLED",
            Logo: "undimoled.svg",
            GitHub: "https://github.com/RMWMStevens/UndimOLED",
            Release: "https://github.com/RMWMStevens/UndimOLED/releases/latest",
            What: "A small Windows [tray app]{An app that sits as a small icon next to the clock.} for [OLED]{A screen where every pixel makes its own light, so black is truly black.} monitors that dim themselves while you work. It shows a faint white flash now and then, so the monitor sees that the picture changes. Whether that prevents the next dim isn't proven. In the menu of the tray icon you pick the brightness, from 3% to 10% white, and how often it flashes, every 1 to 5 minutes. The defaults are 4% and every 2 minutes.",
            Why: "My personal OLED monitor, a Philips Evnia 42M2N8900, gets darker by itself when I work in small windows for a while, without any [OSD]{The monitor's own settings menu, opened with its buttons.} setting to stop that. Opening a bright website brought the brightness back, so I made something that does that for me, only much less visible. I made it for my own monitor, so on yours another brightness may be needed, or none may work at all.",
            WhyHeading: "Why I made it",
            Facts:
            [
                new("Runs on", "Windows"),
                new("Get it", "One .exe on GitHub, no installer"),
                new("Internet access", "None"),
            ],
            Features:
            [
                new(
                    "A short, faint flash",
                    "On my Philips Evnia 42\" OLED, 4% white was the faintest flash that brought the brightness back. 3% wasn't enough, but on another monitor the settings might be slightly different. Try to set the lowest combination of brightness and frequency that still keeps the desired result. Every flash fills the whole screen with white, short and faint, so don't use the app if you're sensitive to flashes.",
                    [new("dim-and-bright.svg", "Drawing: a screen that has dimmed, and the same screen at full brightness again", 960, 576)]),
                new(
                    "Set it in the tray menu",
                    "A click on the tray icon opens the menu. \"Brightness\" offers 3% to 10% white, \"Frequency\" 1, 2, 3, 4 or 5 minutes, and \"Flash\" sets how long one flash takes: \"Shortest\", \"Short\", \"Normal\", \"Long\" or \"Longest\". \"Start with Windows\" starts the app at each sign-in when ticked, and \"Exit\" stops it. When you pick a brightness, the screen flashes right away to show you how intense the flash will be. When you pick a flash length, it flashes right away at that length.",
                    [new("tray-menu.svg", "Drawing: the menu of the tray icon, with the list of Brightness open and 4% picked", 960, 576)]),
            ],
            How:
            [
                new("It leaves games and films alone", "It doesn't flash while a game, a video or another app is full screen, on a locked PC, or after 5 minutes without mouse or keyboard. After a full-screen app the wait starts over, so the first flash comes one full interval after you leave it; it never comes right when you alt-tab out of a game. A game in a normal window looks like any other program, so there it does flash. It only uses the main screen."),
                new("A smooth fade", "Every white flash fades in and out. Faint white only has a few brightness levels, so every pixel gets a slightly different opacity. In a test with 3% white and the normal flash length on my screen, that turned 14 large jumps into 103 small ones."),
                new("No tricks", "It asks Windows which window is in front and when you last used the mouse or keyboard: no driver, no faked input, and it doesn't open other programs. It's C#, compiled to one .exe of about 1.2 MB."),
                new("Burn-in is your own risk", "Your monitor dims to protect itself against [burn-in]{A faint ghost image left behind when the same picture shows for too long.}. This app works against that while you use the PC, so that risk is yours. *Use this only if you're managing your brightness levels and static content well!*"),
            ],
            PictureNote: null,
            Example: null));

    private static readonly AppPagesTexts Dutch = new(
        Rsvp: new(
            Slug: "rsvp",
            Name: "RSVP",
            Logo: "rsvp.svg",
            GitHub: "https://github.com/RMWMStevens/RSVP",
            Release: "https://github.com/RMWMStevens/RSVP/releases/latest",
            What: "Een Android-widget die je agenda op je beginscherm zet: vandaag, de dagen erna, en hoelang je huidige afspraak nog duurt. Je kiest zelf welke agenda's je ziet, voor hoeveel dagen vooruit, en hoe het eruitziet. Tik op een afspraak en hij opent in je agenda-app.",
            Why: "Ik wil in één oogopslag mijn eigen afspraken zien, en niet elke agenda van al mijn accounts. Jarenlang gebruikte ik daar een andere widget voor, die prima werkte maar het inmiddels niet meer zo goed doet. RSVP is vanaf nul geschreven, dus ik kan hem werkend houden en hij ziet eruit zoals ik dat wil.",
            WhyHeading: "Waarom ik het gemaakt heb",
            Facts:
            [
                new("Draait op", "Android 12 of nieuwer"),
                new("Aan de slag", "De [APK]{Het bestand waarmee je een Android-app installeert.} op GitHub"),
                new("Internettoegang", "Geen"),
            ],
            Features:
            [
                new(
                    "Vandaag, morgen, enzovoort",
                    "De widget toont vandaag en de komende twee weken, maar minder dagen kan ook, of juist meer. Tik op een afspraak om hem te openen.",
                    [new("events.webp", "De widget in de RSVP-look: een lijst met afspraken voor vandaag, morgen en de dagen erna, waarvan er één nog 1 uur en 15 minuten duurt", 720, 1504)]),
                new(
                    "Instellingen op de widget zelf",
                    "Elke widget heeft zijn eigen instellingen, en een wijziging zie je meteen. Met één tik ga je langs filters met een label, zoals \"Me\" en \"Work\".",
                    [new("edit-look.webp", "Het instellingenpaneel onder de widget, met de acht looks", 720, 1531)]),
                new(
                    "Van één rij tot het hele scherm",
                    "De lijst past zich aan de ruimte aan die je hem geeft. Gaat het je alleen om vandaag, dan is er een tweede widget die precies dat laat zien, met één regel per afspraak.",
                    [new("sizes.webp", "Kleine en smalle versies van de widget naast elkaar", 720, 1478)]),
                // The pictures are in the order of the names in the text.
                new(
                    "Acht looks",
                    "RSVP, Synth, Classic, Sunset, Ticket, Board, Material en Metro. Met een schuifregelaar gaat de achtergrond van de widget van helemaal doorzichtig tot bijna dicht.",
                    [
                        new("events-rsvp.webp", "De RSVP-look: Synth in de kleuren van het logo", 720, 1060),
                        new("events-synth.webp", "De Synth-look: kaarten met een gloeiende rand", 720, 1060),
                        new("events-classic.webp", "De Classic-look: gewone grijze kaarten zonder rand", 720, 1060),
                        new("events-sunset.webp", "De Sunset-look: pruimkleurige kaarten met een rand van oranje naar roze", 720, 1060),
                        new("events-ticket.webp", "De Ticket-look: witte papieren kaartjes met een strook voor de tijd", 720, 1060),
                        new("events-board.webp", "De Board-look: een vertrekbord met gele tijden", 720, 1060),
                        new("events-material.webp", "De Material-look: afgeronde kaarten in de kleuren van je achtergrond", 720, 1060),
                        new("events-metro.webp", "De Metro-look: platte, vierkante tegels, blauw voor vandaag", 720, 1060),
                    ]),
            ],
            How:
            [
                new("Geen internettoegang", "RSVP mag je agenda's lezen en exacte alarmen zetten, en verder niks, dus hij kan ook niks vanaf je telefoon versturen of je afspraken aanpassen."),
                new("Hij tekent alleen als er iets verandert", "Alleen als een afspraak begint of eindigt, om middernacht, als er iets in je agenda verandert, en zolang er een afspraak bezig is, waarbij hij als je wilt de resterende tijd in minuten toont."),
                new("Kotlin, zonder extra libraries", "Hij gebruikt het widgetsysteem dat al in Android zit, dus de hele app is maar zo'n 0,4 MB."),
            ],
            PictureNote: null,
            Example: null),
        NetWorth: new(
            Slug: "networth",
            Name: "NetWorth",
            Logo: "networth.svg",
            GitHub: "https://github.com/RMWMStevens/NetWorth",
            What: "Een desktopapp die de financiële situatie van een huishouden op één plek laat zien: wat er is, wat er binnenkomt, waar het heen gaat en wat er verandert. Hij leest de bestanden die je bij je bank downloadt, verdeelt de betalingen over categorieën en zet het resultaat in grafieken en tabellen, voor één persoon of voor het hele huishouden.",
            Why: "Mijn geld staat op meerdere bank- en beleggingsrekeningen, en geen daarvan laat het hele plaatje zien. Dit soort analyses doe ik liever zelf, zonder het risico dat iemand er met mijn gevoelige gegevens vandoor gaat, dus NetWorth gaat nooit online en alles wat erin staat blijft versleuteld op mijn eigen pc.",
            WhyHeading: "Waarom ik het gemaakt heb",
            Facts:
            [
                new("Draait op", "Windows"),
                new("Aan de slag", "Vanuit de code op GitHub"),
                new("Talen", "Engels en Nederlands"),
            ],
            PictureNote: "De mensen en bedragen op deze afbeeldingen zijn verzonnen.",
            Features:
            [
                new(
                    "Het hele plaatje op één scherm",
                    "Je vermogen per maand, met rekeningen, spaargeld, beleggingen, het huis en de hypotheek.",
                    [new("nl/overview.webp", "Het overzichtsscherm, met het vermogen per maand in een grafiek", 3360, 2020)]),
                new(
                    "Waar het geld blijft",
                    "Uitgaven per categorie, naast de 12 maanden ervoor. De betalingen achter elk bedrag staan er ook bij, dus \"waar is het allemaal gebleven\" is dan eindelijk beantwoord!",
                    [new("nl/spending.webp", "Het scherm met uitgaven, met een bedrag per categorie", 3360, 2356)]),
                new(
                    "Vaste lasten, door de app gevonden",
                    "Hij vindt de betalingen die steeds terugkomen, telt ze op per maand en per jaar, en laat het zien als er iets duurder is geworden. Zo zie je de verschillen echt, in plaats van dat het bij een knagend vermoeden blijft.",
                    [new("nl/fixed-costs.webp", "Het scherm met vaste lasten, met de kosten per maand en per jaar", 3360, 2020)]),
                new(
                    "Regels sorteren de betalingen",
                    "Bij elke betaling staat waarom die in zijn categorie zit. Klopt dat niet, dan kun je het verbeteren, voor één betaling of voor alles van die winkel.",
                    [new("nl/transactions.webp", "Het scherm met transacties, met een categorie bij elke betaling", 3360, 2020)]),
            ],
            How:
            [
                new("Hij gaat nooit online", "De app maakt geen netwerkverbinding, en er is een test die faalt zodra de code een onderdeel van .NET gebruikt dat dat wel zou kunnen."),
                new("Versleuteld op schijf", "Alle gegevens staan in één versleutelde database. Windows opent hem als ik inlog, en lukt dat een keer niet, dan heb ik nog een herstelsleutel op papier."),
                new("C#, .NET en Avalonia", "Hij is [vooraf gecompileerd]{Al vóór het uitbrengen omgezet in instructies voor de processor.} naar machinecode, dus hij start snel. De schermen zijn gemaakt met [Avalonia](https://avaloniaui.net/), een toolkit voor desktopapps."),
            ],
            Example: null),
        WindowsInstallAutomation: new(
            Slug: "windowsinstallautomation",
            Name: "WindowsInstallAutomation",
            Logo: "windows-install-automation.svg",
            GitHub: "https://github.com/RMWMStevens/WindowsInstallAutomation",
            What: "Een script dat een verse Windows-pc inricht. Het installeert de apps die jij kiest, verwijdert de apps waar je nooit om hebt gevraagd, en zet betere instellingen neer. Het stelt eerst al zijn vragen en doet de rest daarna vanzelf, dus jij kunt koffie gaan halen.",
            Why: "Een pc met de hand inrichten is een hoop geklik, en een Windows-update zet daarna vrolijk terug wat je net had verwijderd. Met dit script gaat het elke keer hetzelfde, en is er weer iets teruggekomen, dan draai ik het gewoon nog een keer. Het is er niet alleen voor mij: standaard krijg je veilige, algemene instellingen, mijn eigen voorkeuren zet je er zelf bij aan, en met een [dry run]{Je ziet wat er zou veranderen, en er verandert niets.} probeer je het eerst uit.",
            WhyHeading: "Waarom ik het gemaakt heb",
            Facts:
            [
                new("Draait op", "Windows 11, of Windows 10 22H2"),
                new("Aan de slag", "Eén regel in PowerShell"),
                new("Licentie", "MIT"),
            ],
            Features:
            [
                new(
                    "Kies je apps",
                    "De apps staan in een menu, in groepen, vooral op basis van wat mijn vrienden of ik zelf zouden willen. Je kiest ze per nummer, per reeks of een hele groep in één keer, en het script installeert ze voor je.",
                    [new("app-menu.webp", "Het appmenu in PowerShell, met genummerde apps in groepen", 1500, 1269)]),
                new(
                    "Jij bepaalt wat er verandert",
                    "Welke apps weg mogen, welke algemene instellingen anders moeten, welke privacy je terugpakt en of je mijn smaak overneemt: voor alles krijg je een vraag. De algemene staan standaard op ja en wat minder veilig of gewenst is op nee, dus je maakt niet snel iets stuk.",
                    [new("questions.webp", "De vragen van het script, met de antwoorden", 1500, 1089)]),
                new(
                    "Proberen zonder iets te veranderen",
                    "Begin met een dry run. Een echte run maakt eerst een [herstelpunt]{Een bewaarde toestand van Windows waar je naar terug kunt.}, en het script kan zijn instellingen ook weer terugzetten.",
                    [new("dry-run.webp", "Een dry run die opsomt wat het script zou veranderen", 1500, 1119)]),
            ],
            Example: new(
                "Dit is een dry run, vanuit PowerShell.",
                "& ([scriptblock]::Create((irm https://rapps.dev/run-wia))) -WhatIf"),
            How:
            [
                new("Op Windows, met Windows", "Het draait in [Windows PowerShell 5.1]{Een programma voor commando's dat standaard in Windows zit.}, en haalt de apps bij [winget](https://learn.microsoft.com/nl-nl/windows/package-manager/winget/), de standaard [package manager]{Een tool die programma's voor je installeert en bijwerkt.} van Windows."),
                new("Je kunt het nog een keer draaien", "Het onthoudt je antwoorden van de vorige keer, vergelijkt, en verandert alleen wat er deze keer anders is."),
                new("De keuzes zijn data", "Apps en instellingen staan in lijsten, los van de code, dus je past ze makkelijk aan je eigen smaak aan."),
            ],
            PictureNote: null),
        HealthPortal: new(
            Slug: "tnhealthportal",
            Name: "TN.HealthPortal",
            Icon: IconName.Clipboard,
            GitHub: "https://github.com/RMWMStevens/TN.HealthPortal",
            What: "Een webportaal voor [Topigs Norsvin](https://topigsnorsvin.com/nl), een varkensfokkerijbedrijf. De gezondheidsgegevens van boerderijen staan er op één plek: de ziektestatus, en de protocollen voor vaccineren en ontwormen. Dierenartsen zoeken er boerderijen op en vullen protocollen aan.",
            WhyHeading: "Waarom we het gemaakt hebben",
            Why: "Aan gezondheidsgegevens heb je pas iets als iedereen ze op dezelfde manier opschrijft, en dat gaat zelden vanzelf. Het portaal zet ze in één vaste vorm, zodat een dierenarts en een analist er hetzelfde in lezen. We hebben het met z'n tweeën gebouwd, als schoolproject aan de [HAN](https://www.han.nl/).",
            Facts:
            [
                new("Draait in", "De browser"),
                new("Code", "Op GitHub"),
                new("Gemaakt", "2022 - 2023, aan de HAN"),
            ],
            PictureNote: "De boerderijen op deze afbeeldingen zijn verzonnen.",
            Features:
            [
                new(
                    "De boerderijen van een dierenarts",
                    "Dierenartsen zien hun eigen boerderijen, landen en regio's. Met één knop zie je de boerderijen waarvan de protocollen ouder zijn dan een jaar.",
                    [new("farm-list.webp", "Een lijst met twaalf verzonnen boerderijen", 1920, 1179)]),
                new(
                    "Eén pagina per boerderij",
                    "Adres, soorten productie, ziektestatus en geschiedenis staan bij elke boerderij op dezelfde plek, en er is een gezondheidsrapport als pdf.",
                    [new("farm.webp", "De pagina van één boerderij, met de ziektestatus", 1920, 1185)]),
                new(
                    "Protocollen in één vorm",
                    "Vaccinatie- en ontwormingsschema's hebben overal dezelfde kolommen, en een dierenarts voegt een regel toe met een bekend product of een nieuw.",
                    [new("vaccination-protocol.webp", "Het vaccinatieprotocol van een boerderij als tabel", 1920, 1067)]),
            ],
            How:
            [
                new("C# van voor tot achter", "Blazor WebAssembly in de browser, een ASP.NET Core-API erachter, en SQL Server via Entity Framework."),
                new("In lagen", "De schermen, de API, de regels en de data zijn aparte projecten, dus elk deel heeft zijn eigen taak."),
            ],
            Example: null),
        ScreenDimmer: new(
            Slug: "screendimmer",
            Name: "ScreenDimmer",
            Logo: "screendimmer.svg",
            GitHub: "https://github.com/RMWMStevens/ScreenDimmer",
            What: "Een kleine [tray-app]{Een app die als klein icoontje naast de klok staat.} voor mensen met meer dan één monitor op Windows. Dubbelklik erop en elk scherm behalve het hoofdscherm wordt zwart, dubbelklik nog een keer en ze zijn er weer. De schermen blijven aan, dus je vensters blijven staan waar ze stonden. Perfect voor tijdens een film of een game in het donker.",
            Why: "Jarenlang gebruikte ik [DisplayFusion](https://www.displayfusion.com/) alleen hiervoor. Dat kan veel meer dan ik nodig had, dus bij elke nieuwe installatie zette ik dat allemaal uit, en toch gebruikte het nog honderden megabytes aan [RAM]{Het werkgeheugen van de computer, voor wat er nu openstaat.}. Uiteindelijk heb ik een app gemaakt die precies dat ene doet wat ik wilde, en bijna geen geheugen gebruikt.",
            WhyHeading: "Waarom ik het gemaakt heb",
            Facts:
            [
                new("Draait op", "Windows"),
                new("Aan de slag", "Uitpakken en starten"),
                new("Gemaakt met", "C#"),
            ],
            Features:
            [
                new(
                    "Alleen je hoofdscherm blijft over",
                    "Dubbelklik op het icoon in de tray, of druk op Ctrl en de decimaaltoets van het numerieke toetsenblok. Wil je dat hij met Windows mee start, zet de app dan in de map Opstarten.",
                    [new("before-after.svg", "Tekening: twee schermen die allebei aan staan, en dezelfde twee schermen met het tweede op zwart", 960, 220)]),
            ],
            How:
            [
                new("Eén zwart venster per scherm", "Hij legt over elk van de andere schermen een zwart venster dat bovenop blijft, en dat uit je taakbalk en je Alt+Tab wegblijft."),
                new("Geen hoofdvenster", "De app is een icoon in de tray en een paar kleine classes in C#, zonder afhankelijk te zijn van packages van anderen."),
            ],
            PictureNote: null,
            Example: null),
        MusiKeys: new(
            Slug: "musikeys",
            Name: "MusiKeys",
            Logo: "musikeys.svg",
            GitHub: "https://github.com/RMWMStevens/MusiKeys",
            Release: "https://github.com/RMWMStevens/MusiKeys/releases/latest",
            What: "Een pianospel voor Android: tik op de vallende tegels op het ritme van bekende pianomuziek. Niks nieuws; het is hetzelfde idee als andere apps die je al kent, maar deze keer zonder alles waar je nooit om hebt gevraagd. Negen liedjes staan vanaf het begin open, en de rest verdien je alleen door te spelen.",
            Why: "Ik heb het in eerste instantie voor mijn partner gemaakt, die er klaar mee was dat dit spel niet te spelen viel zonder steeds onderbroken of geërgerd te worden. MusiKeys is een eigen spel: de look, de nootpatronen en de manier waarop liedjes opengaan zijn zelf bedacht, dus er is niets overgenomen van een ander spel.",
            WhyHeading: "Waarom ik het gemaakt heb",
            Facts:
            [
                new("Draait op", "Android 12 of nieuwer"),
                new("Aan de slag", "De [APK]{Het bestand waarmee je een Android-app installeert.} op GitHub"),
                new("Internettoegang", "Geen"),
            ],
            Features:
            [
                new(
                    "Jij speelt de melodie",
                    "Tik op een tegel als hij de rode lijn raakt, overal in zijn kolom. Een akkoord speelt al zijn noten met één tik. Een gemiste tegel of een verkeerde tik beëindigt het liedje.",
                    [new("playing.webp", "Een liedje aan de gang: tegels vallen in vier kolommen naar de rode lijn toe", 720, 1600)]),
                new(
                    "Verdien liedjes door te spelen",
                    "Negen liedjes staan vanaf het begin open, en de app bewaart je beste resultaat van elk. Met elke 3 sterren open je nog een liedje naar keuze, en je kunt een liedje eerst beluisteren voor je het kiest.",
                    [new("songs.webp", "De liedjeslijst, met de sterren van elk liedje en een knop om een nieuw liedje te kiezen", 720, 1600)]),
                new(
                    "Zet hem naar je hand",
                    "Je stelt de snelheid van het liedje in (Langzaam, Normaal of Snel) en de timing. Ook de hoogte van de rode lijn kies je zelf, zodat hij zit waar je duimen het prettigst liggen.",
                    [new("settings.webp", "De instellingen, met de snelheid van het liedje, de hoogte van de rode lijn en de timing", 720, 1600)]),
            ],
            How:
            [
                new("Helemaal geen permissies", "De app vraagt niks op je telefoon, en zijn build faalt zodra er een permissie bij komt (ook als die via een library meekomt)."),
                new("Kotlin en C++", "De menu's zijn Kotlin, en het geluid en de vallende tegels zijn C++: [Oboe](https://github.com/google/oboe) voor het geluid en OpenGL ES voor het tekenen. Zo klinkt een tik met zo min mogelijk vertraging."),
                new("Je beste resultaten blijven bewaard", "De app bewaart je beste resultaat van elk liedje, en een nieuwe telefoon die je vanuit de oude instelt, neemt je resultaten en vrijgespeelde liedjes mee."),
            ],
            PictureNote: null,
            Example: null),
        UndimOled: new(
            Slug: "undimoled",
            Name: "UndimOLED",
            Logo: "undimoled.svg",
            GitHub: "https://github.com/RMWMStevens/UndimOLED",
            Release: "https://github.com/RMWMStevens/UndimOLED/releases/latest",
            What: "Een kleine [tray-app]{Een app die als klein icoontje naast de klok staat.} voor Windows, voor [OLED]{Een scherm waarin elke pixel zelf licht geeft, dus zwart is echt zwart.}-monitoren die zichzelf dimmen terwijl je werkt. Hij toont af en toe een zwakke witte flits, zodat de monitor ziet dat het beeld verandert. Of dat het volgende dimmen voorkomt, is niet bewezen. In het menu van het tray-icoon kies je de helderheid, van 3% tot 10% wit, en hoe vaak hij flitst, elke 1 tot 5 minuten. De standaardwaarden zijn 4% en elke 2 minuten.",
            Why: "Mijn eigen OLED-monitor, een Philips Evnia 42M2N8900, wordt vanzelf donkerder als ik een tijdje in kleine vensters werk, en geen instelling in het [OSD]{Het eigen instellingenmenu van de monitor, via de knoppen.} houdt dat tegen. Een felle website openen bracht de helderheid terug, dus heb ik iets gemaakt dat dat voor me doet, maar dan veel minder zichtbaar. Ik heb het voor mijn eigen monitor gemaakt, dus op de jouwe is misschien een andere helderheid nodig, of werkt er geen enkele.",
            WhyHeading: "Waarom ik het gemaakt heb",
            Facts:
            [
                new("Draait op", "Windows"),
                new("Aan de slag", "Eén .exe op GitHub, zonder installatie"),
                new("Internettoegang", "Geen"),
            ],
            Features:
            [
                new(
                    "Een korte, zwakke flits",
                    "Op mijn Philips Evnia 42\" OLED was 4% wit de zwakste flits die de helderheid terugbracht. 3% was niet genoeg, maar op een andere monitor kunnen de instellingen net iets anders zijn. Probeer de laagste combinatie van helderheid en frequentie in te stellen waarmee je het gewenste resultaat houdt. Elke flits maakt het hele scherm kort en zwak wit, dus gebruik de app niet als je gevoelig bent voor flitsen.",
                    [new("dim-and-bright.svg", "Tekening: een scherm dat gedimd is, en hetzelfde scherm weer op volle helderheid", 960, 576)]),
                new(
                    "Instellen via het tray-menu",
                    "Een klik op het tray-icoon opent het menu. \"Brightness\" biedt 3% tot 10% wit, \"Frequency\" 1, 2, 3, 4 of 5 minuten, en \"Flash\" bepaalt hoelang één flits duurt: \"Shortest\", \"Short\", \"Normal\", \"Long\" of \"Longest\". \"Start with Windows\" start de app bij elke aanmelding als je het aanvinkt, en \"Exit\" stopt hem. Kies je een helderheid, dan flitst het scherm meteen, zodat je ziet hoe fel de flits wordt. Kies je een flitsduur, dan flitst het scherm meteen met die duur.",
                    [new("tray-menu.svg", "Tekening: het menu van het tray-icoon, met de lijst van Brightness open en 4% gekozen", 960, 576)]),
            ],
            How:
            [
                new("Games en films laat hij met rust", "Hij flitst niet als een game, een video of een andere app het hele scherm vult, op een vergrendelde pc, of na 5 minuten zonder muis of toetsenbord. Na een app op volledig scherm begint het wachten opnieuw, dus de eerste flits komt één heel interval nadat je eruit gaat; hij komt nooit meteen als je uit een game alt-tabt. Een game in een gewoon venster ziet eruit als elk ander programma, dus daar flitst hij wel. Hij gebruikt alleen het hoofdscherm."),
                new("Een vloeiende fade", "Elke witte flits fadet in en uit. Vaag wit heeft maar een paar helderheidsniveaus, dus elke pixel krijgt een net iets andere dekking. In een test met 3% wit en de normale flitsduur werden het op mijn scherm 103 kleine sprongen in plaats van 14 grote."),
                new("Geen trucjes", "Hij vraagt Windows welk venster voorop staat en wanneer je voor het laatst de muis of het toetsenbord gebruikte: geen driver, geen nagebootste invoer, en hij opent geen andere programma's. Het is C#, gecompileerd tot één .exe van zo'n 1,2 MB."),
                new("Inbranden is je eigen risico", "Je monitor dimt om zichzelf tegen [inbranden]{Een vage schim die achterblijft als hetzelfde beeld te lang blijft staan.} te beschermen. Deze app werkt dat tegen zolang je de pc gebruikt, dus dat risico is voor jou. *Gebruik dit alleen als je goed op je helderheid en stilstaande beelden let!*"),
            ],
            PictureNote: null,
            Example: null));

    /// <summary>The app pages in the language of the page.</summary>
    public static AppPagesTexts For(Language language) => language == Language.Dutch ? Dutch : English;

    // The English pages, for the tests and for Profile's English texts.
    public static AppPage Rsvp => English.Rsvp;

    public static AppPage NetWorth => English.NetWorth;

    public static AppPage WindowsInstallAutomation => English.WindowsInstallAutomation;

    public static AppPage HealthPortal => English.HealthPortal;

    public static AppPage ScreenDimmer => English.ScreenDimmer;

    public static AppPage MusiKeys => English.MusiKeys;

    public static AppPage UndimOled => English.UndimOled;

    public static IReadOnlyList<AppPage> All => English.All;
}
