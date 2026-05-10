using Domain.Models;

namespace Repository.Interfaces
{
    public interface IFloorRepo
    {
        void Save(Floor floor);
        Floor? FindByFloorNumber(int floorNumber);
        List<Floor> GetAllFloors();
    }
}
