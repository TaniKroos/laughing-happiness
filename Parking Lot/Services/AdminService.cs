using Domain.Enums;
using Domain.Models;
using Repository.Interfaces;

namespace Services
{
    public class AdminService
    {
        private readonly IFloorRepo _floorRepo;
        private readonly ISlotRepo _slotRepo;
        private readonly IPricingRuleRepo _pricingRuleRepo;

        public AdminService(IFloorRepo floorRepo, ISlotRepo slotRepo, IPricingRuleRepo pricingRuleRepo)
        {
            _floorRepo = floorRepo;
            _slotRepo = slotRepo;
            _pricingRuleRepo = pricingRuleRepo;
        }

        public Floor AddFloor(int floorNumber)
        {
            var existing = _floorRepo.FindByFloorNumber(floorNumber);
            if (existing != null)
                throw new InvalidOperationException($"Floor {floorNumber} already exists");

            var floor = new Floor(floorNumber);
            _floorRepo.Save(floor);
            return floor;
        }

        public Slot AddSlot(int floorNumber, SlotType slotType)
        {
            var floor = _floorRepo.FindByFloorNumber(floorNumber);
            if (floor == null)
                throw new InvalidOperationException($"Floor {floorNumber} does not exist");

            var slot = new Slot(slotType, floorNumber);
            _slotRepo.Save(slot);
            floor.AddSlot(slot);
            _floorRepo.Save(floor);
            return slot;
        }

        public void UpdatePricing(VehicleType vehicleType, double ratePerHour, double flatRate)
        {
            var rule = _pricingRuleRepo.FindByVehicleType(vehicleType);
            if (rule == null)
            {
                rule = new PricingRule(vehicleType, ratePerHour, flatRate, RuleType.Hourly);
            }
            else
            {
                rule.UpdatePricing(ratePerHour, flatRate);
            }
            _pricingRuleRepo.Save(rule);
        }

        public string GetParkingStatus()
        {
            var floors = _floorRepo.GetAllFloors();
            var status = new List<string>();

            foreach (var floor in floors)
            {
                var totalSlots = floor.Slots.Count;
                var occupiedSlots = floor.Slots.Count(s => s.IsOccupied);
                var availableSlots = totalSlots - occupiedSlots;
                status.Add($"Floor {floor.FloorNumber}: {availableSlots}/{totalSlots} available");
            }

            return string.Join("\n", status);
        }
    }
}
