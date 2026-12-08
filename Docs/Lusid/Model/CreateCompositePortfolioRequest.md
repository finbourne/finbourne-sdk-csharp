# Finbourne.Sdk.Lusid.Model.CreateCompositePortfolioRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **DisplayName** | **string** | Required | The name of the composite portfolio. |
| **Description** | **string** | Optional | A description for the composite portfolio. |
| **Code** | **string** | Required | The code of the composite portfolio. Together with the scope this uniquely identifies the composite portfolio. |
| **Constituents** | [List&lt;CompositePortfolioConstituentRequest&gt;](CompositePortfolioConstituentRequest.md) | Required | The portfolios that the composite portfolio composes. At least one is required. Each constituent contributes its whole history. |
| **Created** | **DateTimeOffset?** | Optional | The original creation date. Defaults to the earliest creation date of the constituents if not specified, because the composite portfolio cannot exist before the first of the portfolios it composes. A constituent created later contributes from its own creation date. |
| **EnablementDate** | **DateTimeOffset?** | Optional | The effective datetime from which instrument events and corporate actions are generated and applied to the composite portfolio. Transactions contribute to holdings, valuations and other computed results from the portfolio&#39;s creation date whatever the enablement date. Defaults to the portfolio&#39;s creation date if not specified. |
| **BaseCurrency** | **string** | Required | The base currency of the composite portfolio. Every constituent must have the same base currency. |
| **AccountingMethod** | **string** | Optional | Determines the accounting treatment given to the composite portfolio&#39;s tax lots. Default value: AverageCost. Available values: Default, AverageCost, FirstInFirstOut, LastInFirstOut, HighestCostFirst, LowestCostFirst, ProRateByUnits, ProRateByCost, ProRateByCostPortfolioCurrency, IntraDayThenFirstInFirstOut, LongTermHighestCostFirst, LongTermHighestCostFirstPortfolioCurrency, HighestCostFirstPortfolioCurrency, LowestCostFirstPortfolioCurrency, MaximumLossMinimumGain, MaximumLossMinimumGainPortfolioCurrency. |
| **SubHoldingKeys** | **List&lt;string&gt;** | Optional | A set of unique transaction properties to group the composite portfolio&#39;s holdings by, perhaps for strategy tagging. Each property must be from the &#39;Transaction&#39; domain and identified by a key in the format {domain}/{scope}/{code}, for example &#39;Transaction/strategies/quantsignal&#39;. See https://support.lusid.com/docs/how-do-i-register-sub-holding-keys-shks-with-a-portfolio for more information. |
| **Properties** | [Dictionary&lt;string, Property&gt;](Property.md) | Optional | Properties to add to the composite portfolio. Each property must be from the &#39;Portfolio&#39; domain. |
| **AmortisationMethod** | **string** | Optional | The amortisation method used by the portfolio for the calculation. Available values: NoAmortisation, StraightLine, EffectiveYield, StraightLineSettlementDate, EffectiveYieldSettlementDate. |
| **CashGainLossCalculationDate** | **string** | Optional | The option when the Cash Gain Loss to be calulated. Default value: SettlementDate. Available values: Default, SettlementDate, TransactionDate. |
| **AmortisationRuleSetId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **InstrumentEventConfiguration** | [InstrumentEventConfiguration](InstrumentEventConfiguration.md) | Optional | *No description available.* |
| **TransactionExclusionFilter** | **string** | Optional | A filter expression that identifies transactions to exclude when building the transaction portfolio&#39;s transactions and holdings. Transactions matching this filter are flagged as excluded. |
| **TaxLotSelectionCostBasis** | **string** | Optional | The cost figure that cost-referencing accounting methods evaluate when selecting tax lots for a disposal. This can be: Cost or AmortisedCost. Defaults to Cost if not specified. Supply Default to explicitly reset it; a reset or never-configured basis reads back as absent. Available values: Default, Cost, AmortisedCost. |
| **FractionalUnitsTrueUpConfiguration** | [FractionalUnitsTrueUpConfiguration](FractionalUnitsTrueUpConfiguration.md) | Optional | *No description available.* |
| **HoldingsFungibility** | **string** | Optional | Whether the portfolio&#39;s holdings are fungible across the currencies of a currency group. This can be: Default or Enabled. Defaults to Default if not specified, which currently means holdings fungibility is not applied. Supply Default to explicitly reset it; a reset or never-configured flag reads back as absent. Available values: Default, Enabled. |
| **TimeZoneConventions** | [PortfolioTimeZoneConventions](PortfolioTimeZoneConventions.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new CreateCompositePortfolioRequest(
    displayName: "...",  // required — The name of the composite portfolio.
    description: "...",  // optional — A description for the composite portfolio.
    code: "...",  // required — The code of the composite portfolio. Together with the scope this uniquely identifies the composite portfolio.
    constituents: new List<CompositePortfolioConstituentRequest>(),  // required — The portfolios that the composite portfolio composes. At least one is required. Each constituent contributes its whole history.
    created: DateTimeOffset.Now,  // optional — The original creation date. Defaults to the earliest creation date of the constituents if not specified, because the composite portfolio cannot exist before the first of the portfolios it composes. A constituent created later contributes from its own creation date.
    enablementDate: DateTimeOffset.Now,  // optional — The effective datetime from which instrument events and corporate actions are generated and applied to the composite portfolio. Transactions contribute to holdings, valuations and other computed results from the portfolio&#39;s creation date whatever the enablement date. Defaults to the portfolio&#39;s creation date if not specified.
    baseCurrency: "...",  // required — The base currency of the composite portfolio. Every constituent must have the same base currency.
    accountingMethod: "...",  // optional — Determines the accounting treatment given to the composite portfolio&#39;s tax lots. Default value: AverageCost. Available values: Default, AverageCost, FirstInFirstOut, LastInFirstOut, HighestCostFirst, LowestCostFirst, ProRateByUnits, ProRateByCost, ProRateByCostPortfolioCurrency, IntraDayThenFirstInFirstOut, LongTermHighestCostFirst, LongTermHighestCostFirstPortfolioCurrency, HighestCostFirstPortfolioCurrency, LowestCostFirstPortfolioCurrency, MaximumLossMinimumGain, MaximumLossMinimumGainPortfolioCurrency.
    subHoldingKeys: ,  // optional — A set of unique transaction properties to group the composite portfolio&#39;s holdings by, perhaps for strategy tagging. Each property must be from the &#39;Transaction&#39; domain and identified by a key in the format {domain}/{scope}/{code}, for example &#39;Transaction/strategies/quantsignal&#39;. See https://support.lusid.com/docs/how-do-i-register-sub-holding-keys-shks-with-a-portfolio for more information.
    properties: new Property(...),  // optional — Properties to add to the composite portfolio. Each property must be from the &#39;Portfolio&#39; domain.
    amortisationMethod: "...",  // optional — The amortisation method used by the portfolio for the calculation. Available values: NoAmortisation, StraightLine, EffectiveYield, StraightLineSettlementDate, EffectiveYieldSettlementDate.
    cashGainLossCalculationDate: "...",  // optional — The option when the Cash Gain Loss to be calulated. Default value: SettlementDate. Available values: Default, SettlementDate, TransactionDate.
    amortisationRuleSetId: new ResourceId(...),  // optional
    instrumentEventConfiguration: new InstrumentEventConfiguration(...),  // optional
    transactionExclusionFilter: "...",  // optional — A filter expression that identifies transactions to exclude when building the transaction portfolio&#39;s transactions and holdings. Transactions matching this filter are flagged as excluded.
    taxLotSelectionCostBasis: "...",  // optional — The cost figure that cost-referencing accounting methods evaluate when selecting tax lots for a disposal. This can be: Cost or AmortisedCost. Defaults to Cost if not specified. Supply Default to explicitly reset it; a reset or never-configured basis reads back as absent. Available values: Default, Cost, AmortisedCost.
    fractionalUnitsTrueUpConfiguration: new FractionalUnitsTrueUpConfiguration(...),  // optional
    holdingsFungibility: "...",  // optional — Whether the portfolio&#39;s holdings are fungible across the currencies of a currency group. This can be: Default or Enabled. Defaults to Default if not specified, which currently means holdings fungibility is not applied. Supply Default to explicitly reset it; a reset or never-configured flag reads back as absent. Available values: Default, Enabled.
    timeZoneConventions: new PortfolioTimeZoneConventions(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CreateCompositePortfolioRequest>(json);
```

- [CompositePortfolioConstituentRequest](CompositePortfolioConstituentRequest.md) — used in `Constituents`
- [Property](Property.md) — used in `Properties`
- [ResourceId](ResourceId.md)
- [InstrumentEventConfiguration](InstrumentEventConfiguration.md)
- [FractionalUnitsTrueUpConfiguration](FractionalUnitsTrueUpConfiguration.md)
- [PortfolioTimeZoneConventions](PortfolioTimeZoneConventions.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

