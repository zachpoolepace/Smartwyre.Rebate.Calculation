using Smartwyre.DeveloperTest.Core.Contracts;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;
using System;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IRebateCalculatorFactory _rebateFactory;

    public RebateService(IRebateCalculatorFactory factory)
    {
        _rebateFactory = factory;
    }
    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));

        //  Can break this to repositories as well
        var rebateDataStore = new RebateDataStore();
        var productDataStore = new ProductDataStore();
        Rebate rebate = rebateDataStore.GetRebate(request.RebateIdentifier);
        Product product = productDataStore.GetProduct(request.ProductIdentifier);

        //  Factory method
        var calculator = _rebateFactory.Resolve(rebate.Incentive);

        if (!calculator.IsApplicable(rebate, product, request))
            return new CalculateRebateResult { Success = false };

        var rebateAmount = calculator.Calculate(rebate, product, request);
        var storeRebateDataStore = new RebateDataStore();
        storeRebateDataStore.StoreCalculationResult(rebate, rebateAmount);
        return new CalculateRebateResult { Success = true };
    }
}
