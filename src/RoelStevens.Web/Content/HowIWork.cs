namespace RoelStevens.Web.Content;

/// <summary>
/// The texts of the pages about how I work, and of their rows on the home page, in English and in
/// Dutch. Edit this file to update them; a changed text changes in both languages.
/// </summary>
/// <remarks>
/// The AI page says who designs, builds, reviews and merges. When that changes, change the page.
/// </remarks>
public static class HowIWork
{
    // The repo the AI page links to, in its title, its button and its row: once here, so they cannot drift apart.
    private const string AiRepoName = "RS.AI-template";
    private const string AiRepo = "https://github.com/RMWMStevens/RS.AI-template";

    private static readonly HowIWorkTexts English = new(
        Ai: new(
            Path: "/ai",
            Icon: IconName.Chip,
            Title: $"How I build with [(RS.)AI]({AiRepo})",
            Repo: new(AiRepoName, IconName.GitHub, AiRepo),
            Description: "I set up RS Autopilot as orchestration: I describe, design, decide, and then it automates. Claude Code and Vibe write most of the code, do the first rounds of testing, and check if the build matches the designs. There's built-in self-improvement, automatic maintenance, and security patching.",
            About:
            [
                new("What it is", "RSipe, RSVP, NetWorth and this site are built with two AI coding tools: [Claude Code](https://claude.com/product/claude-code) from Anthropic and [Vibe](https://mistral.ai/products/vibe/) from Mistral. They write most of the code. I designed a [pipeline]{A fixed chain of steps that runs one after the other.} around them that takes an idea all the way to a working app, and most of its steps run without me sitting next to them."),
                new("What I do", "I decide what gets built and what doesn't. I also pick the designs, answer the questions, set the rules for speed, security and privacy, and run the server it ends up on. The AI types a lot faster than I do, but I still decide what's good enough."),
            ],
            Groups:
            [
                new("Only for my own projects",
                [
                    new("Here", "I only work this way on my hobby and personal projects, because when something goes wrong there, I'm the one who fixes it."),
                    new("At work", "At work I do it the traditional way: nothing [merges]{Adding a change to the main version of the code.} by itself, and every [deploy]{Putting a new version live on the server.} is planned well, every time. Letting a pipeline merge is a choice I make for my own projects only."),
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
            ]),
        Ethos: new(
            Path: "/ethos",
            Icon: IconName.Blocked,
            Title: "Ethos: No ads, no catch",
            Description: "What my apps are all about, what will *never* bother you about them, why everything has to be fast, and where it all runs.",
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
                    new("Hardware", "I pick my hardware the same way. My [NAS]{The storage box for my files.} has only [SSDs]{Fast storage without moving parts.} in it, and my home server is just an [Intel NUC]{A computer you can hold in one hand.} (13th gen). Both are very quiet and sip power. So fast doesn't have to mean a jet engine under your desk."),
                ]),
                new("Hosted by me, since 2020",
                [
                    new("My own server", "This site and RSipe run on a [VPS]{A virtual private server: a rented part of a bigger computer in a data centre.} that I rent and look after myself: the setup, the updates and the security. I've done that since 2020."),
                    new("Not only for me", "I also host a few websites of other people. I didn't build those, but I did help with them."),
                    new("Why I do it myself", "I like knowing how it works, all the way down. It does mean that when something is slow or broken, I can't point at anyone else."),
                ]),
            ]),
        AiStepsHeading: "From idea to app",
        NeverHeading: "What you'll never find in my apps",
        NeverNote: "This site plays by the same rules: no ads, no cookies and no trackers.",
        AiFact1: new("Designs", "Me, with Claude Code"),
        AiFact2: new("Builds", "Vibe first, else Claude Code"),
        AiFact3: new("Has the last word", "Me"),
        AiStep1: new("Me", "The idea", "I write down what I want and why, because the pipeline starts nothing new by itself. Bugs are the exception: those go first."),
        AiStep2: new("Claude Code and me", "The design", "Claude Code reads the code that's already there, works out what the idea touches, and asks me what only I can decide. When there's something to look at I get [mockups]{Pictures of how a screen will look, made before it is built.} first, and I send back what I don't like."),
        AiStep3: new("Vibe or Claude Code", "The build", "Vibe goes first: it makes a plan, writes the code and the tests, and runs them, all in its own copy of the project. When a job isn't for Vibe, or Vibe is at its limit, Claude Code builds it."),
        AiStep4: new("Vibe or Claude Code", "The review", "A new session reads the whole change and looks for mistakes. It didn't write the code, so it has no reason to be nice about it. What it finds gets fixed, and fixes in the code get another look."),
        AiStep5: new("The pipeline", "The merge", "A change goes in when the review is done and the tests pass. In those of my own projects where I allow it, the pipeline does that by itself, and in the others it waits for me."),
        AiStep6: new("The pipeline", "The check afterwards", "After a change to a website, the pipeline keeps an eye on the live site for half an hour. If something breaks, it's set to put the old version back first and look for the cause second."),
        Never1: new("No ads", "Not in the app, not in your mail, and not \"just one small banner\" either."),
        Never2: new("No micro-transactions", "No coins, no gems, no packs. There's nothing to buy inside."),
        Never3: new("No paywalls", "If something is locked, you open it by making progress in the app, never by paying. I don't build something and then switch it off until you pay."),
        Never4: new("No subscriptions", "No trial that quietly turns into a monthly bill."));

    private static readonly HowIWorkTexts Dutch = new(
        Ai: new(
            Path: "/ai",
            Icon: IconName.Chip,
            Title: $"Hoe ik bouw met [(RS.)AI]({AiRepo})",
            Repo: new(AiRepoName, IconName.GitHub, AiRepo),
            Description: "Ik heb RS Autopilot opgezet die alles aanstuurt: ik beschrijf, ontwerp en beslis, en daarna gaat het automatisch. Claude Code en Vibe schrijven de meeste code, doen de eerste testrondes en controleren of het resultaat klopt met de ontwerpen. Zelfverbetering, automatisch onderhoud en beveiligingsupdates zitten er ook in.",
            About:
            [
                new("Wat het is", "RSipe, RSVP, NetWorth en deze site zijn gebouwd met twee AI-tools: [Claude Code](https://claude.com/product/claude-code) van Anthropic en [Vibe](https://mistral.ai/products/vibe/) van Mistral. Die schrijven de meeste code. Daaromheen heb ik een [pipeline]{Een vaste reeks stappen die na elkaar worden uitgevoerd.} ontworpen die een idee helemaal tot een werkende app brengt, en bij de meeste stappen hoef ik er niet naast te zitten."),
                new("Wat ik doe", "Ik beslis wat er gebouwd wordt en wat niet. Ook kies ik de ontwerpen, beantwoord ik de vragen, stel ik de regels op voor snelheid, beveiliging en privacy, en beheer ik de server waar het op komt te staan. AI typt een stuk sneller dan ik, maar of iets goed genoeg is, bepaal ik nog steeds zelf."),
            ],
            Groups:
            [
                new("Alleen voor mijn eigen projecten",
                [
                    new("Hier", "Zo werk ik alleen aan mijn hobby- en privéprojecten, want gaat daar iets mis, dan ben ik zelf degene die het mag oplossen."),
                    new("Op mijn werk", "Op mijn werk doe ik het op de traditionele manier: daar [merget]{Een wijziging in de hoofdversie van de code opnemen.} niks vanzelf en wordt elke [deploy]{Een nieuwe versie live zetten op de server.} goed gepland, elke keer weer. Een pipeline laten mergen is een keuze die ik alleen voor mijn eigen projecten maak."),
                ]),
                new("Waarom twee tools",
                [
                    new("Claude Code denkt", "Die maakt de ontwerpen, stelt de vragen en houdt het overzicht. Een fout in het ontwerp kost het meest, dus daar wil ik het sterkste model."),
                    new("Vibe bouwt", "Met een goed ontwerp is bouwen vooral een kwestie van doen. Ik heb ze daar allebei op uitgeprobeerd, en Vibe deed het voor een fractie van de kosten, terwijl er in de reviews ongeveer evenveel te verbeteren viel."),
                    new("Eén ervan is Europees", "Mistral is een Europees bedrijf, en ik vind het wel prettig om naast een Amerikaanse tool ook een Europese te hebben."),
                    new("Minder wachten", "Zit een van de twee aan zijn limiet, dan kan de ander door, want ze volgen allebei dezelfde regels. Die staan op één plek."),
                ]),
                new("Hij onderhoudt zichzelf",
                [
                    new("Leren van fouten", "De pipeline houdt bij wat hij zelf fout deed, en wanneer ik hem moest corrigeren. Af en toe laat ik hem onze laatste sessies teruglezen, en dan komt hij met een genummerde lijst van aanpassingen aan zijn eigen regels. Daar kies ik de goede uit."),
                    new("Automatisch onderhoud", "Als het werk klaar is, loopt hij met een frisse blik nog eens door alles wat er sinds de vorige keer bij is gekomen. Kleine dingen lost hij op, met de grote komt hij naar mij. Updates van de packages in mijn apps gaan er ook in, maar pas als ze door de controles zijn."),
                ]),
                new("Snel, veilig en beveiligd",
                [
                    new("Snel", "Er lopen meerdere klussen naast elkaar, elk in een eigen kopie van het project. De apps zelf moeten ook snel blijven, dus start er eentje trager op door een wijziging, dan wordt dat opgelost voordat die erin gaat."),
                    new("Veilig", "Voordat de AI een bestand aanpast of een commando uitvoert, lopen er controles, en die houden dingen tegen zoals het weggooien van werk dat nog niet is opgeslagen. De sessie die iets bouwt, is ook nooit de sessie die het live zet."),
                    new("Beveiligd", "Dezelfde controles letten op wachtwoorden, sleutels en persoonsgegevens op plekken waar die niet horen. En een vraag over geld, privacy, data verwijderen of de live server wacht altijd op mij, hoe zeker de AI ook van zichzelf is."),
                ]),
            ]),
        Ethos: new(
            Path: "/ethos",
            Icon: IconName.Blocked,
            Title: "Ethos: Geen reclame, geen kleine lettertjes",
            Description: "Waar het bij mijn apps om draait, waar ze je *nooit* mee lastigvallen, waarom alles snel moet zijn, en waar het allemaal op draait.",
            About:
            [
                new("Waarom", "Ik haat reclame. Niet \"een beetje irritant\", maar haat. De banner die er eerder is dan de pagina, de video waar niemand om vroeg, de winkel die een week achter je aan loopt omdat je naar één paar schoenen hebt gekeken. Ik wil het niet op mijn eigen scherm, dus ik ga het ook niet op dat van jou zetten."),
                new("Wat je krijgt", "Precies wat ik beschrijf. Staat hier dat een app iets doet, dan doet hij dat, en er zit geen tweede plan achter om aan je te verdienen."),
            ],
            Groups:
            [
                new("Snel, in software en in hardware",
                [
                    new("Software", "Ik ben zo een avond kwijt aan iets dat al snel genoeg was. De tijd die je op een computer zit te wachten krijg je niet terug, en het meeste wachten is nergens voor nodig."),
                    new("Hardware", "Mijn hardware kies ik net zo. In mijn [NAS]{Het kastje waar mijn bestanden op staan.} zitten alleen [ssd's]{Snelle opslag zonder bewegende delen.}, en mijn thuisserver is gewoon een [Intel NUC]{Een computer die je in één hand houdt.} (13e generatie). Ze zijn allebei heel stil en gebruiken weinig stroom. Snel hoeft dus niet te betekenen dat er een straalmotor onder je bureau staat."),
                ]),
                new("Zelf gehost, sinds 2020",
                [
                    new("Mijn eigen server", "Deze site en RSipe draaien op een [VPS]{Een virtuele server: een gehuurd stuk van een grotere computer in een datacenter.} die ik huur en zelf beheer: de inrichting, de updates en de beveiliging. Dat doe ik al sinds 2020."),
                    new("Niet alleen voor mezelf", "Ik host ook een paar websites van anderen. Die heb ik niet gebouwd, maar ik heb er wel aan meegeholpen."),
                    new("Waarom ik het zelf doe", "Ik wil graag weten hoe het werkt, tot het laatste schroefje. Het betekent wel dat ik niemand anders de schuld kan geven als er iets traag of stuk is."),
                ]),
            ]),
        AiStepsHeading: "Van idee naar app",
        NeverHeading: "Wat je nooit in mijn apps tegenkomt",
        NeverNote: "Voor deze site geldt hetzelfde: geen reclame, geen cookies en geen trackers.",
        AiFact1: new("Ontwerpt", "Ik, samen met Claude Code"),
        AiFact2: new("Bouwt", "Eerst Vibe, anders Claude Code"),
        AiFact3: new("Heeft het laatste woord", "Ik"),
        AiStep1: new("Ik", "Het idee", "Ik schrijf op wat ik wil en waarom, want de pipeline begint zelf nooit aan iets nieuws. Alleen bugs zijn een uitzondering: die gaan voor."),
        AiStep2: new("Claude Code en ik", "Het ontwerp", "Claude Code leest de code die er al is, zoekt uit wat het idee allemaal raakt en vraagt mij wat alleen ik kan beslissen. Valt er iets te zien, dan krijg ik eerst [mockups]{Schetsen van hoe een scherm eruit gaat zien, gemaakt voor het gebouwd wordt.}, en wat me niet bevalt gaat terug."),
        AiStep3: new("Vibe of Claude Code", "De bouw", "Vibe is als eerste aan de beurt: die maakt een plan, schrijft de code en de tests en draait ze, allemaal in een eigen kopie van het project. Is een klus niks voor Vibe, of zit Vibe aan zijn limiet, dan bouwt Claude Code het."),
        AiStep4: new("Vibe of Claude Code", "De review", "Een nieuwe sessie leest de hele wijziging en zoekt naar fouten. Die heeft de code niet zelf geschreven, dus er is geen reden om er aardig over te doen. Wat eruit komt wordt opgelost, en als daarvoor de code verandert, wordt ook dat weer nagekeken."),
        AiStep5: new("De pipeline", "De merge", "Een wijziging gaat erin als de review klaar is en de tests slagen. Bij de eigen projecten waar ik dat goed vind, doet de pipeline dat zelf, en bij de andere wacht hij op mij."),
        AiStep6: new("De pipeline", "De controle achteraf", "Na een wijziging aan een website houdt de pipeline de live site een half uur in de gaten. Gaat er iets stuk, dan moet hij eerst de oude versie terugzetten en pas daarna de oorzaak zoeken."),
        Never1: new("Geen reclame", "Niet in de app, niet in je mail en ook niet \"één klein bannertje\"."),
        Never2: new("Geen microtransacties", "Geen muntjes, geen edelstenen, geen pakketten. In de app valt niks te kopen."),
        Never3: new("Geen betaalmuur", "Zit er iets op slot, dan krijg je het open door verder te komen in de app, nooit door te betalen. Ik ga niet iets bouwen om het daarna uit te zetten tot je betaalt."),
        Never4: new("Geen abonnementen", "Geen proefperiode die stilletjes verandert in een maandelijkse rekening."));

    /// <summary>The texts of these pages in the language of the page.</summary>
    public static HowIWorkTexts For(Language language) => language == Language.Dutch ? Dutch : English;

    // The English texts, for the tests.
    public static StoryPage Ai => English.Ai;

    public static StoryPage Ethos => English.Ethos;

    public static string AiStepsHeading => English.AiStepsHeading;

    public static string NeverHeading => English.NeverHeading;

    public static string NeverNote => English.NeverNote;

    public static IReadOnlyList<TitledText> AiFacts => English.AiFacts;

    public static IReadOnlyList<PipelineStep> AiSteps => English.AiSteps;

    public static IReadOnlyList<TitledText> Never => English.Never;

    public static IReadOnlyList<StoryPage> All => English.All;
}
