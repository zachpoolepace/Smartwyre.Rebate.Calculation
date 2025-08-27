using Smartwyre.DeveloperTest.Core.Contracts;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using System;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {
        var calculators = new IRebateCalculator[]
        {
            new FixedCashAmountCalculator(),
            new FixedRateRebateCalculator(),
            new AmountPerUomCalculator()
        };

        IRebateCalculatorFactory factory = new RebateCalculatorFactory(calculators);
        IRebateService service = new RebateService(factory);
        //  This is just dummy data. we can use console or UI to get data
        var result = service.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "100",
            ProductIdentifier = "100",
            Volume = 100
        });

        Console.WriteLine(result.Success ? $"Success." : "Calculation failed.");
    }
}
