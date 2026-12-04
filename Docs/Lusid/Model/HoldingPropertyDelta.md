# Finbourne.Sdk.Lusid.Model.HoldingPropertyDelta

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **HoldingPropertyKey** | **string** | Required | The running balance on the holding to adjust. Allowed values: &#39;CommittedCapital&#39;, &#39;UncalledCommitment&#39;, &#39;PaidInCapital&#39;, &#39;ReturnedCapital&#39;, &#39;RecallableCapital&#39;, &#39;NonRecallableCapital&#39;, &#39;ExcessCapitalReturned&#39;, &#39;RecalledCapital&#39;, &#39;PaidInCapitalPortfolioCcy&#39;, &#39;ReturnedCapitalPortfolioCcy&#39;, &#39;ExcessCapitalReturnedPortfolioCcy&#39;, &#39;TotalDistributions&#39;, &#39;CallsOutsideCommitment&#39;, &#39;TotalDistributionsPortfolioCcy&#39;, &#39;CallsOutsideCommitmentPortfolioCcy&#39;, &#39;FundedCapital&#39; and &#39;UnfundedCapital&#39;. The &#39;...PortfolioCcy&#39; balances are the same balances in the portfolio&#39;s base currency, each movement converted at its own RateToPortfolio on the day it was booked and never re-translated at a later spot rate; source them from &#39;PortfolioAmount&#39;, or from &#39;PortfolioAmountAtAverageRate&#39; to unwind one at the average rate it was built at. &#39;TotalDistributions&#39; is the cumulative distributions from the fund, gross of carry and tax withheld and excluding returns of excess; &#39;CallsOutsideCommitment&#39; is the cumulative capital paid outside the commitment. &#39;ExcessCapitalReturned&#39; is the cumulative excess capital the fund has handed back, kept separately because a return of excess lowers PaidInCapital and restores UncalledCommitment at the same time. &#39;UnfundedCapital&#39; is a deprecated alias of &#39;UncalledCommitment&#39;; &#39;FundedCapital&#39; is served as PaidInCapital less ReturnedCapital and new configuration should target those two instead. Available values: CommittedCapital, FundedCapital, UnfundedCapital, RecallableCapital, NonRecallableCapital, PaidInCapital, ReturnedCapital, UncalledCommitment, ExcessCapitalReturned, RecalledCapital, PaidInCapitalPortfolioCcy, ReturnedCapitalPortfolioCcy, ExcessCapitalReturnedPortfolioCcy, TotalDistributions, CallsOutsideCommitment, TotalDistributionsPortfolioCcy, CallsOutsideCommitmentPortfolioCcy, CashOnAccount. |
| **Source** | **string** | Required | The movement value that sources the adjustment. Allowed values: &#39;Amount&#39; (the movement&#39;s signed amount in transaction currency), &#39;Units&#39; (the movement&#39;s signed units), &#39;PortfolioAmount&#39; (the movement&#39;s signed amount converted to portfolio currency), &#39;ProportionOfBalance&#39; (the movement&#39;s amount is read as a proportion between 0 and 1 of the balance already held under the key, and the adjustment is that proportion of the balance rounded to the holding currency&#39;s minor unit) and &#39;PortfolioAmountAtAverageRate&#39; (the movement&#39;s signed amount converted to portfolio currency at the average rate the balance was built at, that is the balance over its holding-currency twin before the movement, or at the movement&#39;s own rate when the twin holds nothing; used to unwind a portfolio-currency balance at the rates it was built at). &#39;PortfolioAmount&#39; and &#39;PortfolioAmountAtAverageRate&#39; are accepted only on the &#39;...PortfolioCcy&#39; keys, which are kept in the portfolio&#39;s base currency; &#39;Units&#39; is not accepted on any key. Available values: Amount, Units, PortfolioAmount, ProportionOfBalance, PortfolioAmountAtAverageRate. |
| **Direction** | **string** | Required | Whether the sourced value increases or decreases the balance. Allowed values: &#39;Increase&#39; and &#39;Decrease&#39;. Available values: Increase, Decrease. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new HoldingPropertyDelta(
    holdingPropertyKey: "...",  // required — The running balance on the holding to adjust. Allowed values: &#39;CommittedCapital&#39;, &#39;UncalledCommitment&#39;, &#39;PaidInCapital&#39;, &#39;ReturnedCapital&#39;, &#39;RecallableCapital&#39;, &#39;NonRecallableCapital&#39;, &#39;ExcessCapitalReturned&#39;, &#39;RecalledCapital&#39;, &#39;PaidInCapitalPortfolioCcy&#39;, &#39;ReturnedCapitalPortfolioCcy&#39;, &#39;ExcessCapitalReturnedPortfolioCcy&#39;, &#39;TotalDistributions&#39;, &#39;CallsOutsideCommitment&#39;, &#39;TotalDistributionsPortfolioCcy&#39;, &#39;CallsOutsideCommitmentPortfolioCcy&#39;, &#39;FundedCapital&#39; and &#39;UnfundedCapital&#39;. The &#39;...PortfolioCcy&#39; balances are the same balances in the portfolio&#39;s base currency, each movement converted at its own RateToPortfolio on the day it was booked and never re-translated at a later spot rate; source them from &#39;PortfolioAmount&#39;, or from &#39;PortfolioAmountAtAverageRate&#39; to unwind one at the average rate it was built at. &#39;TotalDistributions&#39; is the cumulative distributions from the fund, gross of carry and tax withheld and excluding returns of excess; &#39;CallsOutsideCommitment&#39; is the cumulative capital paid outside the commitment. &#39;ExcessCapitalReturned&#39; is the cumulative excess capital the fund has handed back, kept separately because a return of excess lowers PaidInCapital and restores UncalledCommitment at the same time. &#39;UnfundedCapital&#39; is a deprecated alias of &#39;UncalledCommitment&#39;; &#39;FundedCapital&#39; is served as PaidInCapital less ReturnedCapital and new configuration should target those two instead. Available values: CommittedCapital, FundedCapital, UnfundedCapital, RecallableCapital, NonRecallableCapital, PaidInCapital, ReturnedCapital, UncalledCommitment, ExcessCapitalReturned, RecalledCapital, PaidInCapitalPortfolioCcy, ReturnedCapitalPortfolioCcy, ExcessCapitalReturnedPortfolioCcy, TotalDistributions, CallsOutsideCommitment, TotalDistributionsPortfolioCcy, CallsOutsideCommitmentPortfolioCcy, CashOnAccount.
    source: "...",  // required — The movement value that sources the adjustment. Allowed values: &#39;Amount&#39; (the movement&#39;s signed amount in transaction currency), &#39;Units&#39; (the movement&#39;s signed units), &#39;PortfolioAmount&#39; (the movement&#39;s signed amount converted to portfolio currency), &#39;ProportionOfBalance&#39; (the movement&#39;s amount is read as a proportion between 0 and 1 of the balance already held under the key, and the adjustment is that proportion of the balance rounded to the holding currency&#39;s minor unit) and &#39;PortfolioAmountAtAverageRate&#39; (the movement&#39;s signed amount converted to portfolio currency at the average rate the balance was built at, that is the balance over its holding-currency twin before the movement, or at the movement&#39;s own rate when the twin holds nothing; used to unwind a portfolio-currency balance at the rates it was built at). &#39;PortfolioAmount&#39; and &#39;PortfolioAmountAtAverageRate&#39; are accepted only on the &#39;...PortfolioCcy&#39; keys, which are kept in the portfolio&#39;s base currency; &#39;Units&#39; is not accepted on any key. Available values: Amount, Units, PortfolioAmount, ProportionOfBalance, PortfolioAmountAtAverageRate.
    direction: "..."  // required — Whether the sourced value increases or decreases the balance. Allowed values: &#39;Increase&#39; and &#39;Decrease&#39;. Available values: Increase, Decrease.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<HoldingPropertyDelta>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

