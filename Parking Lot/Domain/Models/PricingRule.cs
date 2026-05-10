using Domain.Enums;

namespace Domain.Models
{
    public class PricingRule
    {
        public Guid Id { get; }
        public VehicleType VehicleType { get; }
        public double RatePerHour { get; private set; }
        public double FlatRate { get; private set; }
        public RuleType RuleType { get; }

        public PricingRule(VehicleType vehicleType, double ratePerHour, double flatRate, RuleType ruleType)
        {
            Id = Guid.NewGuid();
            VehicleType = vehicleType;
            RatePerHour = ratePerHour;
            FlatRate = flatRate;
            RuleType = ruleType;
        }

        public void UpdatePricing(double ratePerHour, double flatRate)
        {
            RatePerHour = ratePerHour;
            FlatRate = flatRate;
        }
    }
}
