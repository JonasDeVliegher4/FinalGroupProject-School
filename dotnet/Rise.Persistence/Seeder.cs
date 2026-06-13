using Microsoft.EntityFrameworkCore;
using Rise.Domain.Cinemas;
using Rise.Domain.Events;
using Rise.Domain.Shows;
using Rise.Domain.Genres;
using Rise.Domain.Users;
using Rise.Domain.Giftcard;
using System;
using System.Collections.Generic;
using System.Linq;
using Rise.Domain.Addresses;
using Rise.Domain.Tickets;
using Rise.Domain.TenAccesPass;
using Microsoft.Extensions.Logging;

namespace Rise.Persistence
{
    public class Seeder
    {
        private readonly ApplicationDbContext dbContext;
        private readonly ILogger<Seeder> logger;

        public ApplicationDbContext DbContext { get; }
        public ILogger<Seeder> Logger { get; }

        public Seeder(ApplicationDbContext dbContext, ILogger<Seeder> logger)
        {
            this.dbContext = dbContext;
            this.logger = logger;
        }

        public async Task SeedAsync()
        {
            logger.LogInformation("Starting database seeding...");


            if (HasAlreadyBeenSeeded())
            {
                logger.LogInformation("Database already seeded. Exiting...");
                return;
            }

            await SeedGenresAsync();
            await SeedCinemasAsync();
            await SeedScreensAsync();
            await SeedEventsAsync();
            await SeedShowsAsync();
            await SeedShowingsAsync();
            await SeedUsersAsync();
            await SeedTicketsAsync();
            await SeedTenAccesPassAsync();
            await SeedWishlistAsync();
            await SeedGiftcardsAsync();


            logger.LogInformation("database seeded succesfully");
        }

        private bool HasAlreadyBeenSeeded()
        {
            return dbContext.Wishlists.Any() || dbContext.Shows.Any() || dbContext.Events.Any() || dbContext.Cinemas.Any() || dbContext.Genres.Any() || dbContext.Showings.Any() || dbContext.Screens.Any() || dbContext.Users.Any() || dbContext.Tickets.Any() || dbContext.TenAccesPass.Any() || dbContext.Giftcards.Any();
        }

        private async Task SeedGenresAsync()
        {
            var genres = new List<Genre>
            {
                new Genre("Drama"),
                new Genre("Documentaire"),
                new Genre("Actie"),
                new Genre("Thriller"),
                new Genre("Komedie"),
                new Genre("Horror"),
                new Genre("Romantiek"),
                new Genre("Familie"),
            };

            dbContext.Genres.AddRange(genres);
            await dbContext.SaveChangesAsync();
            logger.LogInformation("Genres seeded successfully.");
        }

       private async Task SeedCinemasAsync()
       {
            logger.LogInformation("Seeding cinemas...");
            var cinemas = new List<Cinema>
            {
                new Cinema(
                    "Lumiere Brugge",
                    "+32 50 34 34 65",
                    new Address("Sint-Jakobsstraat", "36", "Brugge", "8000")
                ),
                new Cinema(
                    "Lumiere Antwerpen",
                    "+32 35 00 51 15",
                    new Address("Lakenstraat", "14", "Antwerpen", "2000")
                ),
                new Cinema(
                    "Lumiere Mechelen",
                    "+32 15 70 02 35",
                    new Address("Frederik de Merodestraat", "28", "Mechelen", "2800")
                ),
                new Cinema(
                    "Cinema Cartoons",
                    "+32 32 32 96 32",
                    new Address("Kaasstraat", "4/6", "Antwerpen", "2000")
                ),
            };

            dbContext.Cinemas.AddRange(cinemas);          
            await dbContext.SaveChangesAsync();
            logger.LogInformation("Cinemas seeded successfully.");
        }


        private async Task SeedScreensAsync()
        {
            logger.LogInformation("Seeding screens...");
            var cinemas = dbContext.Cinemas.ToList();

            if (cinemas.Count < 1)
            {
                logger.LogWarning("No cinemas found. Cannot seed screens.");
                return;
            }

            var screens = new List<Screen>
            {
                new Screen(cinemas[0], "Zaal 1", 100),
                new Screen(cinemas[0], "Zaal 2", 100),
                new Screen(cinemas[1], "Zaal 1", 100),
                new Screen(cinemas[1], "Zaal 2", 100),
                new Screen(cinemas[2], "Zaal 1", 100),
                new Screen(cinemas[3], "Zaal 1", 100)
            };

            dbContext.Screens.AddRange(screens);
            await dbContext.SaveChangesAsync();
            logger.LogInformation("Screens seeded successfully.");

        }

        private async Task SeedEventsAsync()
        {
            logger.LogInformation("Seeding events...");
            var cinemas = dbContext.Cinemas.ToList();

            var events = new List<Event>
            {
                new Event("Star wars Night", "img/StarWarsMar.webp","starwars", new DateTime(2024, 12, 10, 20, 0, 0), cinemas[0],
                          "Beleef een epische filmervaring tijdens de Star Wars Marathon in Lumière Cinema Brugge!", 15.00),

                new Event("Ladies Night", "img/LadiesAtMov.webp","marathon_harry_potter",new DateTime(2024, 12, 15, 18, 0, 0), cinemas[0],
                          "Kom genieten van een gezellige Ladies Night in Lumière Brugge!", 25.00),

                new Event("Kids at the Movies", "img/KidsAtMov.webp","marvel", new DateTime(2024, 12, 20, 21, 0, 0), cinemas[1],
                          "Breng je kinderen naar de cinema voor een magische ervaring!", 10.00)
            };

            dbContext.Events.AddRange(events);
            await dbContext.SaveChangesAsync();
            logger.LogInformation("Events seeded successfully.");
        }

        private async Task SeedShowsAsync()
        {
            logger.LogInformation("Seeding shows...");
            var genres = dbContext.Genres.ToList();

            var shows = new List<Show>
            {
                new Show("Julie Zwijgt", "Leonardo Van Dijl", "Nederlands", DateTime.Now.AddYears(-1), 120, "Nederlands",
              "PG-3", "Als grote tennisbelofte bij een prestigieuze club staat alles in Julies leven in het teken van tennis. " +
              "Wanneer de coach die haar naar de top kan brengen plotseling geschorst wordt en er een onderzoek wordt gestart, " +
              "worden alle spelers van de club aangemoedigd om hun verhaal te vertellen. Maar Julie beslist te zwijgen.",
              genres.First(g => g.Description == "Drama"), "img/JulieZwijgt.webp","julie" ,"https://www.youtube.com/watch?v=D1V8yrIysRQ", "img/julie1.webp"),

                 new Show("The Apprentice", "Ali Abbasi", "Engels", DateTime.Now.AddYears(-1), 120, "Nederlands", "R",
              "In 'The Apprentice’ wordt het leven van Donald Trump in zijn vroege jaren als vastgoedondernemer onder de loep genomen. " +
              "Het is in deze periode dat Trump zijn eerste stappen zet in de snelle zakenwereld en de basis voor zijn zakelijke imperium uitbouwt, " +
              "onder de vleugels van zijn mentor, de invloedrijke en geslepen advocaat Roy Cohn. Dit portret van Trump gaat over corruptie, deceptie en de drang naar macht " +
              "in het Amerika van de jaren zeventig en tachtig.",
              genres.First(g => g.Description == "Drama"), "img/Apprentice.webp","the_apprentice_poster" ,"https://www.youtube.com/watch?v=Y3jeNId-b48", "img/app.webp"),

             new Show("Oppenheimer", "Christopher Nolan", "English", DateTime.Now.AddMonths(-2), 180, "Nederlands",
              "PG-13", "Het verhaal van de Amerikaanse wetenschapper J. Robert Oppenheimer en zijn rol in de ontwikkeling van de atoombom.",
              genres.First(g => g.Description == "Drama"), "img/Oppenheimer.webp","oppenheimer" ,"https://www.youtube.com/watch?v=bK6ldnjE3Y0", "img/OppenLong.webp"),

             new Show("Small Things Like These", "Tim Mielants", "Engels", DateTime.Now.AddMonths(-2), 180, "Nederlands", "PG-13",
             "Oscarwinnaar Cillian Murphy speelt de hoofdrol in de openingsfilm van Film Fest Gent, 'Small Things Like These' van Tim Mielants. " +
             "Gebaseerd op de roman van Claire Keegan, volgen we het verhaal van kolenhandelaar Bill Furlong die in het Ierland van 1985, " +
             "vlak voor Kerstmis, een geheim ontdekt in een klooster. Deze vondst confronteert hem met de verstikkende invloed van de katholieke kerk " +
             "en de schaduw van de beruchte Magdalena-wasserijen. De film, visueel krachtig in beeld gebracht door Frank van den Eeden, " +
             "toont de impact van stil verzet en vertrouwt op Murphy's intense, ingehouden spel.", genres.First(g => g.Description == "Drama"),
             "img/SmallThings.webp", "close","https://www.youtube.com/watch?v=Nqwn5Y_Y4xs&ab_channel=LionsgateMovies", "img/SmallThingsBig.webp"),

             new Show("Gladiator II", "Ridley Scott", "Engels", DateTime.Now.AddMonths(-2), 180, "Nederlands",
              "PG-16", "Sir Ridley Scott blaast het stof van de sandalenfilm en neemt ons meer dan twintig jaar later terug naar het Colosseum. " +
              "De briljante cast, met Denzel Washington als uitblinker, zet met veel gusto hun tanden in dit verhaal over macht en intriges in het oude Rome. " +
              "De spectaculaire actiescènes op een gigantische schaal vormen het overdonderend tableau voor dit Shakespeareaans wraakverhaal." +
              " Lucius (de kortgerokte Paul Mescal) moet de arena in, gedreven door woede en de herinnering aan Maximus' dood. " +
              "Hij moet de kracht en eer vinden om Rome te redden van tirannie.",
              genres.First(g => g.Description == "Actie"), "img/Gladiator.webp","starwars" ,"https://www.youtube.com/watch?v=hlmGSetnFEs&t=1s&ab_channel=ParamountPicturesBE",
              "img/GladBig.webp"),

             new Show("Milano", "Christina Vandekerckhove", "Nederlands", DateTime.Now.AddMonths(-2), 180, "Nederlands",
              "PG-13", "Alain voedt zijn dove zoon Milano alleen op en wil hem een beter leven geven dan hij zelf ooit heeft gehad. " +
              "Ondanks de beste bedoelingen worden zijn onmacht en falen zichtbaar. De vader-zoonrelatie komt onder druk te staan wanneer Milano zijn biologische moeder wil ontmoeten." +
              " Christina Vandekerckhoves fictiedebuut, eerder maakte ze al de bekroonde documentaire 'Rabot', leest niet alleen als een oproep tot mildheid, maar toont ook de kracht van " +
              "film om verhalen onder de aandacht te brengen die anders ongehoord blijven.Alain voedt zijn dove zoon Milano alleen op en wil hem een beter leven geven dan hij zelf ooit heeft gehad. " +
              "Ondanks de beste bedoelingen worden zijn onmacht en falen zichtbaar. De vader-zoonrelatie komt onder druk te staan wanneer Milano zijn biologische moeder wil ontmoeten. " +
              "Christina Vandekerckhoves fictiedebuut, eerder maakte ze al de bekroonde documentaire 'Rabot', leest niet alleen als een oproep tot mildheid, " +
              "maar toont ook de kracht van film om verhalen onder de aandacht te brengen die anders ongehoord blijven.",
              genres.First(g => g.Description == "Drama"), "img/Milano.webp", "close","https://www.youtube.com/watch?v=6PGWInXbxY8&ab_channel=Lumi%C3%A8reBenelux", "img/MilanoBig.webp"),

              new Show("The Substance", "Coralie Fargeat", "Engels", DateTime.Now.AddMonths(-2), 180, "Nederlands",
              "PG-16","In 'The Substance', een satirische body horror-film van Coralie Fargeat, speelt Demi Moore een verouderde aerobicsster, Elisabeth Sparkle, " +
              "die een geheim wondermiddel krijgt aangeboden om tijdelijk jonger en perfecter te worden. Terwijl ze de valkuilen van Hollywoods obsessie met vrouwelijke " +
              "schoonheid blootlegt, ontspoort haar transformatie in een groteske nachtmerrie. De film toont de vergankelijkheid van vrouwenlichamen in de entertainmentindustrie " +
              "en bouwt voort op Fargeats eerdere werk, 'Revenge' (2017). In het chique Cannes kreeg het vlijmscherpe 'The Substance' een minutenlange staande ovatie " +
              "en de prijs voor Beste Scenario.In 'The Substance', een satirische body horror-film van Coralie Fargeat, speelt Demi Moore een verouderde aerobicsster," +
              " Elisabeth Sparkle, die een geheim wondermiddel krijgt aangeboden om tijdelijk jonger en perfecter te worden." +
              " Terwijl ze de valkuilen van Hollywoods obsessie met vrouwelijke schoonheid blootlegt, ontspoort haar transformatie in een groteske nachtmerrie. " +
              "De film toont de vergankelijkheid van vrouwenlichamen in de entertainmentindustrie en bouwt voort op Fargeats eerdere werk, 'Revenge' (2017). " +
              "In het chique Cannes kreeg het vlijmscherpe 'The Substance' een minutenlange staande ovatie en de prijs voor Beste Scenario." ,
              genres.First(g => g.Description == "Horror"), "img/Substance.webp","marvel", "https://www.youtube.com/watch?v=LNlrGhBpYjc&ab_channel=MUBI", "img/SubLong.webp"),

              new Show("Anora", "Sean Baker", "Engels", DateTime.Now.AddMonths(-2), 180, "Nederlands",
              "PG-16","Anora, een jonge sekswerker uit Brooklyn, krijgt haar kans op een Assepoester-verhaal wanneer ze de zoon van een steenrijke Russische oligarch " +
              "ontmoet en ze schijnbaar stapelverliefd meteen beslissen te trouwen. Zodra het nieuws de ouders in Rusland bereikt, wordt haar sprookje bedreigd." +
              " Terwijl de ouders een bende boeven inschakelen om Anora’s droom brutaal te doorprikken, springen ze zelf zo snel mogelijk op hun privéjet naar New York." +
              " Deze doldwaze tragikomedie van Sean Baker, een onafhankelijke filmmaker die al 25 jaar aan de weg timmert met pareltjes als The Florida Project, " +
              "werd in Cannes bekroond met de Gouden Palm." ,
              genres.First(g => g.Description == "Romantiek"), "img/Anora.webp","firebrand", "https://www.youtube.com/watch?v=p1HxTmV5i7c&ab_channel=NEON", "img/AnoraBig.webp"),

              new Show("Waarom Wettelen", "Dimitri Verhulst", "Nederlands", DateTime.Now.AddMonths(-2), 180, "Nederlands",
              "PG-13","In 'Waarom Wettelen' komt een van elkaar vervreemde familie samen op de begrafenis van mater familias Christine. " +
              "Niet alleen de verstoten pleegzoon, maar ook een onbekende notaris duikt op. Droog deelt hij hen mee dat de vrouw in Wettelen begraven wilt worden. " +
              "In wat volgt trekt het bonte gezelschap dwars door Vlaanderen ─ langs mistroostige feestzalen, steenwegen en kloosters ─ op zoek naar de eigenaardige plek. " +
              "Statig wandelend achter de lijkwagen, krijgen de familieleden een nieuwe kans elkaar te leren kennen en komen oude geheimen boven drijven." ,
              genres.First(g => g.Description == "Komedie"), "img/Wettelen.webp","lee", "https://www.youtube.com/watch?v=cDlpdZSHc-8&ab_channel=KFDBelgium", "img/WettelBig.webp"),

              new Show("Paris, Texas", "Wim Wenders", "Engels", DateTime.Now.AddMonths(-2), 180, "Nederlands",
              "PG-3","De pionier van de Nieuwe Duitse Cinema, Wim Wenders (Wings Of Desire), bracht zijn scherpzinnige oog voor landschappen naar het " +
              "Amerikaanse zuidwesten met Paris, Texas, een diep ontroerende karakterstudie geschreven door Pulitzer Prize-winnaar en toneelschrijver Sam Shepard." +
              " Met een inmiddels iconische soundtrack van Ry Cooder, volgt Paris, Texas de mysterieuze eenzaat Travis (een indringende rol van Harry Dean Stanton, " +
              "wiens gezicht zelf een landschap is) terwijl hij probeert opnieuw contact te maken met zijn jonge zoon, die bij zijn broer (Dean Stockwell) in Los Angeles woont, " +
              "en met zijn verdwenen vrouw (Nastassja Kinski). Uit dit ogenschijnlijk eenvoudige uitgangspunt creëren Wenders en Shepard een meeslepende kijk op ongeschreven codes" +
              " van mannelijkheid en de mythe van de Amerikaanse familie, evenals een voortreffelijke visuele verkenning van een uitgestrekte, " +
              "afbrokkelende wereld van canyons en neon (gefilmd door de eigenzinnige lens van de Nederlandse meester-cinematograaf Robby Müller). " +
              "Paris, Texas won de prestigieuze Palme d’Or op het Filmfestival van Cannes in 1984, precies 40 jaar geleden, en wordt algemeen beschouwd als een van de " +
              "grootste klassiekers van de hedendaagse cinema." ,
              genres.First(g => g.Description == "Drama"), "img/ParisTexas.webp","soe" ,"https://www.youtube.com/watch?v=cvGVKojY610&ab_channel=OdysseyClassics", "img/ParTexBig.webp"),

              new Show("Vaiana 2", "David G. Derrick Jr.", "Nederlands", DateTime.Now.AddMonths(-2), 180, "Nederlands",
              "PG-6","'Vaiana 2' is een epische en muzikale animatiefilm van Walt Disney Animation Studios die het publiek meeneemt op een grootse nieuwe reis met Vaiana, " +
              "Maui en een gloednieuwe bemanning van ongewone zeevaarders. Na een onverwachte oproep van haar voorouders moet Vaiana naar de verre zeeën van Oceanië en naar gevaarlijke, " +
              "lang verloren wateren reizen voor een avontuur zoals nooit tevoren." ,
              genres.First(g => g.Description == "Familie"), "img/Vaiana.webp", "dune2","https://www.youtube.com/watch?v=iNNDXV8FrvA&ab_channel=DisneyBelgi%C3%AB", "img/VaianaBig.webp"),

              new Show("En fanfare", "Emmanuel Courcol", "Frans", DateTime.Now.AddMonths(-2), 180, "Nederlands",
              "PG-6","'En Fanfare', de nieuwe komedie van Emmanuel Courcol ('Un Triomphe'), is een hartverwarmend muzikaal avontuur met Benjamin Lavernhe en Pierre Lottin." +
              " Thibaut, een beroemd dirigent met bijhorend luxeleven, ontdekt door zijn kankerdiagnose dat hij geadopteerd is en een broer heeft: Jimmy, een kantinemedewerker " +
              "en trombonist in een fanfare. Ondanks hun totaal verschillende levens brengt hun gedeelde passie voor muziek hen samen. Thibaut geeft Jimmy een kans op het podium," +
              " terwijl Jimmy begint te dromen van een nieuw leven. 'En Fanfare' ging in première op Cannes en won de publieksprijs in Namen en San Sebastián." ,
              genres.First(g => g.Description == "Komedie"), "img/Fanfare.webp","julie", "https://www.youtube.com/watch?v=aXPrSpg1iFo&ab_channel=CineartBE", "img/FanfareBig.webp"),

            };

            int batchSize = 1; // Set batch size
            for (int i = 0; i < shows.Count; i += batchSize)
            {
                var batch = shows.Skip(i).Take(batchSize).ToList(); // Create a batch
                dbContext.Shows.AddRange(batch); // Add the batch to the context
                await dbContext.SaveChangesAsync(); // Save changes for the batch
                logger.LogInformation("${batchSize} shows seeded successfully.", batchSize);
            }
            /*dbContext.Shows.AddRange(shows);
            dbContext.SaveChanges();*/
            logger.LogInformation("All shows seeded successfully.");
        }

        private async Task SeedShowingsAsync()
        {
            logger.LogInformation("Seeding showings...");
            var screens = dbContext.Screens.ToList();
            var shows = dbContext.Shows.ToList();

            var showings = new List<Showing>
            {

             new Showing(screens[0], shows[0], DateTime.Now.AddHours(3), DateTime.Now.AddDays(1), 10.99),
             new Showing(screens[0], shows[0], DateTime.Now.AddHours(3), DateTime.Now.AddDays(2), 10.99),
             new Showing(screens[0], shows[0], DateTime.Now.AddHours(3), DateTime.Now.AddDays(3), 10.99),
             new Showing(screens[0], shows[1], DateTime.Now.AddHours(1), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[0], shows[2], DateTime.Now.AddHours(4), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[0], shows[3], DateTime.Now.AddHours(6), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[0], shows[3], DateTime.Now.AddHours(6), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[0], shows[3], DateTime.Now.AddHours(6), DateTime.Now.AddDays(3), 12.99),
             new Showing(screens[0], shows[4], DateTime.Now.AddHours(8), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[0], shows[4], DateTime.Now.AddHours(8), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[0], shows[4], DateTime.Now.AddHours(8), DateTime.Now.AddDays(4), 12.99),
             new Showing(screens[0], shows[5], DateTime.Now.AddHours(2), DateTime.Now.AddDays(4), 12.99),
             new Showing(screens[0], shows[5], DateTime.Now.AddHours(4), DateTime.Now.AddDays(5), 11.99),
             new Showing(screens[0], shows[5], DateTime.Now.AddHours(1), DateTime.Now.AddDays(3), 11.99),

             new Showing(screens[1], shows[7], DateTime.Now.AddHours(3), DateTime.Now.AddDays(1), 10.99),
             new Showing(screens[1], shows[7], DateTime.Now.AddHours(3), DateTime.Now.AddDays(2), 10.99),
             new Showing(screens[1], shows[7], DateTime.Now.AddHours(3), DateTime.Now.AddDays(3), 10.99),
             new Showing(screens[1], shows[8], DateTime.Now.AddHours(1), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[1], shows[8], DateTime.Now.AddHours(4), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[1], shows[9], DateTime.Now.AddHours(6), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[1], shows[9], DateTime.Now.AddHours(6), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[1], shows[9], DateTime.Now.AddHours(6), DateTime.Now.AddDays(3), 12.99),
             new Showing(screens[1], shows[10], DateTime.Now.AddHours(8), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[1], shows[10], DateTime.Now.AddHours(8), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[1], shows[10], DateTime.Now.AddHours(8), DateTime.Now.AddDays(4), 12.99),
             new Showing(screens[1], shows[11], DateTime.Now.AddHours(2), DateTime.Now.AddDays(4), 11.99),
             new Showing(screens[1], shows[11], DateTime.Now.AddHours(4), DateTime.Now.AddDays(5), 11.99),
             new Showing(screens[1], shows[11], DateTime.Now.AddHours(1), DateTime.Now.AddDays(3), 11.99),

             new Showing(screens[2], shows[0], DateTime.Now.AddHours(3), DateTime.Now.AddDays(1), 10.99),
             new Showing(screens[2], shows[0], DateTime.Now.AddHours(3), DateTime.Now.AddDays(2), 10.99),
             new Showing(screens[2], shows[0], DateTime.Now.AddHours(3), DateTime.Now.AddDays(3), 10.99),
             new Showing(screens[2], shows[1], DateTime.Now.AddHours(1), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[2], shows[2], DateTime.Now.AddHours(4), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[2], shows[3], DateTime.Now.AddHours(6), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[2], shows[3], DateTime.Now.AddHours(6), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[2], shows[3], DateTime.Now.AddHours(6), DateTime.Now.AddDays(3), 12.99),
             new Showing(screens[2], shows[4], DateTime.Now.AddHours(8), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[2], shows[4], DateTime.Now.AddHours(8), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[2], shows[4], DateTime.Now.AddHours(8), DateTime.Now.AddDays(4), 12.99),
             new Showing(screens[2], shows[6], DateTime.Now.AddHours(2), DateTime.Now.AddDays(4), 12.99),
             new Showing(screens[2], shows[6], DateTime.Now.AddHours(4), DateTime.Now.AddDays(5), 12.99),
             new Showing(screens[2], shows[6], DateTime.Now.AddHours(1), DateTime.Now.AddDays(3), 12.99),

             new Showing(screens[3], shows[7], DateTime.Now.AddHours(3), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[3], shows[7], DateTime.Now.AddHours(3), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[3], shows[7], DateTime.Now.AddHours(3), DateTime.Now.AddDays(3), 12.99),
             new Showing(screens[3], shows[8], DateTime.Now.AddHours(1), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[3], shows[8], DateTime.Now.AddHours(4), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[3], shows[9], DateTime.Now.AddHours(6), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[3], shows[9], DateTime.Now.AddHours(6), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[3], shows[9], DateTime.Now.AddHours(6), DateTime.Now.AddDays(3), 12.99),
             new Showing(screens[3], shows[10], DateTime.Now.AddHours(8), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[3], shows[10], DateTime.Now.AddHours(8), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[3], shows[10], DateTime.Now.AddHours(8), DateTime.Now.AddDays(4), 11.99),
             new Showing(screens[3], shows[11], DateTime.Now.AddHours(2), DateTime.Now.AddDays(4), 12.99),
             new Showing(screens[3], shows[11], DateTime.Now.AddHours(4), DateTime.Now.AddDays(5), 11.99),
             new Showing(screens[3], shows[11], DateTime.Now.AddHours(1), DateTime.Now.AddDays(3), 11.99),

             new Showing(screens[4], shows[0], DateTime.Now.AddHours(3), DateTime.Now.AddDays(1), 10.99),
             new Showing(screens[4], shows[0], DateTime.Now.AddHours(3), DateTime.Now.AddDays(2), 10.99),
             new Showing(screens[4], shows[1], DateTime.Now.AddHours(3), DateTime.Now.AddDays(3), 12.99),
             new Showing(screens[4], shows[3], DateTime.Now.AddHours(1), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[4], shows[5], DateTime.Now.AddHours(4), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[4], shows[8], DateTime.Now.AddHours(6), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[4], shows[9], DateTime.Now.AddHours(6), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[4], shows[9], DateTime.Now.AddHours(6), DateTime.Now.AddDays(3), 12.99),
             new Showing(screens[4], shows[10], DateTime.Now.AddHours(8), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[4], shows[10], DateTime.Now.AddHours(8), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[4], shows[10], DateTime.Now.AddHours(8), DateTime.Now.AddDays(4), 12.99),
             new Showing(screens[4], shows[11], DateTime.Now.AddHours(2), DateTime.Now.AddDays(4), 11.99),
             new Showing(screens[4], shows[11], DateTime.Now.AddHours(4), DateTime.Now.AddDays(5), 11.99),
             new Showing(screens[4], shows[11], DateTime.Now.AddHours(1), DateTime.Now.AddDays(3), 11.99),

             new Showing(screens[5], shows[1], DateTime.Now.AddHours(3), DateTime.Now.AddDays(1), 10.99),
             new Showing(screens[5], shows[1], DateTime.Now.AddHours(3), DateTime.Now.AddDays(2), 10.99),
             new Showing(screens[5], shows[1], DateTime.Now.AddHours(3), DateTime.Now.AddDays(3), 10.99),
             new Showing(screens[5], shows[2], DateTime.Now.AddHours(1), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[5], shows[2], DateTime.Now.AddHours(4), DateTime.Now.AddDays(0), 12.99),
             new Showing(screens[5], shows[4], DateTime.Now.AddHours(6), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[5], shows[4], DateTime.Now.AddHours(6), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[5], shows[6], DateTime.Now.AddHours(6), DateTime.Now.AddDays(3), 12.99),
             new Showing(screens[5], shows[7], DateTime.Now.AddHours(8), DateTime.Now.AddDays(1), 12.99),
             new Showing(screens[5], shows[7], DateTime.Now.AddHours(8), DateTime.Now.AddDays(2), 12.99),
             new Showing(screens[5], shows[10], DateTime.Now.AddHours(8), DateTime.Now.AddDays(4), 12.99),
             new Showing(screens[5], shows[11], DateTime.Now.AddHours(2), DateTime.Now.AddDays(4), 11.99),
             new Showing(screens[5], shows[11], DateTime.Now.AddHours(4), DateTime.Now.AddDays(5), 11.99),
             new Showing(screens[5], shows[11], DateTime.Now.AddHours(1), DateTime.Now.AddDays(3), 11.99),

            };

            // Define batch size
            int batchSize = 5; // You can adjust this based on your performance testing

            // Process in batches
            for (int i = 0; i < showings.Count; i += batchSize)
            {
                // Create a batch
                var batch = showings.Skip(i).Take(batchSize).ToList();

                // Add the batch to the context
                dbContext.Showings.AddRange(batch);

                // Save the batch
                await dbContext.SaveChangesAsync();

                // Log the progress
                logger.LogInformation("{BatchCount} showings seeded successfully in this batch.", batch.Count);
            }

            logger.LogInformation("All showings seeded successfully.");
            /*dbContext.Showings.AddRange(showings);
            dbContext.SaveChanges();
            logger.LogInformation("Showings seeded successfully.");*/
        }

        private async Task SeedUsersAsync()
        {
            logger.LogInformation("Seeding users...");
            var cinemas = dbContext.Cinemas.ToList();
            if (cinemas.Count < 1)
            {
                logger.LogWarning("No cinemas found. Cannot seed screens.");
                return;
            }

            var users = new List<User>
            {
                new User("eray.koksoy@student.hogent.be", cinemas[0], "auth0|67545692195262b1ce6f8bc3"),
                new User("thomas.mus@student.hogent.be", cinemas[0], "auth0|674994d2b7cb3a2a92d3ca7e"),
                new User("serkan.celik@student.hogent.be", cinemas[1], "auth0|6723415cc29fc96448a5c99f"),
                new User("casper.bieseman@student.hogent.be", cinemas[2], "auth0|6718bb53d6ca0c9d3272abc5"),
                new User("jonas.devliegher@student.hogent.be", cinemas[0], "auth0|672344d8865275a5d3f58645"),
                //new User("alessandro.dewaele@student.hogent.be", cinemas[1], ""),
                new User("sander.hermans@student.hogent.be", cinemas[3], "auth0|671bc111337621e962a5a239")
            };

            dbContext.Users.AddRange(users);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("users seeded successfully.");
        }

        private async Task SeedTicketsAsync()
        {
            logger.LogInformation("Seeding tickets...");
            var showings = dbContext.Showings.ToList();
            if (showings.Count < 1)
            {
                logger.LogWarning("No showings found. Cannot seed showings.");
                return;
            }
            var users = dbContext.Users.ToList();
            if (users.Count < 1)
            {
                logger.LogWarning("No users found. Cannot seed users.");
                return;
            }

            var tickets = new List<Ticket>
            {
                new Ticket(showings[0], users[0]),
                new Ticket(showings[1], users[1]),
                new Ticket(showings[2], users[2]),
                new Ticket(showings[2], users[0]),
                new Ticket(showings[3], users[3]),
                new Ticket(showings[2], users[3]),
            };

            dbContext.Tickets.AddRange(tickets);
            await dbContext.SaveChangesAsync();
            logger.LogInformation("tickets seeded successfully.");
        }  
        
        private async Task SeedGiftcardsAsync(){
            logger.LogInformation("Seeding giftcards...");
            var users = dbContext.Users.ToList();
            if (users.Count < 1)
            {
                logger.LogWarning("No users found. Cannot seed giftcards.");
                return;
            }

            var giftcards = new List<Giftcard>
            {
                new Giftcard { User = users[0], ValueDate = DateTime.Now, IsUsed = false },
                new Giftcard { User = users[1], ValueDate = DateTime.Now, IsUsed = false },
                new Giftcard { User = users[3], ValueDate = DateTime.Now.AddYears(1), IsUsed = false },
                new Giftcard { User = users[3], ValueDate = DateTime.Now.AddMonths(5), IsUsed = false },
            };

            dbContext.Giftcards.AddRange(giftcards);
            await dbContext.SaveChangesAsync();
            logger.LogInformation("Giftcards seeded successfully.");
        }

        private async Task SeedTenAccesPassAsync()
        {
            logger.LogInformation("Seeding tenacces...");
            var users = dbContext.Users.ToList();
            if (users.Count < 1)
            {
                logger.LogWarning("No users found. Cannot seed tenaccespasses.");
                return;
            }

            var tenAccesPasses = new List<TenAccesPass>
            {
                new TenAccesPass(
                    users[0],
                    "9000",
                    DateTime.Now.AddMonths(3),
                    8
                ) ,
                new TenAccesPass(
                    users[1],
                    "9000",
                    DateTime.Now.AddMonths(3),
                    10
                ),
                new TenAccesPass(
                    users[2],
                    "9000",
                    DateTime.Now.AddMonths(1),
                    1
                ),
                new TenAccesPass(
                    users[3],
                    "9000",
                    DateTime.Now.AddMonths(-1),
                    1
                )

            };

            dbContext.TenAccesPass.AddRange(tenAccesPasses);
            dbContext.SaveChanges();

            logger.LogInformation("TenAccesPasses seeded successfully.");
        }

        private async Task SeedWishlistAsync()
        {
            logger.LogInformation("Seeding wishlist...");
            var shows = dbContext.Shows.ToList();
            if (shows.Count < 1)
            {
                logger.LogWarning("No shows found. Cannot seed showings.");
                return;
            }
            var users = dbContext.Users.ToList();
            if (users.Count < 1)
            {
                logger.LogWarning("No users found. Cannot seed users.");
                return;
            }

            var wishlist = new List<Wishlist>
            {
                new Wishlist( users[0],shows[0]),
                new Wishlist( users[1],shows[0]),
                new Wishlist( users[2],shows[0]),
                new Wishlist( users[0],shows[1]),
                new Wishlist( users[3],shows[1]),
                new Wishlist( users[3],shows[2]),
            };

            dbContext.Wishlists.AddRange(wishlist);
            await dbContext.SaveChangesAsync();
           logger.LogInformation("wishlist seeded successfully.");
        }
    }
}




