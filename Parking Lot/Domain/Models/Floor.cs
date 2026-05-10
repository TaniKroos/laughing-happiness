using Domain.Enums;
using Domain.Models;

namespace Domain.Models
{
    public class Floor
    {
        public Guid Id { get; }
        public int FloorNumber { get; set; }
        public List<Slot> Slots { get; }

        public Floor(int floorNumber)
        {
            Id = Guid.NewGuid();
            FloorNumber = floorNumber;
            Slots = new List<Slot>();
        }

        public void AddSlot(Slot slot)
        {
            Slots.Add(slot);
        }

        public List<Slot> GetAvailableSlots(VehicleType vehicleType)
        {
            return Slots.Where(s => s.SlotType == (SlotType)vehicleType && !s.IsOccupied).ToList();
        }

        public override string ToString()
        {
            return $"Floor {FloorNumber} with {Slots.Count} slots";
        }
    }
}
