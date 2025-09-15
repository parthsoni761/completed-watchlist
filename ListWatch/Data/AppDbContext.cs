using ListWatch.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ListWatch.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Define the tables in your database
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<WatchListItems> WatchListItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // This command scans the project and automatically applies all IEntityTypeConfiguration classes
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}