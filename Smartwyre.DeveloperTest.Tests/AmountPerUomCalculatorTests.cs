using Smartwyre.DeveloperTest.Core.Contracts;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests
{
    public class AmountPerUomCalculatorTests
    {
        private static Rebate Rebate(decimal amount) => new() { Incentive = IncentiveType.AmountPerUom, Amount = amount };
        private static Product Product(SupportedIncentiveType flags) => new() { SupportedIncentives = flags };
        private static CalculateRebateRequest Request(decimal vol) => new() { Volume = vol };

        [Fact]
        public void IsApplicable_true_when_supported_and_positive_amount_and_volume()
        {
            var calc = new AmountPerUomCalculator();
            Assert.True(calc.IsApplicable(Rebate(5m), Product(SupportedIncentiveType.AmountPerUom), Request(10)));
        }
    }
}
