
using Microsoft.EntityFrameworkCore;
using train.Models;

namespace train.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<train.Models.Train> Trains { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TrainDatabase;Integrated Security=True;TrustServerCertificate=True;");
        }
    }
}
