using Microsoft.EntityFrameworkCore;
using OrderDayProject.Entities;

namespace OrderDayProject.Context
{
    public class DemoContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=Tufan;initial catalog=SignalRDemoDb;integrated Security=true;trust server certificate=true;");
        }
        public DbSet<Order> Orders { get; set; }
    }
}
