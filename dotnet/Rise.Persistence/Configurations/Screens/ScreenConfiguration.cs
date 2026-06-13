using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rise.Domain.Cinemas;

namespace Rise.Persistence.Configurations;

public class ScreenConfiguration : IEntityTypeConfiguration<Screen>
{
    public void Configure(EntityTypeBuilder<Screen> builder)
    {
        builder.ToTable("Screens");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.SeatCapacity)
            .IsRequired();

       
        builder.HasOne(s => s.Cinema)
            .WithMany()  
            .HasForeignKey("CinemaId")  
            .OnDelete(DeleteBehavior.Cascade);  
    }
}
