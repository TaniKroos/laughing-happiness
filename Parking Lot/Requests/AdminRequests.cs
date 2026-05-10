using Domain.Enums;

namespace Requests
{
    public class AddFloorRequest
    {
        public int FloorNumber { get; set; }
    }

    public class AddSlotRequest
    {
        public int FloorNumber { get; set; }
        public SlotType SlotType { get; set; }
    }

    public class UpdatePricingRequest
    {
        public VehicleType VehicleType { get; set; }
        public double RatePerHour { get; set; }
        public double FlatRate { get; set; }
    }
}