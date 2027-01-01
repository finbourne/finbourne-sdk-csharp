# Finbourne.Sdk.Lusid.Model.CreateDerivedTransactionPortfolioRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **DisplayName** | **string** | Required | The name of the derived transaction portfolio. |
| **Description** | **string** | Optional | A description for the derived transaction portfolio. |
| **Code** | **string** | Required | The code of the derived transaction portfolio. Together with the scope this uniquely identifies the derived transaction portfolio. |
| **ParentPortfolioId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **Created** | **DateTimeOffset?** | Optional | This will be auto-populated to be the parent portfolio creation date. |
| **EnablementDate** | **DateTimeOffset?** | Optional | The effective datetime from which instrument events and corporate actions are generated and applied to the derived transaction portfolio. Transactions contribute to holdings, valuations and other computed results from the portfolio&#39;s creation date whatever the enablement date. Defaults to the portfolio&#39;s creation date if not specified. |
| **CorporateActionSourceId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **AccountingMethod** | **string** | Optional | Determines the accounting treatment given to the transaction portfolio&#39;s tax lots. Default value: AverageCost. Available values: Default, AverageCost, FirstInFirstOut, LastInFirstOut, HighestCostFirst, LowestCostFirst, ProRateByUnits, ProRateByCost, ProRateByCostPortfolioCurrency, IntraDayThenFirstInFirstOut, LongTermHighestCostFirst, LongTermHighestCostFirstPortfolioCurrency, HighestCostFirstPortfolioCurrency, LowestCostFirstPortfolioCurrency, MaximumLossMinimumGain, MaximumLossMinimumGainPortfolioCurrency. |
| **SubHoldingKeys** | **List&lt;string&gt;** | Optional | A set of unique transaction properties to group the derived transaction portfolio&#39;s holdings by, perhaps for strategy tagging. Each property must be from the &#39;Transaction&#39; domain and identified by a key in the format {domain}/{scope}/{code}, for example &#39;Transaction/strategies/quantsignal&#39;. See https://support.lusid.com/docs/how-do-i-register-sub-holding-keys-shks-with-a-portfolio for more information. |
| **InstrumentScopes** | **List&lt;string&gt;** | Optional | The resolution strategy used to resolve instruments of transactions/holdings upserted to this derived portfolio. |
| **AmortisationMethod** | **string** | Optional | The amortisation method used by the portfolio for the calculation. Available values: NoAmortisation, StraightLine, EffectiveYield, StraightLineSettlementDate, EffectiveYieldSettlementDate. |
| **TransactionTypeScope** | **string** | Optional | The scope of the transaction types. |
| **CashGainLossCalculationDate** | **string** | Optional | The option when the Cash Gain Loss to be calulated. Default value: SettlementDate. Available values: Default, SettlementDate, TransactionDate. |
| **AmortisationRuleSetId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **InstrumentEventConfiguration** | [InstrumentEventConfiguration](InstrumentEventConfiguration.md) | Optional | *No description available.* |
| **SettlementConfiguration** | [PortfolioSettlementConfiguration](PortfolioSettlementConfiguration.md) | Optional | *No description available.* |
| **TransactionExclusionFilter** | **string** | Optional | A filter expression that identifies transactions to exclude when building the transaction portfolio&#39;s transactions and holdings. Transactions matching this filter are flagged as excluded. |
| **TaxLotSelectionCostBasis** | **string** | Optional | The cost figure that cost-referencing accounting methods evaluate when selecting tax lots for a disposal. This can be: Cost or AmortisedCost. Defaults to Cost if not specified. Supply Default to explicitly reset it; a reset or never-configured basis reads back as absent. Available values: Default, Cost, AmortisedCost. |
| **FractionalUnitsTrueUpConfiguration** | [FractionalUnitsTrueUpConfiguration](FractionalUnitsTrueUpConfiguration.md) | Optional | *No description available.* |
| **HoldingsFungibility** | **string** | Optional | Whether the portfolio&#39;s holdings are fungible across the currencies of a currency group. This can be: Default or Enabled. Defaults to Default if not specified, which currently means holdings fungibility is not applied. Supply Default to explicitly reset it; a reset or never-configured flag reads back as absent. Available values: Default, Enabled. |
| **ChargeableGainsRegime** | **string** | Optional | The chargeable gains regime the portfolio is elected into. This can be: Default or UkChargeableGains. Defaults to Default if not specified, which means no chargeable gains pooling is applied. Under UkChargeableGains, in-scope holdings (equities, preferred shares, fund share classes and simple instruments) are depleted under the UK chargeable gains rules regardless of the accounting method on the portfolio, transaction or custodian account; other holdings use the portfolio&#39;s accounting method. Supply Default to explicitly reset it; a reset or never-configured regime reads back as absent. Available values: Default, UkChargeableGains. |
| **LossDeferralRegime** | **string** | Optional | The loss deferral regime the portfolio is elected into. This can be: Default or UsWashSales. Defaults to Default if not specified, which means no loss deferral rule is applied. UsWashSales elects the portfolio into the US wash sale rule, which applies on top of the portfolio&#39;s accounting method. It requires a USD base currency and an accounting method other than AverageCost, cannot be combined with the UkChargeableGains chargeable gains regime, and is only available to domains that have been enabled for it. Supply Default to explicitly reset it; a reset or never-configured regime reads back as absent. Available values: Default, UsWashSales. |
| **AmortisationHorizon** | [AmortisationHorizon](AmortisationHorizon.md) | Optional | *No description available.* |
| **AmortisationRecognitionSchedule** | [AmortisationRecognitionSchedule](AmortisationRecognitionSchedule.md) | Optional | *No description available.* |
| **TimeZoneConventions** | [PortfolioTimeZoneConventions](PortfolioTimeZoneConventions.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new CreateDerivedTransactionPortfolioRequest(
    displayName: "...",  // required — The name of the derived transaction portfolio.
    description: "...",  // optional — A description for the derived transaction portfolio.
    code: "...",  // required — The code of the derived transaction portfolio. Together with the scope this uniquely identifies the derived transaction portfolio.
    parentPortfolioId: new ResourceId(...),  // required
    created: DateTimeOffset.Now,  // optional — This will be auto-populated to be the parent portfolio creation date.
    enablementDate: DateTimeOffset.Now,  // optional — The effective datetime from which instrument events and corporate actions are generated and applied to the derived transaction portfolio. Transactions contribute to holdings, valuations and other computed results from the portfolio&#39;s creation date whatever the enablement date. Defaults to the portfolio&#39;s creation date if not specified.
    corporateActionSourceId: new ResourceId(...),  // optional
    accountingMethod: "...",  // optional — Determines the accounting treatment given to the transaction portfolio&#39;s tax lots. Default value: AverageCost. Available values: Default, AverageCost, FirstInFirstOut, LastInFirstOut, HighestCostFirst, LowestCostFirst, ProRateByUnits, ProRateByCost, ProRateByCostPortfolioCurrency, IntraDayThenFirstInFirstOut, LongTermHighestCostFirst, LongTermHighestCostFirstPortfolioCurrency, HighestCostFirstPortfolioCurrency, LowestCostFirstPortfolioCurrency, MaximumLossMinimumGain, MaximumLossMinimumGainPortfolioCurrency.
    subHoldingKeys: ,  // optional — A set of unique transaction properties to group the derived transaction portfolio&#39;s holdings by, perhaps for strategy tagging. Each property must be from the &#39;Transaction&#39; domain and identified by a key in the format {domain}/{scope}/{code}, for example &#39;Transaction/strategies/quantsignal&#39;. See https://support.lusid.com/docs/how-do-i-register-sub-holding-keys-shks-with-a-portfolio for more information.
    instrumentScopes: ,  // optional — The resolution strategy used to resolve instruments of transactions/holdings upserted to this derived portfolio.
    amortisationMethod: "...",  // optional — The amortisation method used by the portfolio for the calculation. Available values: NoAmortisation, StraightLine, EffectiveYield, StraightLineSettlementDate, EffectiveYieldSettlementDate.
    transactionTypeScope: "...",  // optional — The scope of the transaction types.
    cashGainLossCalculationDate: "...",  // optional — The option when the Cash Gain Loss to be calulated. Default value: SettlementDate. Available values: Default, SettlementDate, TransactionDate.
    amortisationRuleSetId: new ResourceId(...),  // optional
    instrumentEventConfiguration: new InstrumentEventConfiguration(...),  // optional
    settlementConfiguration: new PortfolioSettlementConfiguration(...),  // optional
    transactionExclusionFilter: "...",  // optional — A filter expression that identifies transactions to exclude when building the transaction portfolio&#39;s transactions and holdings. Transactions matching this filter are flagged as excluded.
    taxLotSelectionCostBasis: "...",  // optional — The cost figure that cost-referencing accounting methods evaluate when selecting tax lots for a disposal. This can be: Cost or AmortisedCost. Defaults to Cost if not specified. Supply Default to explicitly reset it; a reset or never-configured basis reads back as absent. Available values: Default, Cost, AmortisedCost.
    fractionalUnitsTrueUpConfiguration: new FractionalUnitsTrueUpConfiguration(...),  // optional
    holdingsFungibility: "...",  // optional — Whether the portfolio&#39;s holdings are fungible across the currencies of a currency group. This can be: Default or Enabled. Defaults to Default if not specified, which currently means holdings fungibility is not applied. Supply Default to explicitly reset it; a reset or never-configured flag reads back as absent. Available values: Default, Enabled.
    chargeableGainsRegime: "...",  // optional — The chargeable gains regime the portfolio is elected into. This can be: Default or UkChargeableGains. Defaults to Default if not specified, which means no chargeable gains pooling is applied. Under UkChargeableGains, in-scope holdings (equities, preferred shares, fund share classes and simple instruments) are depleted under the UK chargeable gains rules regardless of the accounting method on the portfolio, transaction or custodian account; other holdings use the portfolio&#39;s accounting method. Supply Default to explicitly reset it; a reset or never-configured regime reads back as absent. Available values: Default, UkChargeableGains.
    lossDeferralRegime: "...",  // optional — The loss deferral regime the portfolio is elected into. This can be: Default or UsWashSales. Defaults to Default if not specified, which means no loss deferral rule is applied. UsWashSales elects the portfolio into the US wash sale rule, which applies on top of the portfolio&#39;s accounting method. It requires a USD base currency and an accounting method other than AverageCost, cannot be combined with the UkChargeableGains chargeable gains regime, and is only available to domains that have been enabled for it. Supply Default to explicitly reset it; a reset or never-configured regime reads back as absent. Available values: Default, UsWashSales.
    amortisationHorizon: new AmortisationHorizon(...),  // optional
    amortisationRecognitionSchedule: new AmortisationRecognitionSchedule(...),  // optional
    timeZoneConventions: new PortfolioTimeZoneConventions(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CreateDerivedTransactionPortfolioRequest>(json);
```

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [InstrumentEventConfiguration](InstrumentEventConfiguration.md)
- [PortfolioSettlementConfiguration](PortfolioSettlementConfiguration.md)
- [FractionalUnitsTrueUpConfiguration](FractionalUnitsTrueUpConfiguration.md)
- [AmortisationHorizon](AmortisationHorizon.md)
- [AmortisationRecognitionSchedule](AmortisationRecognitionSchedule.md)
- [PortfolioTimeZoneConventions](PortfolioTimeZoneConventions.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

