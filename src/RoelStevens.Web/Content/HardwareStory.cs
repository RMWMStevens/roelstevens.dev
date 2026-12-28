namespace RoelStevens.Web.Content;

/// <summary>
/// The text and photos of the hardware page, in English and in Dutch. Edit this file to update it;
/// a changed text changes in both languages.
/// </summary>
/// <remarks>
/// Never say how much storage the home servers have, or how many drives.
/// </remarks>
public static class HardwareStory
{
    /// <summary>The English address of the page.</summary>
    public const string Path = "/hardware";

    private static readonly HardwareTexts English = new(
        Title: "Hardware: History & Efficiency",
        Description: "The computers I built and used since 2013, and why I want them small, quiet and fast.",
        About:
        [
            new("Where it started", "In elementary school I started to love computers: automating things, being really fast, getting things done. I also loved certain simple games, and told myself that one day I'd be making games or programs as well. In high school I met some like-minded people who taught me about hardware. I wanted to learn absolutely everything about how it all worked, so I did research, watched [Linus Tech Tips](https://www.youtube.com/@LinusTechTips), learned about the balance between performance and efficiency, and decided I wanted to build my own computer."),
            new("What I believe", "A computer should be small, quiet and easy on power, and still be fast. It took me one heavy, loud laptop and a few desktops to find that out. This exact philosophy made it into the software I build as well."),
        ],
        NowHeading: "What I use now",
        Now:
        [
            new("My desktop", "Ryzen 7 7800X3D and Radeon RX 6800 XT, both [undervolted]{Set to use less power, which keeps a chip cooler and quieter.}"),
            new("My laptop", "Microsoft Surface Laptop 7"),
            new("My home server", "[Intel NUC]{A small computer you can hold in one hand.} 13 Pro, with an SSD-only [NAS]{A box of drives that shares files over the home network.}"),
        ],
        PartsHeading: "The parts",
        Timelines:
        [
            new("Desktops",
            [
                new("around 2010", "The family computer", "In the work room",
                    "My parents had a computer in the work room, and the one before it had already been replaced because it was becoming unusable. The new one only had a CD-ROM drive, so I couldn't play Age of Empires II and Age of Mythology on it. Later we gave it a DVD drive, more memory and a 64-bit Windows to utilize it all. After that I bought a Sapphire Radeon HD 6870, which allowed me to finally play Sniper Elite V2 and Far Cry 3 at slightly-better-than-unplayable [FPS]{Frames per second: how many pictures you see each second.}.",
                    [],
                    [
                        new("Processor", "AMD Athlon II X2 240"),
                        new("Graphics", "Sapphire Radeon HD 6870, added later"),
                        new("Memory", "4 GB, later 8 GB"),
                        new("Windows", "7, 32-bit, later 7 Home Premium, 64-bit"),
                    ]),
                new("2013 – 2019", "Building my first PC from parts", "Core i5-3570K and Radeon HD 7970",
                    "In April 2013 I asked my parents if I could use some of my own money, earned by delivering papers every week, to build a computer. Surprisingly, they said \"Yes\", and I spent about €1200 on it: a lot of money for a 13-year-old! Soon after, it got an [SSD]{Fast storage without moving parts.} and another 8 GB of [RAM]{The computer's working memory, for what is open right now.}. I had AMD's fastest card at the time, which was just the coolest thing in the world for me. And it 'only' cost €366! Sadly, those days are now long past. In September 2016 I replaced the 7970 with an MSI GeForce GTX 1070 Armor 8 GB.",
                    [new("desk-2014.webp", "Two monitors, a keyboard and a headset on a white desk, with a dragon poster behind them", 1280, 775)],
                    [
                        new("Processor", "Intel Core i5-3570K"),
                        new("Graphics", "Sapphire Radeon HD 7970, 3 GB, later an MSI GeForce GTX 1070 Armor, 8 GB"),
                        new("Motherboard", "ASRock Z77 Extreme4"),
                        new("Memory", "Corsair Vengeance LP DDR3-1600, 8 GB, later 16 GB"),
                        new("Storage", "Western Digital hard disk, 1 TB, later also a Samsung 840 EVO SSD, 120 GB"),
                        new("Cooler", "Noctua NH-D14"),
                        new("Power supply", "Corsair TX650 V2, 650 W"),
                        new("Case", "CM Storm Enforcer"),
                        new("Drive", "LG GH24NS95, a DVD writer"),
                        new("Speakers", "Logitech Z320"),
                    ]),
                new("2019 – 2023", "My second PC, and a new setup!","Ryzen 7 3700X and Radeon RX 6800 XT",
                    "I used that PC for years, until in 2019 I built a replacement, together with an entirely new setup. This time I had three screens instead of two, and they were (eventually) mounted on a big arm. This was amazing for multi-tasking, and allowed me to have multiple Visual Studio (Code) windows open at once. The middle one was an ASUS ROG Swift PG278Q with a fast 144 Hz panel, so I could experience smoothness like I never had before! I later replaced it with an ASUS MG278Q, because that one supports [FreeSync]{AMD's way to keep screen and graphics card in step, so the picture doesn't tear.}, which works better with an AMD card. The GTX 1070 was carried over from the first PC at first, with plans to buy a new card when the 6000 series came out from AMD. That took much longer, as [crypto mining]{Using graphics cards to earn digital money, which made them scarce and pricey.} came back, so I only got my Radeon RX 6800 XT Nitro+ Special Edition in July 2022.",
                    [
                        new("desk-2019.webp", "Three screens on their own feet on a wooden desk, in 2019", 1280, 677),
                        new("desk-2021.webp", "The three screens in the dark, with one landscape running over all of them", 1280, 733),
                    ],
                    [
                        new("Processor", "AMD Ryzen 7 3700X"),
                        new("Graphics", "MSI GeForce GTX 1070 Armor, later a Sapphire Nitro+ Radeon RX 6800 XT SE"),
                        new("Motherboard", "ASRock X570 Taichi"),
                        new("Memory", "G.Skill Trident Z RGB DDR4-3200 CL14, 32 GB"),
                        new("Storage", "Samsung 980 Pro, 2 TB, and 840 EVO, 1 TB"),
                        new("Cooler", "Noctua NH-D14"),
                        new("Power supply", "Corsair AX760, 760 W"),
                        new("Case", "Fractal Design Meshify C"),
                        new("Screens", "ASUS PG278Q, later MG278Q, between two ASUS PB278Q"),
                        new("Keyboard and mouse", "Corsair K95 RGB Platinum and Logitech G502"),
                    ]),
                new("2023 – now", "My third PC: Smaller, faster, and now with OLED!","Ryzen 7 7800X3D and Radeon RX 6800 XT",
                    "Then I found the perfect setup for me: a small, power-efficient desktop and a big [OLED]{A screen where every pixel makes its own light, so black is truly black.} monitor, with a [KVM]{A switch that lets two computers share one screen, keyboard and mouse.} to go between my own desktop and my work laptop effortlessly. My search ended on an undervolted processor and graphics card, in a [Fractal Design Terra](https://www.fractal-design.com/products/cases/terra-series/terra/terra-graphite/) case of only 10.4 litres. The monitor blew me away with its deep blacks and even higher motion smoothness. The website you're looking at right now, and all of my recent projects, came from this actual setup!",
                    [
                        new("desk-2023.webp", "A small black case with a wooden edge next to a 42-inch OLED monitor", 1280, 1003),
                        new("desk-2025.webp", "The same computer and monitor on another desk, with a laptop next to them", 1280, 663),
                    ],
                    [
                        new("Processor", "AMD Ryzen 7 7800X3D, undervolted"),
                        new("Graphics", "Sapphire Nitro+ Radeon RX 6800 XT SE, undervolted"),
                        new("Motherboard", "ASRock B650E PG-ITX WiFi"),
                        new("Memory", "G.Skill Ripjaws S5 DDR5-6400, 32 GB"),
                        new("Storage", "Samsung 980 Pro, 2 TB"),
                        new("Cooler", "Noctua NH-L9a-AM5 chromax.black"),
                        new("Power supply", "Cooler Master V850 SFX Gold, 850 W"),
                        new("Case", "Fractal Design Terra"),
                        new("Screen", "Philips Evnia 42M2N8900, a 42-inch OLED"),
                        new("Keyboard and mouse", "Keychron K3 Max and HyperX Pulsefire Haste 2 Wireless"),
                    ]),
            ]),
            new("Laptops",
            [
                new("2015 – 2017", "First purchase, first mistake", "MSI GE62 2QC",
                    "For my study Embedded Systems Engineering I needed enough memory, processor and graphics power, so I asked my parents for an MSI gaming laptop. At no point did I enjoy using it. It was heavy, very cheaply built, made a lot of noise, and I was constantly struggling with the drivers of its graphics card. And even when the card did pick up a game, it still performed very poorly. Did I mention it was expensive as well?",
                    [],
                    [
                        new("Processor", "Intel Core i7-5700HQ"),
                        new("Graphics", "Nvidia GeForce GTX 960M"),
                        new("Memory", "8 GB"),
                        new("Storage", "SSD, 128 GB, and a hard disk, 1 TB"),
                        new("Screen", "15.6 inch"),
                    ]),
                new("2017 – 2021", "An Ultrabook believer for life", "Dell XPS 13 (2015) 9343, second-hand",
                    "That made me realise that for gaming and heavy work I should just use my desktop, and that my laptop should be thin, light and built well, with good battery life. This XPS 13 was much slower and much smaller, but it made me an Ultrabook believer for life. I later gave it to my little brother.",
                    [new("laptop-dell.webp", "A thin black Dell laptop on a wooden desk", 1037, 739)],
                    [
                        new("Processor", "Intel Core i7-5500U"),
                        new("Memory", "8 GB"),
                        new("Screen", "13.3 inch"),
                    ]),
                new("2021 – 2025", "Bought before the reviews", "Lenovo Yoga Slim 7 Carbon 14",
                    "Eventually the XPS with its 8 GB of RAM and [U-series dual-core]{A low-power processor with only two cores, made for thin laptops.} became too slow for my needs. I bought this Slim 7 Carbon before even watching a review, because the specs and the price were just *that* well-suited for me. You could even order it without Windows, which saved more than €100 if you could bring your own! Its built-in graphics even ran heavier games such as Forza Horizon 5! Sadly, after about four years it stopped turning on.",
                    [new("laptop-yoga.webp", "A light grey Lenovo laptop that runs Forza Horizon 5", 971, 876)],
                    [
                        new("Processor", "AMD Ryzen 7 5800U"),
                        new("Graphics", "AMD Radeon, built in"),
                        new("Screen", "14-inch OLED, 2880 x 1800, 90 Hz"),
                        new("Weight", "Less than 1.1 kg"),
                    ]),
                new("2025 – now", "The one I use now", "Microsoft Surface Laptop 7, second-hand",
                    "Small, sleek, well built, a great battery, and graphics that can handle a game: everything the MSI wasn't. It is the 266V version: the Intel Core Ultra 7 266V has 16 GB of memory [on the package]{Inside the processor's own casing, not as separate chips on the board.}, for high bandwidth and low energy usage. I specifically got the [x86-64]{The processor type that most Windows games and programs are made for.} version of the Microsoft Surface Laptop 7, because then I can still play games such as Command & Conquer Generals: Zero Hour reliably, while still enjoying amazing battery life and more than usable performance due to that Intel chip. The V series was by far my favorite from the 200-series chips. It also has a [Dbrand X-ray skin](https://dbrand.com/shop/skins/microsoft-surface-laptop-7-13-8-skins?design=xray-dark) on the back.",
                    [
                        new("surface-open.webp", "The open Microsoft Surface Laptop 7 on a wooden worktop, with this site on its screen", 1280, 964),
                        new("surface-skin.webp", "The lid of the Microsoft Surface Laptop 7 with an X-ray skin that shows its insides", 1280, 964),
                    ],
                    [
                        new("Processor", "Intel Core Ultra 7 266V"),
                        new("Memory", "16 GB"),
                        new("Storage", "SSD, 512 GB"),
                        new("Screen", "13.8 inch"),
                    ]),
            ]),
            new("Home servers",
            [
                new("2019 – 2021", "MSERVER", "ASRock DeskMini 310",
                    "A home server for game servers, family backups and a small media library, with some SSD storage and external hard drives wired up everywhere. The 'M' was for Media, as well as Minecraft!",
                    [new("server-deskmini.webp", "A small black computer and external drives between a lot of cables", 1000, 1142)],
                    [
                        new("Processor", "Intel Core i5-8400"),
                        new("Memory", "Corsair Vengeance DDR4-2666, 32 GB"),
                    ]),
                new("2021 – 2024", "RSERVER", "Ryzen 7 5700G, with 128 GB of memory",
                    "This beauty had room for internal drives and more SSDs, enough memory for everything I threw at it (which was cheap, at the time...), and cooling that made it dead quiet. Then some corruption crippled the processor, the motherboard and the memory. I have yet to understand how that happened, but it was before I had everything behind a [UPS]{A battery that catches power problems.}.",
                    [new("server-rserver.webp", "The inside of RSERVER: a motherboard with a tall cooler in a black case", 950, 1042)],
                    [
                        new("Processor", "AMD Ryzen 7 5700G"),
                        new("Motherboard", "MSI MAG B550M Mortar"),
                        new("Memory", "G.Skill Ripjaws V DDR4-3600, 128 GB"),
                        new("Cooler", "Noctua NH-U12S"),
                        new("Power supply", "Seasonic Prime Fanless PX-450, 450 W"),
                        new("Case", "Silverstone FARA H1M"),
                    ]),
                new("2024 – now", "LSERVER", "Intel NUC 13 Pro and an SSD-only NAS",
                    "A simple NUC that runs day and night in the low tens of watts, next to LSTORAGE, a NAS for SSDs. That was a Synology DS620slim first, with Samsung 870 QVO drives. Those aren't exactly meant for servers, because you can write less to them before they wear out, but I'd fill them once and then mainly read. Now it's an Asustor Flashstor 12 Pro Gen2, with two 10 Gbps network ports and room to grow. The 'L' is named after my (future) wife, and is also the size designation of the (potential) storage capacity!",
                    [
                        new("server-synology.webp", "The first NAS, a Synology that is hardly bigger than the phone in front of it", 920, 789),
                        new("server-now.webp", "The Intel NUC on top of a network switch and the flat black NAS I use now", 1271, 814),
                    ],
                    [
                        new("Processor", "Intel Core i3-1315U"),
                        new("Memory", "G.Skill Ripjaws DDR4-3200, 32 GB"),
                        new("NAS until 2026", "Synology DS620slim"),
                        new("NAS now", "Asustor Flashstor 12 Pro Gen2 (FS6812X)"),
                    ]),
            ]),
        ],
        EfficiencyHeading: "Efficiency",
        Efficiency:
        [
            new("Small beats big", "All the laptops after the MSI were small and sleek, with great batteries and build quality, and the last two can even run games. Wonderful performance, and none of the drawbacks of heavier, louder and often more expensive alternatives."),
            new("Also when it is plugged in", "A computer that runs on mains power doesn't need to save a battery, but that doesn't mean efficiency is suddenly no longer important. Noise, heat and how long it lasts still decide how good your experience with it is."),
            new("The same goes for software", "Modern computers often have RAM to spare, but that doesn't mean it should be wasted."),
        ]);

    private static readonly HardwareTexts Dutch = new(
        Title: "Hardware: Geschiedenis & Efficiëntie",
        Description: "De computers die ik sinds 2013 heb gebouwd en gebruikt, en waarom ik ze klein, stil en snel wil.",
        About:
        [
            new("Waar het begon", "Op de basisschool begon ik computers leuk te vinden: dingen automatiseren, heel snel zijn, dingen voor elkaar krijgen. Ook was ik gek op een paar simpele games, en ik nam me voor om later zelf games of programma's te maken. Op de middelbare school leerde ik mensen kennen met dezelfde interesse, en die leerden me het een en ander over hardware. Ik wilde echt alles weten over hoe het werkte, dus zocht ik van alles uit, keek ik [Linus Tech Tips](https://www.youtube.com/@LinusTechTips), leerde ik over de balans tussen performance en efficiëntie, en besloot ik zelf een computer te bouwen."),
            new("Waar ik in geloof", "Een computer moet klein, stil en zuinig zijn, en toch snel. Ik had er één zware, luidruchtige laptop en een paar desktops voor nodig om daarachter te komen. Precies die filosofie zit ook in de software die ik maak."),
        ],
        NowHeading: "Wat ik nu gebruik",
        Now:
        [
            new("Mijn desktop", "Ryzen 7 7800X3D en Radeon RX 6800 XT, allebei [undervolted]{Zo ingesteld dat een chip minder stroom gebruikt en koeler en stiller blijft.}"),
            new("Mijn laptop", "Microsoft Surface Laptop 7"),
            new("Mijn thuisserver", "[Intel NUC]{Een kleine computer die je in één hand houdt.} 13 Pro, met een [NAS]{Een kastje met schijven dat bestanden deelt over het thuisnetwerk.} met alleen ssd's"),
        ],
        PartsHeading: "De onderdelen",
        Timelines:
        [
            new("Desktops",
            [
                new("rond 2010", "De gezinscomputer", "In de werkkamer",
                    "Mijn ouders hadden een computer in de werkkamer, en de vorige was al eens vervangen omdat die onbruikbaar begon te worden. De nieuwe had alleen een cd-romspeler, dus Age of Empires II en Age of Mythology kon ik er niet op spelen. Later kreeg hij een dvd-speler, meer geheugen en een 64-bits Windows om dat ook allemaal te benutten. Daarna kocht ik een Sapphire Radeon HD 6870, en daarmee kon ik eindelijk Sniper Elite V2 en Far Cry 3 spelen, met een [framerate]{Hoeveel beelden je per seconde ziet.} die net iets beter was dan onspeelbaar.",
                    [],
                    [
                        new("Processor", "AMD Athlon II X2 240"),
                        new("Videokaart", "Sapphire Radeon HD 6870, later toegevoegd"),
                        new("Geheugen", "4 GB, later 8 GB"),
                        new("Windows", "7, 32-bits, later 7 Home Premium, 64-bits"),
                    ]),
                new("2013 – 2019", "Mijn eerste pc bouwen uit losse onderdelen", "Core i5-3570K en Radeon HD 7970",
                    "In april 2013 vroeg ik mijn ouders of ik wat van mijn eigen geld, dat ik elke week met kranten bezorgen verdiende, mocht gebruiken om een computer te bouwen. Tot mijn verbazing zeiden ze \"Ja\", en ik gaf er zo'n €1200 aan uit: een hoop geld als je 13 bent! Kort daarna kwamen er een [ssd]{Snelle opslag zonder bewegende delen.} en nog eens 8 GB [RAM]{Het werkgeheugen van de computer, voor wat er nu openstaat.} bij. Ik had de snelste videokaart van AMD van dat moment, en dat vond ik het gaafste wat er was. En hij kostte 'maar' €366! Helaas zijn die tijden allang voorbij. In september 2016 heb ik de 7970 vervangen door een MSI GeForce GTX 1070 Armor 8 GB.",
                    [new("desk-2014.webp", "Twee monitoren, een toetsenbord en een headset op een wit bureau, met een poster van een draak erachter", 1280, 775)],
                    [
                        new("Processor", "Intel Core i5-3570K"),
                        new("Videokaart", "Sapphire Radeon HD 7970, 3 GB, later een MSI GeForce GTX 1070 Armor, 8 GB"),
                        new("Moederbord", "ASRock Z77 Extreme4"),
                        new("Geheugen", "Corsair Vengeance LP DDR3-1600, 8 GB, later 16 GB"),
                        new("Opslag", "Harde schijf van Western Digital, 1 TB, later ook een Samsung 840 EVO-ssd, 120 GB"),
                        new("Koeler", "Noctua NH-D14"),
                        new("Voeding", "Corsair TX650 V2, 650 W"),
                        new("Behuizing", "CM Storm Enforcer"),
                        new("Speler", "LG GH24NS95, een dvd-brander"),
                        new("Speakers", "Logitech Z320"),
                    ]),
                new("2019 – 2023", "Mijn tweede pc, en een nieuwe setup!","Ryzen 7 3700X en Radeon RX 6800 XT",
                    "Die pc heb ik jaren gebruikt, tot ik in 2019 een opvolger bouwde, met meteen een helemaal nieuwe setup. Deze keer had ik drie schermen in plaats van twee, en die hingen (uiteindelijk) aan een grote arm. Dat was geweldig voor multitasken, want ik kon meerdere vensters van Visual Studio (Code) tegelijk open hebben. De middelste was een ASUS ROG Swift PG278Q met een snel paneel van 144 Hz, zo soepel had ik het nog nooit gezien! Later heb ik hem vervangen door een ASUS MG278Q, omdat die [FreeSync]{Techniek van AMD die scherm en videokaart gelijk laat lopen, zodat het beeld niet scheurt.} ondersteunt, en dat werkt beter met een videokaart van AMD. De GTX 1070 ging in het begin mee uit de eerste pc, met het plan om een nieuwe videokaart te kopen zodra de 6000-serie van AMD uitkwam. Dat duurde veel langer, want toen kwam het [cryptominen]{Digitaal geld verdienen met videokaarten, waardoor die schaars en duur werden.} terug, en zo kreeg ik mijn Radeon RX 6800 XT Nitro+ Special Edition pas in juli 2022.",
                    [
                        new("desk-2019.webp", "Drie schermen op hun eigen voet op een houten bureau, in 2019", 1280, 677),
                        new("desk-2021.webp", "De drie schermen in het donker, met één landschap dat over alle drie doorloopt", 1280, 733),
                    ],
                    [
                        new("Processor", "AMD Ryzen 7 3700X"),
                        new("Videokaart", "MSI GeForce GTX 1070 Armor, later een Sapphire Nitro+ Radeon RX 6800 XT SE"),
                        new("Moederbord", "ASRock X570 Taichi"),
                        new("Geheugen", "G.Skill Trident Z RGB DDR4-3200 CL14, 32 GB"),
                        new("Opslag", "Samsung 980 Pro, 2 TB, en 840 EVO, 1 TB"),
                        new("Koeler", "Noctua NH-D14"),
                        new("Voeding", "Corsair AX760, 760 W"),
                        new("Behuizing", "Fractal Design Meshify C"),
                        new("Schermen", "ASUS PG278Q, later MG278Q, tussen twee ASUS PB278Q"),
                        new("Toetsenbord en muis", "Corsair K95 RGB Platinum en Logitech G502"),
                    ]),
                new("2023 – nu", "Mijn derde pc: kleiner, sneller en nu met OLED!","Ryzen 7 7800X3D en Radeon RX 6800 XT",
                    "Toen vond ik de setup die perfect bij me past: een kleine, zuinige desktop en een grote [OLED]{Een scherm waarin elke pixel zelf licht geeft, dus zwart is echt zwart.}-monitor, met een [KVM]{Een schakelaar waarmee twee computers één scherm, toetsenbord en muis delen.} om moeiteloos te wisselen tussen mijn eigen desktop en de laptop van mijn werk. Ik kwam uit op een undervolted processor en videokaart, in een [Fractal Design Terra](https://www.fractal-design.com/products/cases/terra-series/terra/terra-graphite/), een behuizing van maar 10,4 liter. De monitor blies me omver, zo diep is het zwart en zo soepel beweegt alles. De website waar je nu naar kijkt en al mijn recente projecten komen van precies deze setup!",
                    [
                        new("desk-2023.webp", "Een kleine zwarte behuizing met een houten rand naast een OLED-monitor van 42 inch", 1280, 1003),
                        new("desk-2025.webp", "Dezelfde computer en monitor op een ander bureau, met een laptop ernaast", 1280, 663),
                    ],
                    [
                        new("Processor", "AMD Ryzen 7 7800X3D, undervolted"),
                        new("Videokaart", "Sapphire Nitro+ Radeon RX 6800 XT SE, undervolted"),
                        new("Moederbord", "ASRock B650E PG-ITX WiFi"),
                        new("Geheugen", "G.Skill Ripjaws S5 DDR5-6400, 32 GB"),
                        new("Opslag", "Samsung 980 Pro, 2 TB"),
                        new("Koeler", "Noctua NH-L9a-AM5 chromax.black"),
                        new("Voeding", "Cooler Master V850 SFX Gold, 850 W"),
                        new("Behuizing", "Fractal Design Terra"),
                        new("Scherm", "Philips Evnia 42M2N8900, een OLED van 42 inch"),
                        new("Toetsenbord en muis", "Keychron K3 Max en HyperX Pulsefire Haste 2 Wireless"),
                    ]),
            ]),
            new("Laptops",
            [
                new("2015 – 2017", "Eerste aankoop, eerste fout", "MSI GE62 2QC",
                    "Voor mijn studie Embedded Systems Engineering had ik genoeg geheugen, een snelle processor en een goede videokaart nodig, dus vroeg ik mijn ouders om een gaminglaptop van MSI. Ik heb hem nooit met plezier gebruikt. Hij was zwaar, erg goedkoop in elkaar gezet, maakte veel lawaai, en ik zat constant te vechten met de drivers van de videokaart. En pakte die een game wel op, dan draaide het nog steeds erg slecht. Had ik al gezegd dat hij ook nog duur was?",
                    [],
                    [
                        new("Processor", "Intel Core i7-5700HQ"),
                        new("Videokaart", "Nvidia GeForce GTX 960M"),
                        new("Geheugen", "8 GB"),
                        new("Opslag", "Ssd, 128 GB, en een harde schijf, 1 TB"),
                        new("Scherm", "15,6 inch"),
                    ]),
                new("2017 – 2021", "Voor altijd fan van Ultrabooks", "Dell XPS 13 (2015) 9343, tweedehands",
                    "Daardoor besefte ik dat ik voor games en zwaar werk gewoon mijn desktop moest gebruiken, en dat mijn laptop dun, licht en goed gebouwd moest zijn, met een goede accu. Deze XPS 13 was een stuk trager en een stuk kleiner, maar sindsdien ben ik voor altijd fan van Ultrabooks. Later heb ik hem aan mijn broertje gegeven.",
                    [new("laptop-dell.webp", "Een dunne zwarte laptop van Dell op een houten bureau", 1037, 739)],
                    [
                        new("Processor", "Intel Core i7-5500U"),
                        new("Geheugen", "8 GB"),
                        new("Scherm", "13,3 inch"),
                    ]),
                new("2021 – 2025", "Gekocht vóór de reviews", "Lenovo Yoga Slim 7 Carbon 14",
                    "Uiteindelijk werd de XPS, met zijn 8 GB RAM en [dualcore uit de U-serie]{Een zuinige processor met maar twee kernen, voor dunne laptops.}, te traag voor wat ik nodig had. Deze Slim 7 Carbon kocht ik voordat ik ook maar één review had gezien, *zo* goed pasten de specificaties en de prijs bij me. Je kon hem zelfs zonder Windows bestellen, wat meer dan €100 scheelde als je zelf een licentie had! Op de ingebouwde graphics draaiden zelfs zwaardere games, zoals Forza Horizon 5! Helaas ging hij na een jaar of vier niet meer aan.",
                    [new("laptop-yoga.webp", "Een lichtgrijze laptop van Lenovo waarop Forza Horizon 5 draait", 971, 876)],
                    [
                        new("Processor", "AMD Ryzen 7 5800U"),
                        new("Graphics", "AMD Radeon, ingebouwd"),
                        new("Scherm", "OLED van 14 inch, 2880 x 1800, 90 Hz"),
                        new("Gewicht", "Minder dan 1,1 kg"),
                    ]),
                new("2025 – nu", "De laptop die ik nu gebruik", "Microsoft Surface Laptop 7, tweedehands",
                    "Klein, strak, goed gebouwd, een prima accu, en graphics die een game aankunnen: alles wat de MSI niet was. Het is de 266V-versie: de Intel Core Ultra 7 266V heeft 16 GB geheugen in de chipbehuizing zelf, voor hoge bandbreedte en laag energieverbruik. Ik heb bewust de [x86-64]{Het type processor waarvoor de meeste Windows-games en -programma's gemaakt zijn.}-versie van de Microsoft Surface Laptop 7 gekozen, want dan kan ik games zoals Command & Conquer Generals: Zero Hour nog betrouwbaar spelen, met nog steeds een geweldige accuduur en meer dan bruikbare prestaties dankzij die Intel-chip. Van de chips uit de 200-serie was de V-serie veruit mijn favoriet. Achterop zit ook een [Dbrand X-ray skin](https://dbrand.com/shop/skins/microsoft-surface-laptop-7-13-8-skins?design=xray-dark).",
                    [
                        new("surface-open.webp", "De geopende Microsoft Surface Laptop 7 op een houten werkblad, met deze site op het scherm", 1280, 964),
                        new("surface-skin.webp", "De klep van de Microsoft Surface Laptop 7 met een X-ray skin die de binnenkant laat zien", 1280, 964),
                    ],
                    [
                        new("Processor", "Intel Core Ultra 7 266V"),
                        new("Geheugen", "16 GB"),
                        new("Opslag", "Ssd, 512 GB"),
                        new("Scherm", "13,8 inch"),
                    ]),
            ]),
            new("Thuisservers",
            [
                new("2019 – 2021", "MSERVER", "ASRock DeskMini 310",
                    "Een thuisserver voor gameservers, back-ups van de familie en een kleine mediabibliotheek, met wat ssd's en overal externe harde schijven aan kabeltjes. De 'M' stond voor Media, maar ook voor Minecraft!",
                    [new("server-deskmini.webp", "Een kleine zwarte computer en externe schijven tussen een hoop kabels", 1000, 1142)],
                    [
                        new("Processor", "Intel Core i5-8400"),
                        new("Geheugen", "Corsair Vengeance DDR4-2666, 32 GB"),
                    ]),
                new("2021 – 2024", "RSERVER","Ryzen 7 5700G, met 128 GB geheugen",
                    "Deze had plek voor interne schijven en meer ssd's, genoeg geheugen voor alles wat ik erop losliet (dat was toen nog goedkoop...), en koeling waardoor hij muisstil was. Toen ging er iets mis waardoor de processor, het moederbord en het geheugen kapotgingen. Hoe dat kon weet ik nog steeds niet, maar het was voordat alles achter een [UPS]{Een accu die stroomproblemen opvangt.} hing.",
                    [new("server-rserver.webp", "De binnenkant van RSERVER: een moederbord met een hoge koeler in een zwarte kast", 950, 1042)],
                    [
                        new("Processor", "AMD Ryzen 7 5700G"),
                        new("Moederbord", "MSI MAG B550M Mortar"),
                        new("Geheugen", "G.Skill Ripjaws V DDR4-3600, 128 GB"),
                        new("Koeler", "Noctua NH-U12S"),
                        new("Voeding", "Seasonic Prime Fanless PX-450, 450 W"),
                        new("Behuizing", "Silverstone FARA H1M"),
                    ]),
                new("2024 – nu", "LSERVER", "Intel NUC 13 Pro en een NAS met alleen ssd's",
                    "Een simpele NUC die dag en nacht draait op een paar tientallen watt, naast LSTORAGE, een NAS voor ssd's. Dat was eerst een Synology DS620slim, met Samsung 870 QVO-schijven. Die zijn niet echt bedoeld voor servers, omdat je er minder op kunt schrijven voordat ze slijten, maar ik zou ze één keer vullen en daarna vooral lezen. Nu is het een Asustor Flashstor 12 Pro Gen2, met twee netwerkpoorten van 10 Gbps en ruimte om te groeien. De 'L' is vernoemd naar mijn (toekomstige) vrouw, en is ook de maataanduiding van de (mogelijke) opslagcapaciteit!",
                    [
                        new("server-synology.webp", "De eerste NAS, een Synology die nauwelijks groter is dan de telefoon ervoor", 920, 789),
                        new("server-now.webp", "De Intel NUC boven op een netwerkswitch en de platte zwarte NAS die ik nu gebruik", 1271, 814),
                    ],
                    [
                        new("Processor", "Intel Core i3-1315U"),
                        new("Geheugen", "G.Skill Ripjaws DDR4-3200, 32 GB"),
                        new("NAS tot 2026", "Synology DS620slim"),
                        new("NAS nu", "Asustor Flashstor 12 Pro Gen2 (FS6812X)"),
                    ]),
            ]),
        ],
        EfficiencyHeading: "Efficiëntie",
        Efficiency:
        [
            new("Klein wint van groot", "Alle laptops na de MSI waren klein en strak, met goede accu's en een goede bouwkwaliteit, en op de laatste twee kun je zelfs gamen. Heerlijk snel, en zonder de nadelen van zwaardere, luidruchtigere en vaak ook duurdere alternatieven."),
            new("Ook aan het stopcontact", "Een computer aan het stopcontact hoeft geen accu te sparen, maar dat betekent niet dat efficiëntie er opeens niet meer toe doet. Lawaai, warmte en hoelang hij meegaat bepalen nog steeds hoe prettig je hem vindt."),
            new("Voor software geldt hetzelfde", "Moderne computers hebben vaak RAM genoeg, maar dat betekent niet dat je het moet verspillen."),
        ]);

    /// <summary>The texts of the page in its language.</summary>
    public static HardwareTexts For(Language language) => language == Language.Dutch ? Dutch : English;
}
