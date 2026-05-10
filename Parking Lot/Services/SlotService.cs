using Domain.Enums;
using Domain.Models;
using Repository.Interfaces;

namespace Services
{
    public class SlotService
    {
        private readonly ISlotRepo _slotRepo;
        private readonly IFloorRepo _floorRepo;

        public SlotService(ISlotRepo slotRepo, IFloorRepo floorRepo)
        {
            _slotRepo = slotRepo;
            _floorRepo = floorRepo;
        }

        public Slot? AllocateSlot(VehicleType vehicleType)
        {
            var slot = _slotRepo.FindAvailableSlot(vehicleType);
            if (slot == null)
                return null;

            slot.IsOccupied = true;
            _slotRepo.Save(slot);
            return slot;
        }

        public void ReleaseSlot(Guid slotId)
        {
            var slot = _slotRepo.FindById(slotId);
            if (slot != null)
            {
                slot.IsOccupied = false;
                _slotRepo.Save(slot);
            }
        }
    }
}
