using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Core.Contracts
{
    public class FixedCashAmountCalculator : IRebateCalculator
    {
        public IncentiveType Incentive => IncentiveType.FixedCashAmount;

        public bool IsApplicable(Rebate rebate, Product product, CalculateRebateRequest request) =>
            rebate != null &&
            rebate.Incentive == Incentive && 
            product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount) &&
            rebate.Amount > 0;

        public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request) => rebate.Amount;
    }
}
