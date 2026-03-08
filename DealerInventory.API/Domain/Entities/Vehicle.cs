using DealerInventory.API.Domain.Enums;

namespace DealerInventory.API.Domain.Entities
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public string Color { get; set; } = string.Empty;
        public string VIN { get; set; } = string.Empty;
        public VehicleStatus Status { get; set; } = VehicleStatus.Available;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<VehicleHistory> History { get; set; } = new List<VehicleHistory>();
    }
}
