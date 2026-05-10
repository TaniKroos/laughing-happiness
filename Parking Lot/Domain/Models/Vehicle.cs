using Domain.Enums;

namespace Domain.Models
{
    public class Vehicle
    {
        public Guid Id { get; }
        public string LicensePlate { get; }
        public VehicleType VehicleType { get; }

        public Vehicle(string licensePlate, VehicleType vehicleType)
        {
            Id = Guid.NewGuid();
            LicensePlate = licensePlate;
            VehicleType = vehicleType;
        }
    }
}
