# Finbourne.Sdk.Lusid.Model.NavTypeDefinition

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Code** | **string** | Optional | The Code for the Nav Type. Must be unique within the Fund. |
| **DisplayName** | **string** | Optional | The Display Name for the Nav Type. Must be unique within the Fund. |
| **Description** | **string** | Optional | The Description for the Nav Type. |
| **ChartOfAccountsId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **PostingModuleCodes** | **List&lt;string&gt;** | Optional | The Posting Module Codes from which the rules to be applied are retrieved. |
| **CleardownModuleCodes** | **List&lt;string&gt;** | Optional | The Cleardown Module Codes from which the rules to be applied are retrieved. |
| **SettlementConfiguration** | [NavSettlementConfiguration](NavSettlementConfiguration.md) | Required | *No description available.* |
| **ValuationRecipeId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **HoldingRecipeId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **AccountingMethod** | **string** | Required | Determines the accounting treatment given to the simple position portfolio&#39;s tax lots. A non-default value is required. Once the Nav Type has a finalised valuation point it is changed only from an effective date, by patching the Nav Type with an effectiveAt: disposals before that date keep the lots they relieved. A finalised valuation point on or after that date keeps its figures, and the difference is trued up in the next open valuation point. A change to or from AverageCost cannot be made from an effective date. Available values: AverageCost, FirstInFirstOut, LastInFirstOut, HighestCostFirst, LowestCostFirst, ProRateByUnits, ProRateByCost, ProRateByCostPortfolioCurrency, IntraDayThenFirstInFirstOut, LongTermHighestCostFirst, LongTermHighestCostFirstPortfolioCurrency, HighestCostFirstPortfolioCurrency, LowestCostFirstPortfolioCurrency, MaximumLossMinimumGain, MaximumLossMinimumGainPortfolioCurrency. |
| **SubHoldingKeys** | **List&lt;string&gt;** | Optional | A set of unique transaction properties to group the derived transaction portfolio&#39;s holdings by, perhaps for strategy tagging. Each property must be from the &#39;Transaction&#39; domain and identified by a key in the format {domain}/{scope}/{code}, for example &#39;Transaction/strategies/quantsignal&#39;. See https://support.lusid.com/docs/how-do-i-register-sub-holding-keys-shks-with-a-portfolio for more information. |
| **AmortisationMethod** | **string** | Required | The amortisation method used by the portfolio for the calculation. Once the Nav Type has a finalised valuation point it is changed only from an effective date, by patching the Nav Type with an effectiveAt: amortisation booked to that date is kept and the new method applies from it. A finalised valuation point on or after that date keeps its figures, and the difference is trued up in the next open valuation point. Available values: NoAmortisation, StraightLine, EffectiveYield, StraightLineSettlementDate, EffectiveYieldSettlementDate. |
| **AmortisationHorizon** | [AmortisationHorizon](AmortisationHorizon.md) | Optional | *No description available.* |
| **TransactionTypeScope** | **string** | Required | The scope of the transaction types. |
| **CashGainLossCalculationDate** | **string** | Required | The option when the Cash Gain Loss to be calulated, TransactionDate/SettlementDate. A non-default value is required. Available values: SettlementDate, TransactionDate. |
| **AmortisationRuleSetId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **LeaderNavTypeCode** | **string** | Optional | The code of the Nav Type that this Nav Type will follow when set. |
| **TransactionTemplateScope** | **string** | Required | The Transaction Template Scope used by the NavType. |
| **TransactionExclusionFilter** | **string** | Optional | Optional filter expression to exclude specific transactions from this NavType&#39;s derived portfolios. The filter can reference Transaction, Portfolio, or Instrument fields and properties. The filter can be changed by patching the NavType, which propagates it to the NavType&#39;s derived portfolios. A NavType never inherits the filter of the Fund&#39;s portfolios: omitting the filter, or setting it to an empty string, means no filter. A transaction amended across a Final valuation point so that it newly matches the filter is reversed in the next valuation point, and one amended so that it stops matching is posted in the next valuation point as a true-up. |
| **PricingBasis** | **string** | Optional | The side of the quote this Nav Type values the fund on: Mid, Bid or Ask. Overrides the pricing basis of the valuation recipe&#39;s market options for this Nav Type only, so a bid NAV and an ask NAV can share one recipe. Omit it to value on the recipe&#39;s own pricing basis. Available values: Mid, Bid, Ask. |
| **SwingPricing** | [SwingPricingRule](SwingPricingRule.md) | Optional | *No description available.* |
| **NotionalDealingCostTableId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **ValuationTemplateId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **ChargeableGainsRegime** | **string** | Optional | The chargeable gains regime the Nav Type&#39;s derived portfolio is elected into. This can be: Default or UkChargeableGains. Omit it, or supply Default, to leave the derived portfolio inheriting its parent portfolio&#39;s regime. Under UkChargeableGains, in-scope holdings in the derived portfolio are depleted under the UK chargeable gains rules regardless of the Nav Type&#39;s accounting method; it requires the Fund&#39;s base currency to be GBP. Available values: Default, UkChargeableGains. |
| **LossDeferralRegime** | **string** | Optional | The loss deferral regime the Nav Type&#39;s derived portfolio is elected into. This can be: Default or UsWashSales. Omit it, or supply Default, to leave the derived portfolio inheriting its parent portfolio&#39;s regime. UsWashSales elects the derived portfolio into the US wash sale rule, on top of the Nav Type&#39;s accounting method; it requires the Fund&#39;s base currency to be USD and an accounting method other than AverageCost, cannot be combined with the UkChargeableGains chargeable gains regime on the same Nav Type, and is only available to domains that have been enabled for it. Available values: Default, UsWashSales. |
| **CashCostReliefMethod** | **string** | Optional | How this Nav Type relieves base cost when a cash position&#39;s local balance reduces towards zero. This can be: AverageCost or SettlementAmount. Omit it, or supply AverageCost, and a cash disposal releases the position&#39;s average base cost and posts the difference to the contra leg as realised FX on the settlement date. Under SettlementAmount, a cash disposal releases the base amount at which the contra leg of the same transaction is posted, so the settlement nets to nil in base currency and no realised FX is posted on the cash leg; the cash position then carries the unrecognised FX in its base cost until the deemed exposure event recognises it. It cannot be combined with calculateTradeDateToSettlementFxPnL, whether set on the Nav Type&#39;s settlement configuration or inherited from a portfolio&#39;s; a valuation point on the Nav Type fails while a transaction type in its scope turns calculateTradeDateToSettlementFxPnL on for a movement; and it can be changed on an existing Nav Type only while the Nav Type has no positions. Available values: AverageCost, SettlementAmount. |
| **ShareClassClosureResidualAccount** | **string** | Optional | The code of the account in this Nav Type&#39;s chart of accounts that a share class&#39;s residual NAV is written off into when the class is redeemed to zero units in issue with a residual within the Fund&#39;s share class closure tolerance: a fund-level P&amp;L account, so the residual is apportioned to the remaining classes like any other fund P&amp;L. System journal entry lines book the residual on it twice, under the class&#39;s key and at fund level, so the class gives it up and the fund takes it with dealing untouched; they appear in the journal entry lines and trial balance from the valuation point that wrote it off onwards. Omit it to leave such a class keeping its residual, which the valuation point reports. |
| **TaxLotSelectionCostBasis** | **string** | Optional | The cost a cost-ranking accounting method (such as HighestCostFirst) ranks tax lots on in the Nav Type&#39;s derived portfolios. This can be: Cost or AmortisedCost. Omit it, or supply Default, and the Nav Type follows the tax lot selection cost basis of its portfolio. Until the Nav Type has a finalised valuation point a change applies to its whole history. After that it is changed only from an effective date, by patching the Nav Type with an effectiveAt: disposals before that date keep the lots they relieved, and only disposals on or after it use the new basis. A finalised valuation point on or after the effective date keeps its figures, and the difference is trued up in the next open valuation point. Replacing a whole Nav Type in a Fund patch without this field, or with Default, leaves its basis as it is: to have the Nav Type follow its portfolio again, patch this field of the Nav Type. A Nav Type created before this field existed shows the basis its portfolio had when the Nav Type was created. Available values: Default, Cost, AmortisedCost. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new NavTypeDefinition(
    code: "...",  // optional — The Code for the Nav Type. Must be unique within the Fund.
    displayName: "...",  // optional — The Display Name for the Nav Type. Must be unique within the Fund.
    description: "...",  // optional — The Description for the Nav Type.
    chartOfAccountsId: new ResourceId(...),  // required
    postingModuleCodes: ,  // optional — The Posting Module Codes from which the rules to be applied are retrieved.
    cleardownModuleCodes: ,  // optional — The Cleardown Module Codes from which the rules to be applied are retrieved.
    settlementConfiguration: new NavSettlementConfiguration(...),  // required
    valuationRecipeId: new ResourceId(...),  // required
    holdingRecipeId: new ResourceId(...),  // required
    accountingMethod: "...",  // required — Determines the accounting treatment given to the simple position portfolio&#39;s tax lots. A non-default value is required. Once the Nav Type has a finalised valuation point it is changed only from an effective date, by patching the Nav Type with an effectiveAt: disposals before that date keep the lots they relieved. A finalised valuation point on or after that date keeps its figures, and the difference is trued up in the next open valuation point. A change to or from AverageCost cannot be made from an effective date. Available values: AverageCost, FirstInFirstOut, LastInFirstOut, HighestCostFirst, LowestCostFirst, ProRateByUnits, ProRateByCost, ProRateByCostPortfolioCurrency, IntraDayThenFirstInFirstOut, LongTermHighestCostFirst, LongTermHighestCostFirstPortfolioCurrency, HighestCostFirstPortfolioCurrency, LowestCostFirstPortfolioCurrency, MaximumLossMinimumGain, MaximumLossMinimumGainPortfolioCurrency.
    subHoldingKeys: ,  // optional — A set of unique transaction properties to group the derived transaction portfolio&#39;s holdings by, perhaps for strategy tagging. Each property must be from the &#39;Transaction&#39; domain and identified by a key in the format {domain}/{scope}/{code}, for example &#39;Transaction/strategies/quantsignal&#39;. See https://support.lusid.com/docs/how-do-i-register-sub-holding-keys-shks-with-a-portfolio for more information.
    amortisationMethod: "...",  // required — The amortisation method used by the portfolio for the calculation. Once the Nav Type has a finalised valuation point it is changed only from an effective date, by patching the Nav Type with an effectiveAt: amortisation booked to that date is kept and the new method applies from it. A finalised valuation point on or after that date keeps its figures, and the difference is trued up in the next open valuation point. Available values: NoAmortisation, StraightLine, EffectiveYield, StraightLineSettlementDate, EffectiveYieldSettlementDate.
    amortisationHorizon: new AmortisationHorizon(...),  // optional
    transactionTypeScope: "...",  // required — The scope of the transaction types.
    cashGainLossCalculationDate: "...",  // required — The option when the Cash Gain Loss to be calulated, TransactionDate/SettlementDate. A non-default value is required. Available values: SettlementDate, TransactionDate.
    amortisationRuleSetId: new ResourceId(...),  // optional
    leaderNavTypeCode: "...",  // optional — The code of the Nav Type that this Nav Type will follow when set.
    transactionTemplateScope: "...",  // required — The Transaction Template Scope used by the NavType.
    transactionExclusionFilter: "...",  // optional — Optional filter expression to exclude specific transactions from this NavType&#39;s derived portfolios. The filter can reference Transaction, Portfolio, or Instrument fields and properties. The filter can be changed by patching the NavType, which propagates it to the NavType&#39;s derived portfolios. A NavType never inherits the filter of the Fund&#39;s portfolios: omitting the filter, or setting it to an empty string, means no filter. A transaction amended across a Final valuation point so that it newly matches the filter is reversed in the next valuation point, and one amended so that it stops matching is posted in the next valuation point as a true-up.
    pricingBasis: "...",  // optional — The side of the quote this Nav Type values the fund on: Mid, Bid or Ask. Overrides the pricing basis of the valuation recipe&#39;s market options for this Nav Type only, so a bid NAV and an ask NAV can share one recipe. Omit it to value on the recipe&#39;s own pricing basis. Available values: Mid, Bid, Ask.
    swingPricing: new SwingPricingRule(...),  // optional
    notionalDealingCostTableId: new ResourceId(...),  // optional
    valuationTemplateId: new ResourceId(...),  // optional
    chargeableGainsRegime: "...",  // optional — The chargeable gains regime the Nav Type&#39;s derived portfolio is elected into. This can be: Default or UkChargeableGains. Omit it, or supply Default, to leave the derived portfolio inheriting its parent portfolio&#39;s regime. Under UkChargeableGains, in-scope holdings in the derived portfolio are depleted under the UK chargeable gains rules regardless of the Nav Type&#39;s accounting method; it requires the Fund&#39;s base currency to be GBP. Available values: Default, UkChargeableGains.
    lossDeferralRegime: "...",  // optional — The loss deferral regime the Nav Type&#39;s derived portfolio is elected into. This can be: Default or UsWashSales. Omit it, or supply Default, to leave the derived portfolio inheriting its parent portfolio&#39;s regime. UsWashSales elects the derived portfolio into the US wash sale rule, on top of the Nav Type&#39;s accounting method; it requires the Fund&#39;s base currency to be USD and an accounting method other than AverageCost, cannot be combined with the UkChargeableGains chargeable gains regime on the same Nav Type, and is only available to domains that have been enabled for it. Available values: Default, UsWashSales.
    cashCostReliefMethod: "...",  // optional — How this Nav Type relieves base cost when a cash position&#39;s local balance reduces towards zero. This can be: AverageCost or SettlementAmount. Omit it, or supply AverageCost, and a cash disposal releases the position&#39;s average base cost and posts the difference to the contra leg as realised FX on the settlement date. Under SettlementAmount, a cash disposal releases the base amount at which the contra leg of the same transaction is posted, so the settlement nets to nil in base currency and no realised FX is posted on the cash leg; the cash position then carries the unrecognised FX in its base cost until the deemed exposure event recognises it. It cannot be combined with calculateTradeDateToSettlementFxPnL, whether set on the Nav Type&#39;s settlement configuration or inherited from a portfolio&#39;s; a valuation point on the Nav Type fails while a transaction type in its scope turns calculateTradeDateToSettlementFxPnL on for a movement; and it can be changed on an existing Nav Type only while the Nav Type has no positions. Available values: AverageCost, SettlementAmount.
    shareClassClosureResidualAccount: "...",  // optional — The code of the account in this Nav Type&#39;s chart of accounts that a share class&#39;s residual NAV is written off into when the class is redeemed to zero units in issue with a residual within the Fund&#39;s share class closure tolerance: a fund-level P&amp;L account, so the residual is apportioned to the remaining classes like any other fund P&amp;L. System journal entry lines book the residual on it twice, under the class&#39;s key and at fund level, so the class gives it up and the fund takes it with dealing untouched; they appear in the journal entry lines and trial balance from the valuation point that wrote it off onwards. Omit it to leave such a class keeping its residual, which the valuation point reports.
    taxLotSelectionCostBasis: "..."  // optional — The cost a cost-ranking accounting method (such as HighestCostFirst) ranks tax lots on in the Nav Type&#39;s derived portfolios. This can be: Cost or AmortisedCost. Omit it, or supply Default, and the Nav Type follows the tax lot selection cost basis of its portfolio. Until the Nav Type has a finalised valuation point a change applies to its whole history. After that it is changed only from an effective date, by patching the Nav Type with an effectiveAt: disposals before that date keep the lots they relieved, and only disposals on or after it use the new basis. A finalised valuation point on or after the effective date keeps its figures, and the difference is trued up in the next open valuation point. Replacing a whole Nav Type in a Fund patch without this field, or with Default, leaves its basis as it is: to have the Nav Type follow its portfolio again, patch this field of the Nav Type. A Nav Type created before this field existed shows the basis its portfolio had when the Nav Type was created. Available values: Default, Cost, AmortisedCost.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<NavTypeDefinition>(json);
```

- [ResourceId](ResourceId.md)
- [NavSettlementConfiguration](NavSettlementConfiguration.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [AmortisationHorizon](AmortisationHorizon.md)
- [ResourceId](ResourceId.md)
- [SwingPricingRule](SwingPricingRule.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

