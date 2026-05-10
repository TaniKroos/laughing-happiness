using Domain.Enums;

namespace Domain.Models
{
    public class Slot
    {
        public Guid SlotId { get; }
        public SlotType SlotType { get; set; }
        public int FloorNumber { get; set; }
        public bool IsOccupied { get; set; }

        public Slot(SlotType slotType, int floorNumber)
        {
            SlotId = Guid.NewGuid();
            SlotType = slotType;
            FloorNumber = floorNumber;
            IsOccupied = false;
        }
    }
}
