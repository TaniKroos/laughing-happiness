using Domain.Enums;

namespace Domain.Models
{
    public class Ticket
    {
        public Guid Id { get; }
        public Guid VehicleId { get; }
        public VehicleType VehicleType { get; }
        public Guid SlotId { get; }
        public DateTime EntryTime { get; }
        public bool IsActive { get; private set; }

        public Ticket(Guid vehicleId, VehicleType vehicleType, Guid slotId)
        {
            Id = Guid.NewGuid();
            VehicleId = vehicleId;
            VehicleType = vehicleType;
            SlotId = slotId;
            EntryTime = DateTime.UtcNow;
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
