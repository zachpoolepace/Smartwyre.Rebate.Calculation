using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Smartwyre.DeveloperTest.Core.Contracts
{
    public class RebateCalculatorFactory : IRebateCalculatorFactory
    {
        private readonly IReadOnlyDictionary<IncentiveType, IRebateCalculator> _map;

        public RebateCalculatorFactory(IEnumerable<IRebateCalculator> calculators)
        {
            _map = calculators.ToDictionary(c => c.Incentive);
        }

        public IRebateCalculator Resolve(IncentiveType incentiveType) =>
            _map.TryGetValue(incentiveType, out var calc) ? calc : throw new NotSupportedException($"No supported incentive type for {incentiveType}");
    }
}
