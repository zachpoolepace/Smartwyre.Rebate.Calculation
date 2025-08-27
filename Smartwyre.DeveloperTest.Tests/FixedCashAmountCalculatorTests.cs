using Smartwyre.DeveloperTest.Core.Contracts;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests
{
    public class FixedCashAmountCalculatorTests
    {
        private static Rebate Rebate(decimal amount) => new() { Incentive = IncentiveType.FixedCashAmount, Amount = amount };
        private static Product Product(SupportedIncentiveType flags) => new() { SupportedIncentives = flags };
        private static CalculateRebateRequest Request(decimal volume = 1) => new() { Volume = volume };

        [Fact]
        public void IsApplicable_true_when_supported_and_positive_amount()
        {
            var calc = new FixedCashAmountCalculator();
            Assert.True(calc.IsApplicable(Rebate(100), Product(SupportedIncentiveType.FixedCashAmount), Request()));
        }

        [Theory]
        [InlineData(-10)]
        public void IsApplicable_false_when_amount_not_positive(decimal amount)
        {
            var calc = new FixedCashAmountCalculator();
            Assert.False(calc.IsApplicable(Rebate(amount), Product(SupportedIncentiveType.FixedCashAmount), Request()));
        }

        [Fact]
        public void IsApplicable_false_when_not_supported_by_product()
        {
            var calc = new FixedCashAmountCalculator();
            Assert.False(calc.IsApplicable(Rebate(100), Product(SupportedIncentiveType.FixedRateRebate), Request()));
        }
    }
}
