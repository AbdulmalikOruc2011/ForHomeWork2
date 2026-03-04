using Microsoft.EntityFrameworkCore;
using ForHomeWork.Entities;
namespace ForHomeWork.DataAccess
{
    public class TrainOneToOneDbContext : DbContext
    {
        public DbSet<Train> Trains { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Travel> Travels { get; set; }
        public DbSet<WaitPoint> WaitPoints { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\ProjectModels;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }
    }
}
