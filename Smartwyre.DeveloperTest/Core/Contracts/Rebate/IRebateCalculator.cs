using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Core.Contracts
{
    public interface IRebateCalculator
    {
        IncentiveType Incentive { get; }

        bool IsApplicable(Rebate rebate, Product product, CalculateRebateRequest request);

        decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request);
    }
}
