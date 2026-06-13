using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rise.Domain.Users;

namespace Rise.Persistence.Configurations.Wishlists
{
    public class WishlistConfiguration : IEntityTypeConfiguration<Wishlist>
    {
        public void Configure(EntityTypeBuilder<Wishlist> builder)
        {
            // Tabelnaam
            builder.ToTable("Wishlists");

            // Primaire sleutel
            builder.HasKey(w => w.Id);


            builder.HasOne(w => w.User)
                .WithMany()
                .HasForeignKey("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(w => w.Show)
               .WithMany() 
               .HasForeignKey(w => w.ShowId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade); 

            // Optional: Indexes
            builder.HasIndex(w => new { w.UserId, w.ShowId })
                .HasDatabaseName("IX_Wishlists_UserId_ShowId")
                .IsUnique();

        }
    }
}
