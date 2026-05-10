using Domain.Enums;
using Domain.Models;

namespace Repository.Interfaces
{
    public interface ISlotRepo
    {
        void Save(Slot slot);
        Slot? FindById(Guid id);
        Slot? FindAvailableSlot(VehicleType vehicleType);
    }
}
