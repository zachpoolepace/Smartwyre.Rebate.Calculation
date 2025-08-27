using Smartwyre.DeveloperTest.Core.Contracts;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests
{
    public class FixedRateRebateCalculatorTests
    {
        private static Rebate Rebate(decimal amount, decimal percentage) => new() { Incentive = IncentiveType.FixedRateRebate, Amount = amount, Percentage = percentage };
        private static Product Product(decimal price, SupportedIncentiveType flags = SupportedIncentiveType.FixedRateRebate) => new() { Price = price, SupportedIncentives = flags };
        private static CalculateRebateRequest Request(decimal volume = 1) => new() { Volume = volume };

        [Fact]
        public void IsApplicable_true_when_supported_and_positive_percentage_and_price()
        {
            var calc = new FixedRateRebateCalculator();
            Assert.True(calc.IsApplicable(Rebate(0.1m, 1), Product(200m), Request(1)));
        }
    }
}