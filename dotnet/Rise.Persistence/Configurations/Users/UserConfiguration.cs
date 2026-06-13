using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rise.Domain.Users;

namespace Rise.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Tabelnaam
        builder.ToTable("Users");

        // Primaire sleutel
        builder.HasKey(u => u.Id);

        // Eigenschappen configureren
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(100);

        //Opslaan van Auth0Id voor authenticatie
        builder.Property(u => u.AuthId)
            .IsRequired()
            .HasMaxLength(100);

        // Relatie met Cinema
        builder.HasOne(u => u.FavoriteCinema)
            .WithMany() // Geen collectie in Cinema
            .IsRequired(false) // Favoriete cinema is optioneel
            .OnDelete(DeleteBehavior.NoAction); // Beperkt verwijderen van gerelateerde cinemas

        // Indexen toevoegen
        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("IX_User_Email");
        
        builder.HasIndex(u => u.AuthId)
            .IsUnique()
            .HasDatabaseName("IX_User_AuthId");
        
    }
}

