using Rise.Shared.Shows;
using Rise.Shared.Users;

namespace Rise.Client.MockData
{
    public static class MockData
    {
        public static IEnumerable<WishListDto> GetMockWishlistItems()
        {
            return new List<WishListDto>
            {
                new WishListDto { Id = 1, Show = new ShowDto.Index { Id = 1, Titel = "Oppenheimer", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 2, Show = new ShowDto.Index { Id = 2, Titel = "Openheimer 2", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 1, Show = new ShowDto.Index { Id = 1, Titel = "Oppenheimer", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 2, Show = new ShowDto.Index { Id = 2, Titel = "Openheimer 2", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 1, Show = new ShowDto.Index { Id = 1, Titel = "Oppenheimer", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 2, Show = new ShowDto.Index { Id = 2, Titel = "Openheimer 2", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 1, Show = new ShowDto.Index { Id = 1, Titel = "Oppenheimer", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 2, Show = new ShowDto.Index { Id = 2, Titel = "Openheimer 2", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 1, Show = new ShowDto.Index { Id = 1, Titel = "Oppenheimer", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 2, Show = new ShowDto.Index { Id = 2, Titel = "Openheimer 2", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 1, Show = new ShowDto.Index { Id = 1, Titel = "Oppenheimer", Poster = "img/Oppenheimer.webp" } },
                new WishListDto { Id = 2, Show = new ShowDto.Index { Id = 2, Titel = "Openheimer 2", Poster = "img/Oppenheimer.webp" } },
                // Add more mock items as needed
            };
        }

        public static List<Ticket> Tickets { get; } = new List<Ticket>
        {
            new Ticket { TicketId = 1, UserId = 123, ShowingId = 456, BookingDate = DateTime.Now, ShowingDate = DateTime.Now.AddDays(5) },
            new Ticket { TicketId = 2, UserId = 124, ShowingId = 457, BookingDate = DateTime.Now.AddDays(-2), ShowingDate = DateTime.Now.AddDays(3) }
        };

        public static List<User> Users { get; } = new List<User>
        {
            new User { UserId = 123, Email = "user1@example.com", ContactTitle = "Mr.", FirstName = "John", LastName = "Doe", Street = "Street1", Nr = "12", City = "City1", PostalCode = "1000", Country = "BE", Phone = "0497/123456", FavoriteCinema="Movie Palace", Birthdate= new DateTime(1990, 07, 02) },
            new User { UserId = 124, Email = "user2@example.com", ContactTitle = "Ms.", FirstName = "Jane", LastName = "Smith", Street = "Street2", Nr = "34", City = "City2", PostalCode = "2000", Country = "BE", Phone = "0497/654321",FavoriteCinema="Movie Palace", Birthdate= new DateTime(1998, 05, 03) }
        };

        public static List<BookedSeat> BookedSeats { get; } = new List<BookedSeat>
        {
            new BookedSeat { SeatId = 101, RowNr = 5, SeatNr = 12, TicketId = 1 },
            new BookedSeat { SeatId = 102, RowNr = 6, SeatNr = 15, TicketId = 2 }
        };

        public static List<Showing> Showings { get; } = new List<Showing>
            {
                new Showing { ShowingId = 456, ScreenId = 10, CinemaId = 1, ShowId = 789, ShowTime = DateTime.Now.AddHours(3), ShowDate = DateTime.Now.AddDays(1), Price = 12.99m },
                new Showing { ShowingId = 100, ScreenId = 11, CinemaId = 1, ShowId = 789, ShowTime = DateTime.Now.AddHours(4), ShowDate = DateTime.Now.AddDays(1), Price = 12.99m },
                new Showing { ShowingId = 457, ScreenId = 11, CinemaId = 1, ShowId = 790, ShowTime = DateTime.Now.AddHours(5), ShowDate = DateTime.Now.AddDays(2), Price = 15.99m },
                new Showing { ShowingId = 203, ScreenId = 11, CinemaId = 3, ShowId = 789, ShowTime = DateTime.Now.AddHours(1.5), ShowDate = DateTime.Now.AddDays(0), Price = 10.99m },
                new Showing { ShowingId = 204, ScreenId = 11, CinemaId = 4, ShowId = 790, ShowTime = DateTime.Now.AddHours(2), ShowDate = DateTime.Now.AddDays(1), Price = 13.49m },
                new Showing { ShowingId = 205, ScreenId = 10, CinemaId = 3, ShowId = 791, ShowTime = DateTime.Now.AddHours(2.5), ShowDate = DateTime.Now.AddDays(1), Price = 11.99m },
                new Showing { ShowingId = 206, ScreenId = 10, CinemaId = 4, ShowId = 792, ShowTime = DateTime.Now.AddHours(4), ShowDate = DateTime.Now.AddDays(2), Price = 14.99m },
                new Showing { ShowingId = 207, ScreenId = 10, CinemaId = 4, ShowId = 793, ShowTime = DateTime.Now.AddHours(1), ShowDate = DateTime.Now.AddDays(1), Price = 12.99m },
                new Showing { ShowingId = 208, ScreenId = 11, CinemaId = 3, ShowId = 794, ShowTime = DateTime.Now.AddHours(3), ShowDate = DateTime.Now.AddDays(0), Price = 10.49m },
                new Showing { ShowingId = 209, ScreenId = 11, CinemaId = 4, ShowId = 795, ShowTime = DateTime.Now.AddHours(3.5), ShowDate = DateTime.Now.AddDays(2), Price = 13.99m },
                new Showing { ShowingId = 210, ScreenId = 10, CinemaId = 3, ShowId = 796, ShowTime = DateTime.Now.AddHours(2), ShowDate = DateTime.Now.AddDays(0), Price = 11.49m },
                new Showing { ShowingId = 211, ScreenId = 10, CinemaId = 4, ShowId = 789, ShowTime = DateTime.Now.AddHours(5), ShowDate = DateTime.Now.AddDays(1), Price = 15.49m },
                new Showing { ShowingId = 212, ScreenId = 12, CinemaId = 3, ShowId = 798, ShowTime = DateTime.Now.AddHours(1), ShowDate = DateTime.Now.AddDays(1), Price = 9.99m },
                new Showing { ShowingId = 213, ScreenId = 11, CinemaId = 3, ShowId = 790, ShowTime = DateTime.Now.AddHours(2.5), ShowDate = DateTime.Now.AddDays(2), Price = 12.49m },
                new Showing { ShowingId = 214, ScreenId = 10, CinemaId = 4, ShowId = 791, ShowTime = DateTime.Now.AddHours(4), ShowDate = DateTime.Now.AddDays(0), Price = 14.49m },
                new Showing { ShowingId = 215, ScreenId = 11, CinemaId = 1, ShowId = 792, ShowTime = DateTime.Now.AddHours(3), ShowDate = DateTime.Now.AddDays(1), Price = 13.99m },
                new Showing { ShowingId = 216, ScreenId = 10, CinemaId = 4, ShowId = 793, ShowTime = DateTime.Now.AddHours(3.5), ShowDate = DateTime.Now.AddDays(0), Price = 10.99m },
                new Showing { ShowingId = 217, ScreenId = 10, CinemaId = 3, ShowId = 794, ShowTime = DateTime.Now.AddHours(1.5), ShowDate = DateTime.Now.AddDays(2), Price = 11.99m }

            };

        public static List<Show> Shows { get; } = new List<Show>
        {
            new Show { ShowId = 789, GenreId = 1, RatingId = 2, Directors = "Leonardo Van Dijl", Language = "Nederlands", ReleaseDate = DateTime.Now.AddYears(-1), Duration = TimeSpan.FromHours(2), Subtitles = "Nederlands", Guide = "PG-13", Synopsis = "Als grote tennisbelofte bij een prestigieuze club staat alles in Julies leven in het teken van tennis. Wanneer de coach die haar naar de top kan brengen plotseling geschorst wordt en er een onderzoek wordt gestart, worden alle spelers van de club aangemoedigd om hun verhaal te vertellen. Maar Julie beslist te zwijgen...", Titel="Julie Zwijgt", Poster="img/JulieZwijgt.webp", TrailerLink= "https://www.youtube.com/watch?v=D1V8yrIysRQ",ShowShot="img/julie1.webp"},
            new Show { ShowId = 790, GenreId = 2, RatingId = 3, Directors = "Ali Abbasi", Language = "Engels", ReleaseDate = DateTime.Now.AddYears(-1), Duration = TimeSpan.FromHours(2), Subtitles = "Nederlands", Guide = "R", Synopsis = "In 'The Apprentice’ wordt het leven van Donald Trump in zijn vroege jaren als vastgoedondernemer onder de loep genomen. Het is in deze periode dat Trump zijn eerste stappen zet in de snelle zakenwereld en de basis voor zijn zakelijke imperium uitbouwt, onder de vleugels van zijn mentor, de invloedrijke en geslepen advocaat Roy Cohn. Dit portret van Trump gaat over corruptie, deceptie en de drang naar macht in het Amerika van de jaren zeventig en tachtig.", Titel = "The Apprentice", Poster="img/Apprentice.webp", TrailerLink = "https://www.youtube.com/watch?v=Y3jeNId-b48" ,ShowShot="img/app.webp" },
            new Show { ShowId = 791, GenreId = 1, RatingId = 2, Directors = "Ellen Kuras", Language = "English", ReleaseDate = DateTime.Now.AddYears(-1), Duration = TimeSpan.FromHours(2), Subtitles = "Nederlands", Guide = "PG-14", Synopsis = "Na een succesvolle carrière als model en mode-icoon gaat Lee Miller tijdens de Tweede Wereldoorlog aan de slag als een onverschrokken oorlogsfotograaf. Ze legt de gruwelen van de oorlog vast voor de Vogue, van de soldaten aan de frontlinies tot de verschrikkingen van de concentratiekampen. Hierbij toont ze niet alleen de wreedheid van de oorlog, maar ook de veerkracht van de slachtoffers. Ze betaalt hiervoor een hoge persoonlijke prijs, waarbij ze wordt geconfronteerd met een trauma uit haar verleden.", Titel="Lee Miller", Poster="img/LeeMiller.webp", TrailerLink = "https://www.youtube.com/watch?v=DmFYkiUAAA8", ShowShot="img/lee-ho.webp"},
            new Show { ShowId = 792, GenreId = 1, RatingId = 3, Directors = "Christopher Nolan", Language = "English", ReleaseDate = DateTime.Now.AddMonths(-2), Duration = TimeSpan.FromHours(3), Subtitles = "Nederlands", Guide = "PG-13", Synopsis = "Oppenheimer is een episch verhaal over de ontwikkeling van de atoombom en de persoonlijke en politieke gevolgen van de uitvinding ervan. Het volgt de hoofdrolspeler, J. Robert Oppenheimer, van zijn tijd aan de universiteit tot zijn leiderschap van het Manhattan Project. Nolan brengt een diepgaand portret van de ethische dilemma’s en persoonlijke offers die gepaard gingen met het creëren van de meest vernietigende kracht ter wereld.", Titel="Oppenheimer", Poster="img/Oppenheimer.webp", TrailerLink = "https://www.youtube.com/watch?v=bK6ldnjE3Y0",ShowShot="img/OppenLong.webp" },
            new Show { ShowId = 793, GenreId = 2, RatingId = 2, Directors = "Gareth Edwards", Language = "English", ReleaseDate = DateTime.Now.AddMonths(-1), Duration = TimeSpan.FromHours(2), Subtitles = "Nederlands", Guide = "PG-13", Synopsis = "In 'The Creator' draait alles om een dystopische toekomst waarin kunstmatige intelligentie de controle heeft over de wereld. De hoofdpersoon, een ex-soldaat, wordt ingehuurd om een mysterieuze AI-bom te vernietigen, maar wat hij ontdekt, zal de toekomst van de mensheid voor altijd veranderen.", Titel="The Creator", Poster="img/TheCreator.webp",TrailerLink = "https://www.youtube.com/watch?v=ex3C1-5Dhb8", ShowShot="img/TheCreatorLong.webp" },
            new Show { ShowId = 794, GenreId = 1, RatingId = 3, Directors = "Martin Scorsese", Language = "English", ReleaseDate = DateTime.Now.AddMonths(-3), Duration = TimeSpan.FromHours(3), Subtitles = "Nederlands", Guide = "R", Synopsis = "Killers of the Flower Moon vertelt het waargebeurde verhaal van de Osage-mensen in Oklahoma, die in de jaren 1920 het slachtoffer werden van een reeks moorden door blanke landbezitters, die de oliegrond van de Osage wilden veroveren. Scorsese's film behandelt thema's van racisme, hebzucht en de schending van inheemse rechten.", Titel="Killers of the Flower Moon", Poster="img/KillersOfTheFlower.webp",TrailerLink="https://www.youtube.com/watch?v=EP34Yoxs3FQ", ShowShot="img/KillersOfFlowLong.webp" },
            new Show { ShowId = 795, GenreId = 3, RatingId = 3, Directors = "Taika Waititi", Language = "English", ReleaseDate = DateTime.Now.AddMonths(-2), Duration = TimeSpan.FromHours(1.5), Subtitles = "Nederlands", Guide = "PG", Synopsis = "In 'Next Goal Wins' volgt de film het verhaal van het Amerikaanse Samoa voetbalteam, dat zich voorbereidt op de wereldbekerkwalificatie. Na een serie verliespartijen wordt er een nieuwe coach aangesteld die het team probeert te inspireren om het onmogelijke te bereiken. Deze feelgood film combineert humor, inspirerende sportmomenten en hartverwarmende verhalen.", Titel="Next Goal Wins", Poster="img/NextGoal.webp", TrailerLink="https://www.youtube.com/watch?v=pRH5u5lpArQ",ShowShot="img/NextGoalLong.webp" },
            new Show { ShowId = 796, GenreId = 1, RatingId = 2, Directors = "David Fincher", Language = "English", ReleaseDate = DateTime.Now.AddMonths(-1), Duration = TimeSpan.FromHours(2), Subtitles = "Nederlands", Guide = "R", Synopsis = "In 'The Killer' volgt de film een professionele huurmoordenaar die na jaren van het uitvoeren van moorden besluit om zijn oude leven achter zich te laten. Maar zijn verlangen naar vrijheid wordt ruw verstoord wanneer zijn opdrachtgever een nieuwe opdracht geeft die alles dreigt te veranderen.", Titel="The Killer", Poster="img/TheKiller.webp", TrailerLink="https://www.youtube.com/watch?v=zgNOS5ofQhw",ShowShot="img/KillerLong.webp" },
            new Show { ShowId = 797, GenreId = 2, RatingId = 3, Directors = "Denis Villeneuve", Language = "English", ReleaseDate = DateTime.Now.AddMonths(-1), Duration = TimeSpan.FromHours(2.5), Subtitles = "Nederlands", Guide = "PG-13", Synopsis = "Dune: Part Two vervolgt het epische verhaal van Paul Atreides, die de leider wordt van de Fremen, een nomadisch volk in de woestijn van Arrakis. De strijd om de controle over de machtige planeet gaat verder, met oorlogen en verraad die de toekomst van het universum bepalen.", Titel="Dune: Part Two", Poster="img/Dune2.webp", TrailerLink="https://www.youtube.com/watch?v=Way9Dexny3w",ShowShot="img/DuneLong.webp" },
            new Show { ShowId = 798, GenreId = 1, RatingId = 2, Directors = "Ryan Coogler", Language = "English", ReleaseDate = DateTime.Now.AddMonths(-1), Duration = TimeSpan.FromHours(2), Subtitles = "Nederlands", Guide = "PG-13", Synopsis = "Na de dood van koning T'Challa rouwt Wakanda en probeert het land zichzelf te verdedigen tegen nieuwe dreigingen. Terwijl wereldmachten het op hun vibranium hebben gemunt, ontdekt Wakanda een geheime onderwaterbeschaving geleid door Namor, die hun bondgenootschap wil. Prinses Shuri moet beslissen of ze de mantel van Black Panther op zich neemt om haar volk te beschermen tegen deze dreigende gevaren.", Titel="Black Panther: Wakanda Forever", Poster="img/Killmonger.webp", TrailerLink ="https://www.youtube.com/watch?v=_Z3QKkl1WyM", ShowShot="img/BlackPantherLong.webp" },
        };

        public static List<Genre> Genres { get; } = new List<Genre>
        {
            new Genre { GenreId = 1, GenreDescription = "Action" },
            new Genre { GenreId = 2, GenreDescription = "Drama" }
        };

        public static List<Rating> Ratings { get; } = new List<Rating>
        {
            new Rating { RatingId = 2, RatingDescription = "PG-13" },
            new Rating { RatingId = 3, RatingDescription = "R" }
        };

        public static List<Screen> Screens { get; } = new List<Screen>
        {
            new Screen { ScreenId = 10, CinemaId = 20, Name = "Screen 1" },
            new Screen { ScreenId = 11, CinemaId = 21, Name = "Screen 2" }
        };

        public static List<Cinema> Cinemas { get; } = new List<Cinema>
        {
            new Cinema { CinemaId = 1, Name = "Lumière Mechelen", Phone = "015700235", Street = "Frederik de Merodestraat", Nr = "28", City = "Mechelen", PostalCode = "2800", Country = "BE", SeatCapacity = 250 },
            new Cinema { CinemaId = 2, Name = "Lumière Brugge", Phone = "050343465", Street = "Sint-Jakobstraat", Nr = "36", City = "Brugge", PostalCode = "8000", Country = "BE", SeatCapacity = 200 },
            new Cinema { CinemaId = 3, Name = "Lumière Antwerpen", Phone = "035005115", Street = "Lakenstraat", Nr = "14", City = "Antwerpen", PostalCode = "2000", Country = "BE", SeatCapacity = 300 },
            new Cinema { CinemaId = 4, Name = "Cinema Cartoons", Phone = "032329632", Street = "Kaasstraat", Nr = "4/6", City = "Antwerpen", PostalCode = "2000", Country = "BE", SeatCapacity = 150 }

        };

        public static List<Row> Rows { get; } = new List<Row>
        {
            new Row { RowNr = 5, CinemaId = 20, ScreenId = 10, NrOfSeats = 30 },
            new Row { RowNr = 6, CinemaId = 21, ScreenId = 11, NrOfSeats = 40 }
        };

        public static List<WishList> WishLists { get; } = new List<WishList>
        {
            new WishList { UserId = 123, ShowId = 789 },
            new WishList { UserId = 124, ShowId = 790 }
        };

        public static List<Voucher> Vouchers { get; } = new List<Voucher>
        {
            new Voucher { id = 123, ExpiryDate = DateTime.Now.AddMonths(1), IsRedeemable = true, IsExpanded = false, voucherCode = "bonRedeemable"},
            new Voucher { id = 211, ExpiryDate = DateTime.Now.AddMonths(2), IsRedeemable = false, IsExpanded = false, voucherCode = "bonExpanded" }
        };

        public static List<TienBeurtenKaart> tienBeurtenKaarten { get; } = new List<TienBeurtenKaart>
        {
            new TienBeurtenKaart { id= 1, expirationDate = DateTime.Now.AddMonths(2), aantalResterendeBeurten = 6}
        };

    }
}





public class Ticket
{
    public int TicketId { get; set; } = 1;
    public int UserId { get; set; } = 123;
    public int ShowingId { get; set; } = 456;
    public DateTime BookingDate { get; set; } = DateTime.Now;
    public DateTime ShowingDate { get; set; } = DateTime.Now.AddDays(5);
}

public class User
{
    public int UserId { get; set; } = 123;
    public string Email { get; set; } = "user@example.com";
    public string ContactTitle { get; set; } = "Mr.";
    public string FirstName { get; set; } = "John";
    public string LastName { get; set; } = "Doe";
    public string Street { get; set; } = "straatnaam";
    public string Nr { get; set; } = "12";
    public string City { get; set; } = "Nieuw Dorp";
    public string PostalCode { get; set; } = "1000";
    public string Country { get; set; } = "BE";
    public string Phone { get; set; } = "0497/123456";

    public string? FavoriteCinema {get; set;}

    public DateTime Birthdate { get; set; } = new DateTime(1990, 07, 02);
}

public class BookedSeat
{
    public int SeatId { get; set; } = 101;
    public int RowNr { get; set; } = 5;
    public int SeatNr { get; set; } = 12;
    public int TicketId { get; set; } = 1;
}

public class Showing
{
    public int ShowingId { get; set; } = 456;
    public int ScreenId { get; set; } = 10;
    public int CinemaId { get; set; } = 20;
    public int ShowId { get; set; } = 789;
    public DateTime ShowTime { get; set; } = DateTime.Now.AddHours(3);
    public DateTime ShowDate { get; set; } = DateTime.Now.AddDays(1);
    public decimal Price { get; set; } = 12.99m;
}

public class Show
{
    public int ShowId { get; set; } = 789;
    public int GenreId { get; set; } = 1;
    public int RatingId { get; set; } = 2;
    public string Directors { get; set; } = "Jane Doe";
    public string Language { get; set; } = "English";
    public DateTime ReleaseDate { get; set; } = DateTime.Now.AddYears(-1);
    public TimeSpan Duration { get; set; } = TimeSpan.FromHours(2);
    public string Subtitles { get; set; } = "English";
    public string Guide { get; set; } = "PG-13";
    public string Synopsis { get; set; } = "Lorem ipsum dolor sit amet. Et dolores omnis vel impedit tempore ut impedit suscipit in asperiores ratione. Qui nemo internos ut nostrum ullam 33 consectetur nihil! </p><p>Id voluptatem suscipit aut corporis eius qui error perspiciatis aut animi numquam At explicabo esse 33 veritatis ullam ab voluptas consequatur. Sed laudantium laborum eum sint modi et nisi dicta ad velit nesciunt. Quo eaque mollitia sit dolores omnis et fugiat laborum est assumenda dolores est nihil rerum! </p><p>Est galisum eius et aliquid optio eum similique beatae! At aspernatur voluptate qui provident corporis qui iusto quos. Ea soluta obcaecati eos consectetur distinctio et doloremque dicta aut exercitationem repudiandae. Ad odit repellendus aut aperiam iure ea odio quis hic modi maiores aut incidunt praesentium vel enim facilis.";
    public string Titel { get; set; } = "Titel";
    public string Poster{get; set;} = "Poster";

    public string TrailerLink {get; set;} = "TrailerLink";

    public string ShowShot {get; set;} = "Showshot";
}

public class Event
{
    public int EventId { get; set; } 
    public string Titel { get; set; } 
    public string Poster { get; set; } 
    public DateTime Date { get; set; } 
    public string Location { get; set; } 
    public string Description { get; set; } 
    public double Price { get; set; }   

    public Event(int eventId, string titel, string poster, DateTime date, string location, string description, double price)
    {
        EventId = eventId;
        Titel = titel;
        Poster = poster;
        Date = date;
        Location = location;
        Description = description;
        Price = price;
    }

    public static List<Event> GetEvents()
    {
        return new List<Event>
        {
            new Event(1, "Star Wars Marathon", "img/StarWarsMar.webp", new DateTime(2024, 11, 29), "Lumière Brugge", 
                "Beleef een epische filmervaring tijdens de Star Wars Marathon in Lumière Cinema Brugge! Duik in het volledige Star Wars-universum en volg de reis van de iconische personages door actie, avontuur en de strijd tussen goed en kwaad. Bereid je voor op een onvergetelijke dag vol lightsabers, droids en de Force. Wees welkom op de ultieme beleving voor elke Star Wars-fan!", 
                24.95),

            
            new Event(2, "Ladies Night", "img/LadiesAtMov.webp", new DateTime(2024, 12, 5), "Lumière Brugge", 
                "Kom genieten van een gezellige Ladies Night in Lumière Brugge! Verwacht een avond vol leuke films, goede gesprekken en een ontspannen sfeer. Geniet van een welkomstdrankje, speciale hapjes en de beste films speciaal geselecteerd voor een geweldige avond met je vriendinnen. Het is de perfecte manier om de week af te sluiten!", 
                18.50),

            
            new Event(3, "Kids at the Movies", "img/KidsAtMov.webp", new DateTime(2024, 11, 18), "Cinema Cartoons", 
                "Breng je kinderen naar de cinema voor een magische ervaring! Tijdens 'Kids at the Movies' kunnen kinderen genieten van een spannende film in een kindvriendelijke omgeving. Er zijn leuke activiteiten en snacks speciaal voor de jonge bezoekers. Zorg dat je erbij bent voor een dag vol plezier en avontuur!", 
                10.00),

            
            new Event(4, "Comedy Night", "img/ComedyNight.webp", new DateTime(2024, 12, 12), "Lumière Antwerpen", 
                "Kom lachen tijdens de Comedy Night in Lumière Antwerpen! De beste stand-up comedians staan klaar om je een geweldige avond vol humor en plezier te bezorgen. Verwacht grappen, improvisaties en onverwachte wendingen die je de hele avond zullen laten lachen. Mis het niet, het wordt een avond om niet snel te vergeten!", 
                22.00),

            
            new Event(5, "Horror Classics", "img/ClassicHorror.webp", new DateTime(2024, 12, 15), "Lumière Mechelen", 
                "Ben je een fan van klassieke horrorfilms? Dan is de Classic Horror Movie Marathon dé perfecte avond voor jou! We tonen de meest iconische horrorfilms uit de jaren '60, '70 en '80 in hun originele staat. Het is een avond vol spanning en nostalgie, waarin je de angst en thrill van de klassieke horrorscènes opnieuw kunt beleven. Kom samen met andere horrorliefhebbers en geniet van een angstaanjagende reis door de tijd!", 
                15.00)
        };
    }
}

public class Genre
{
    public int GenreId { get; set; } = 1;
    public string GenreDescription { get; set; } = "Action";
}

public class Rating
{
    public int RatingId { get; set; } = 2;
    public string RatingDescription { get; set; } = "PG-13";
}

public class Screen
{
    public int ScreenId { get; set; } = 10;
    public int CinemaId { get; set; } = 20;
    public string Name { get; set; } = "Screen 1";
}

public class Cinema
{
    public int CinemaId { get; set; }
    public string Name { get; set; } = "Lumiere";
    public string Phone { get; set; } = "0479123456";
    public string Street { get; set; } = "Straatnaam";
    public string Nr { get; set; } = "123";
    public string City { get; set; } = "Gent";
    public string PostalCode { get; set; } = "9000";
    public string Country { get; set; } = "Belgium";
    public int SeatCapacity { get; set; }
}


// public static List<Cinema> GetMockCinemas()
// {
//     return new List<Cinema>
//     {
//         new Cinema
//         {
//             CinemaId = 1,
//             Name = "Lumi�re Mechelen",
//             Phone = "015700235",
//             Street = "rederik de Merodestraat",
//             Nr = "28",
//             City = "Mechelen",
//             PostalCode = "2800",
//             Country = "BE",
//             SeatCapacity = 250
//         },
//         new Cinema
//         {
//             CinemaId = 2,
//             Name = "Lumi�re Brugge",
//             Phone = "050343465",
//             Street = "Sint-Jakobstraat",
//             Nr = "36",
//             City = "Brugge",
//             PostalCode = "8000",
//             Country = "BE",
//             SeatCapacity = 200
//         },
//         new Cinema
//         {
//             CinemaId = 3,
//             Name = "Lumi�re Antwerpen",
//             Phone = "035005115",
//             Street = "Lakenstraat",
//             Nr = "14",
//             City = "Antwerpen",
//             PostalCode = "2000",
//             Country = "BE",
//             SeatCapacity = 300
//         },
//         new Cinema
//         {
//             CinemaId = 4,
//             Name = "Cinema Cartoons",
//             Phone = "032329632",
//             Street = "Kaasstraat",
//             Nr = "4/6",
//             City = "Antwerpen",
//             PostalCode = "2000",
//             Country = "BE",
//             SeatCapacity = 150
//         }
//     };
// }


public class Row
{
    public int RowNr { get; set; } = 5;
    public int CinemaId { get; set; } = 20;
    public int ScreenId { get; set; } = 10;
    public int NrOfSeats { get; set; } = 30;
}

public class WishList
{
    public int UserId { get; set; } = 123;
    public int ShowId { get; set; }
}

// public static List<WishList> GetMockWishList()
// {
//     return new List<WishList>
//     {
//         new WishList { UserId = 123, ShowId = 789 }, 
//         new WishList { UserId = 123, ShowId = 790 }, 
//         new WishList { UserId = 123, ShowId = 791 }  
//     };
// }


public class Voucher
{
    public int id { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsRedeemable { get; set; }
    public bool IsExpanded { get; set; }
    public String voucherCode { get; set; } = "boncode123";
}

public class TienBeurtenKaart
{
    public int id { get; set; }
    public DateTime expirationDate { get; set; }
    public int aantalResterendeBeurten { get; set; }
}


public class WishListDto
{
    public int Id { get; set; }
    public UserDto.Index? User { get; set; }
    public ShowDto.Index? Show { get; set; }
}