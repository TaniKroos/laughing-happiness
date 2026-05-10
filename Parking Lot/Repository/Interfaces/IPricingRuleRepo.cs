using Domain.Enums;
using Domain.Models;

namespace Repository.Interfaces
{
    public interface IPricingRuleRepo
    {
        void Save(PricingRule rule);
        PricingRule? FindByVehicleType(VehicleType vehicleType);
        void Update(PricingRule rule);
    }
}
