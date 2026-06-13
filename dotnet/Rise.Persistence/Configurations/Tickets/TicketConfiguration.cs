using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rise.Domain.Tickets;

namespace Rise.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        // Tabelnaam
        builder.ToTable("Tickets");

        // Primaire sleutel
        builder.HasKey(t => t.Id);

        // Relatie met Showing
        builder.HasOne(t => t.Showing)
            .WithMany() // Geen collectie in Showing
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade); // Verwijderen van Showing verwijdert gekoppelde Tickets

        // Relatie met User
        builder.HasOne(t => t.User)
            .WithMany() // Geen collectie in User
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction); // Verwijderen van een User mag niet de Tickets verwijderen

        // Indexen toevoegen (optioneel)
        builder.HasIndex(t => t.Id)
            .HasDatabaseName("IX_Ticket_Id");
    }
}
