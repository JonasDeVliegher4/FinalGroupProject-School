using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rise.Domain.Giftcard;
using Rise.Domain.Users;

namespace Rise.Persistence.Configurations
{
    public class GiftcardConfiguration : IEntityTypeConfiguration<Giftcard>
    {
        public void Configure(EntityTypeBuilder<Giftcard> builder)
        {
            
            builder.ToTable("Giftcards");

           
            builder.HasKey(g => g.Id);

            
            builder.HasOne(g => g.User)
                .WithMany() 
                .HasForeignKey("UserId") 
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade); 

            
            builder.Property(g => g.ValueDate)
                .IsRequired();

            builder.Property(g => g.IsUsed)
                .IsRequired();

           
        }
    }
}
