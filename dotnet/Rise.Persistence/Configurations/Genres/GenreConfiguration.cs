using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Rise.Domain.Genres;


namespace Rise.Persistence.Genres;

/// <summary>
/// Specific configuration for <see cref="Genre"/>.
/// </summary>
internal class GenreConfiguration : EntityConfiguration<Genre>
{
    public override void Configure(EntityTypeBuilder<Genre> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Description).HasMaxLength(250);
        builder.Property(t => t.CreatedAt)
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(t => t.UpdatedAt)
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(t => t.IsDeleted)
                   .HasColumnType("bit")
                   .HasDefaultValue(false);
        
    }
}
