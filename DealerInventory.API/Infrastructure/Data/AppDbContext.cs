using DealerInventory.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DealerInventory.API.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Vehicle> Vehicles { get; set; } = null!;
        public DbSet<VehicleHistory> VehicleHistories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {           
            //Soft delete filter for Vehicles
            modelBuilder.Entity<Vehicle>().
                HasQueryFilter(v => !v.IsDeleted);

            //VIN should be unique
            modelBuilder.Entity<Vehicle>().
                HasIndex(v => v.VIN).
                IsUnique();

            //Price accuracy
            modelBuilder.Entity<Vehicle>().
                Property(v => v.Price).
                HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
