using Domain.Enums;

namespace Requests
{
    public class EntryRequest
    {
        public string LicensePlate { get; set; } = string.Empty;
        public VehicleType VehicleType { get; set; }
    }
}