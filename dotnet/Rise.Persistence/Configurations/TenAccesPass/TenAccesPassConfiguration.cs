using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rise.Domain.TenAccesPass;
using Rise.Domain.Users;

namespace Rise.Persistence.Configurations
{
    public class TenAccesPassConfiguration : IEntityTypeConfiguration<TenAccesPass>
    {
        public void Configure(EntityTypeBuilder<TenAccesPass> builder)
        {
            // Tabelnaam
            builder.ToTable("TenAccesPass");

            // Primaire sleutel
            builder.HasKey(t => t.Id);

           
            builder.HasOne(t => t.User)
                .WithMany() 
                .HasForeignKey("UserId") 
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade); 

            
            builder.Property(t => t.ActivationCode)
                .IsRequired()
                .HasMaxLength(50); 

            builder.Property(t => t.ValueDate)
                .IsRequired();

            builder.Property(t => t.NumberOfUsesRemaining)
                .IsRequired();

            
        }
    }
}
