using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rise.Domain.Events;
using Rise.Domain.Cinemas;

namespace Rise.Persistence.Configurations
{
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
         
            builder.ToTable("Events");

       
            builder.HasKey(e => e.Id);

         
            builder.Property(e => e.Titel)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.Poster)
                .IsRequired();

            builder.Property(e => e.Date)
                .IsRequired();

            builder.Property(e => e.Description)
                .IsRequired()
                .HasColumnType("text");

            builder.Property(e => e.Price)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            
            builder.HasOne(e => e.Location)
                .WithMany() 
                .HasForeignKey("LocationId") 
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade); 

        }
    }
}
