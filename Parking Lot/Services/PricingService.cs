using Domain.Enums;
using Domain.Models;
using Repository.Interfaces;

namespace Services
{
    public class PricingService
    {
        private readonly IPricingRuleRepo _pricingRuleRepo;

        public PricingService(IPricingRuleRepo pricingRuleRepo)
        {
            _pricingRuleRepo = pricingRuleRepo;
        }

        public double CalculateFee(VehicleType vehicleType, DateTime entryTime, DateTime exitTime)
        {
            var rule = _pricingRuleRepo.FindByVehicleType(vehicleType);
            if (rule == null)
                throw new InvalidOperationException($"No pricing rule found for vehicle type: {vehicleType}");

            var duration = exitTime - entryTime;
            var hours = Math.Ceiling(duration.TotalHours);

            var hourlyFee = hours * rule.RatePerHour;

            return Math.Min(hourlyFee, rule.FlatRate);
        }
    }
}
