using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Core.Contracts
{
    public class FixedRateRebateCalculator : IRebateCalculator
    {
        public IncentiveType Incentive => IncentiveType.FixedRateRebate;

        public bool IsApplicable(Rebate rebate, Product product, CalculateRebateRequest request) =>
            rebate != null &&
            product != null &&
            rebate.Incentive == Incentive &&
            product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate) &&
            rebate.Percentage > 0 &&
            product.Price > 0 &&
            request.Volume > 0;

        public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request) => product.Price * rebate.Percentage * request.Volume;
    }
}
