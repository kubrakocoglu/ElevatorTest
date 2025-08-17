using ElevatorTest.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace ElevatorTest
{
    public class ElevatorDbContext : DbContext
    {
        public DbSet<ElevatorLog> ElevatorLogs { get; set; }
        public DbSet<ElevatorRequest> ElevatorRequests { get; set; }
        public DbSet<AnalyzeLog> AnalyzeLog {  get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "elevator.db");
            optionsBuilder.UseSqlite("Data Source = elevator.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<ElevatorRequest>();
        }
    }
}
