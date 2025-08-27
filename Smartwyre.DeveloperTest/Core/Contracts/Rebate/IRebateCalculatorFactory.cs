using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Core.Contracts
{
    public interface IRebateCalculatorFactory
    {
        IRebateCalculator Resolve(IncentiveType incentiveType);
    }
}
