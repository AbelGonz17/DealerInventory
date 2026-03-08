using DealerInventory.API.Domain.Enums;

namespace DealerInventory.API.Domain.Entities
{
    public class VehicleHistory
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public decimal? OldPrice { get; set; }
        public decimal? NewPrice { get; set; }
        public VehicleStatus? OldStatus { get; set; }
        public VehicleStatus? NewStatus { get; set; }
        public DateTime ChangeAt { get; set; } = DateTime.UtcNow;

        public Vehicle Vehicle { get; set; } = null!;

    }
}
