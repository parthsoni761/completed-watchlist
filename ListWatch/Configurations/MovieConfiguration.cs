using ListWatch.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListWatch.Data.Configurations
{
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Title).IsRequired().HasMaxLength(250);

            // This unique index is crucial. It prevents you from ever storing
            // the same movie or TV show in your database more than once.
            builder.HasIndex(m => new { m.TmdId, m.ItemType }).IsUnique();
        }
    }
}