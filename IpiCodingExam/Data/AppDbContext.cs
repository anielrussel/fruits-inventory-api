using IpiCodingExam.Entities;
using Microsoft.EntityFrameworkCore;

namespace IpiCodingExam.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Fruit> Fruits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Fruit>().ToTable("FRUITS");
        }
    }
}
