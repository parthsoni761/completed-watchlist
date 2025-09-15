using ListWatch.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListWatch.Data.Configurations
{
    public class WatchListItemsConfiguration : IEntityTypeConfiguration<WatchListItems>
    {
        public void Configure(EntityTypeBuilder<WatchListItems> builder)
        {
            builder.HasKey(w => w.Id);
            builder.Property(w => w.Status).IsRequired().HasMaxLength(50);

            // This table acts as a "link" between a User and a Movie,
            // so the foreign keys to those tables are required.
            builder.HasOne(w => w.User)
                   .WithMany(u => u.WatchListItems)
                   .HasForeignKey(w => w.UserId)
                   .IsRequired();

            builder.HasOne(w => w.Movie)
                   .WithMany(m => m.WatchListItems)
                   .HasForeignKey(w => w.MovieId)
                   .IsRequired();
        }
    }
}