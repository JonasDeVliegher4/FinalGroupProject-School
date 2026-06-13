using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rise.Domain.Shows;

namespace Rise.Persistence.Configurations;

public class ShowConfiguration : IEntityTypeConfiguration<Show>
{
    public void Configure(EntityTypeBuilder<Show> builder)
    {
        // Tabelnaam
        builder.ToTable("Shows");

        // Primaire sleutel
        builder.HasKey(s => s.Id);

        // Eigenschappen configureren
        builder.Property(s => s.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Directors)
            .HasMaxLength(200);

        builder.Property(s => s.Language)
            .HasMaxLength(50);

        builder.Property(s => s.ReleaseDate)
            .IsRequired();

        builder.Property(s => s.Duration)
            .IsRequired();

        builder.Property(s => s.Subtitles)
            .HasMaxLength(100);

        builder.Property(s => s.Guide)
            .HasMaxLength(200);

        builder.Property(s => s.Synopsis)
            .HasColumnType("nvarchar(max)"); // Voor langere teksten

        builder.Property(s => s.Poster)
            .HasMaxLength(500);

        builder.Property(s => s.TrailerUrl)
           .HasMaxLength(200); 

        builder.Property(s => s.ShowShot)
            .HasMaxLength(500);

        // Relatie met Genre
        builder.HasOne(s => s.Genre)
            .WithMany() // Geen collectie in Genre
            .HasForeignKey("GenreId") 
            .IsRequired(false) // Genre is optioneel
            .OnDelete(DeleteBehavior.Restrict); // Beperkt verwijderen van gerelateerde genres

        // Indexen toevoegen (optioneel)
        builder.HasIndex(s => s.Title)
            .HasDatabaseName("IX_Show_Title");
    }
}

