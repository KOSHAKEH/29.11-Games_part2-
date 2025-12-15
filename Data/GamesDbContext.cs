using Games.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Games.Data
{
    public class GamesDbContext : DbContext
    {
        public DbSet<Game> Games { get; set; } = null!;

        public GamesDbContext(DbContextOptions<GamesDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>(entity =>
            {
                entity.HasKey(g => g.Id);
                entity.Property(g => g.Title).IsRequired().HasMaxLength(200);
                entity.Property(g => g.Studio).IsRequired().HasMaxLength(150);
                entity.Property(g => g.Genre).IsRequired().HasMaxLength(100);
                entity.Property(g => g.CopiesSold).HasDefaultValue(0);
            });
        }
    }
}