using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rise.Domain.Shows;

namespace Rise.Persistence.Configurations;

public class ShowingConfiguration : IEntityTypeConfiguration<Showing>
{
    public void Configure(EntityTypeBuilder<Showing> builder)
    {
    
        builder.ToTable("Showings");

        
        builder.HasKey(s => s.Id);

        
        builder.Property(s => s.ShowTime)
            .IsRequired();

        builder.Property(s => s.ShowDate)
            .IsRequired();

        builder.Property(s => s.Price)
            .IsRequired()
            .HasColumnType("float"); 

      
        builder.HasOne(s => s.Screen)
            .WithMany() 
            .HasForeignKey("ScreenId") 
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict); 



        builder.HasOne(s => s.Show)
            .WithMany()
            .HasForeignKey("ShowId") 
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade); 

        
    }
}

