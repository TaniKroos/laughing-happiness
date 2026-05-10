using Domain.Enums;
using Domain.Models;
using Repository.Interfaces;

namespace Repository.Implementations
{
    public class InMemoryPricingRuleRepo : IPricingRuleRepo
    {
        private readonly Dictionary<VehicleType, PricingRule> _rules = new();

        public void Save(PricingRule rule)
        {
            _rules[rule.VehicleType] = rule;
        }

        public PricingRule? FindByVehicleType(VehicleType vehicleType)
        {
            return _rules.TryGetValue(vehicleType, out var rule) ? rule : null;
        }

        public void Update(PricingRule rule)
        {
            _rules[rule.VehicleType] = rule;
        }
    }
}
