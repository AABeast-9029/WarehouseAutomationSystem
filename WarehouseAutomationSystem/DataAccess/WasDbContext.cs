using Microsoft.EntityFrameworkCore;
using WarehouseAutomationSystem.Models;

namespace WarehouseAutomationSystem.DataAccess
{
    public class WasDbContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public DbSet<Resources> Resources { get; set; } = null!;
        public DbSet<UnitOfMeasure> UnitOfMeasure { get; set; } = null!;
        public DbSet<ReceiptDocument> ReceiptDocument { get; set; } = null!;
        public DbSet<Receipts> Receipts { get; set; } = null!;

        public WasDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(_configuration.GetConnectionString("DatabaseCon"));
        }
    }
}
