using Domain.Enums;
using Domain.Models;
using Repository.Interfaces;

namespace Repository.Implementations
{
    public class InMemorySlotRepo : ISlotRepo
    {
        private readonly Dictionary<Guid, Slot> _slots = new();

        public void Save(Slot slot)
        {
            _slots[slot.SlotId] = slot;
        }

        public Slot? FindById(Guid id)
        {
            return _slots.TryGetValue(id, out var slot) ? slot : null;
        }

        public Slot? FindAvailableSlot(VehicleType vehicleType)
        {
            var slotType = (SlotType)vehicleType;
            return _slots.Values.FirstOrDefault(s => s.SlotType == slotType && !s.IsOccupied);
        }
    }
}
