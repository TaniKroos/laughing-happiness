using Domain.Models;
using Repository.Interfaces;

namespace Repository.Implementations
{
    public class InMemoryFloorRepo : IFloorRepo
    {
        private readonly Dictionary<int, Floor> _floors = new();

        public void Save(Floor floor)
        {
            _floors[floor.FloorNumber] = floor;
        }

        public Floor? FindByFloorNumber(int floorNumber)
        {
            return _floors.TryGetValue(floorNumber, out var floor) ? floor : null;
        }

        public List<Floor> GetAllFloors()
        {
            return _floors.Values.ToList();
        }
    }
}
