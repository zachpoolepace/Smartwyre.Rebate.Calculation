using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Core.Contracts
{
    public class AmountPerUomCalculator : IRebateCalculator
    {
        public IncentiveType Incentive => IncentiveType.AmountPerUom;

        public bool IsApplicable(Rebate rebate, Product product, CalculateRebateRequest request) =>
            rebate != null &&
            product != null &&
            rebate.Incentive == Incentive &&
            product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom) &&
            rebate.Amount > 0 &&
            request.Volume > 0;

        public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request) => rebate.Amount * request.Volume;
    }
}
