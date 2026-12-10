# Finbourne.Sdk.Lusid.Model.ValuationRequest

Specification object for the parameters of a valuation
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RecipeId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **AsAt** | **DateTimeOffset?** | Optional | The asAt date to use |
| **Metrics** | [List&lt;AggregateSpec&gt;](AggregateSpec.md) | Required | The set of specifications to calculate or retrieve during the valuation and present in the results. For example:  AggregateSpec(&#39;Valuation/PV&#39;,&#39;Sum&#39;) for returning the PV (present value) of holdings  AggregateSpec(&#39;Holding/default/Units&#39;,&#39;Sum&#39;) for returning the units of holidays  AggregateSpec(&#39;Instrument/default/LusidInstrumentId&#39;,&#39;Value&#39;) for returning the Lusid Instrument identifier |
| **GroupBy** | **List&lt;string&gt;** | Optional | The set of items by which to perform grouping. This primarily matters when one or more of the metric operators is a mapping  that reduces set size, e.g. sum or proportion. The group-by statement determines the set of keys by which to break the results out. |
| **Filters** | [List&lt;PropertyFilter&gt;](PropertyFilter.md) | Optional | A set of filters to use to reduce the data found in a request. Equivalent to the &#39;where ...&#39; part of a Sql select statement.  For example, filter a set of values within a given range or matching a particular value. |
| **Sort** | [List&lt;OrderBySpec&gt;](OrderBySpec.md) | Optional | A (possibly empty/null) set of specifications for how to order the results. |
| **ReportCurrency** | **string** | Optional | Three to five letter currency string indicating what currency to report in for ReportCurrency denominated queries.  If not present, then the currency of the relevant portfolio will be used in its place. |
| **EquipWithSubtotals** | **bool** | Optional | Flag directing the Valuation call to populate the results with subtotals of aggregates. |
| **ReturnResultAsExpandedTypes** | **bool** | Optional | Financially meaningful results can be presented as either simple flat types or more complex expanded types.  For example, the present value (PV) of a holding could be represented either as a simple decimal (with currency implied)  or as a decimal-currency pair. This flag allows either representation to be returned. In the PV example,  the returned value would be the decimal-currency pair if this flag is true, or the decimal only if this flag is false. |
| **IncludeOrderFlow** | [OrderFlowConfiguration](OrderFlowConfiguration.md) | Optional | *No description available.* |
| **PortfolioEntityIds** | [List&lt;PortfolioEntityId&gt;](PortfolioEntityId.md) | Required | The set of portfolio or portfolio group identifier(s) that is to be valued. |
| **ValuationSchedule** | [ValuationSchedule](ValuationSchedule.md) | Required | *No description available.* |
| **MarketDataOverrides** | [MarketDataOverrides](MarketDataOverrides.md) | Optional | *No description available.* |
| **CorporateActionSourceId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **Scenario** | [ScenarioReference](ScenarioReference.md) | Optional | *No description available.* |
| **NotionalDealingCostTableId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **AdditionalRecipes** | [List&lt;AdditionalRecipeReference&gt;](AdditionalRecipeReference.md) | Optional | Further recipes to value the same request under, one after another, each returned as one block of additionalResults as if it were the recipe of a separate request. Early access: off unless enabled for the client.  Each must match the recipe on every setting that changes which rows exist, and groupBy, sort and filters may only use keys whose value is the same under every recipe.                | Shared by every block | Per recipe (taken from the block&#39;s own recipe) |  | - -- | - -- |  | portfolios and groups, effective dates, &#x60;asAt&#x60;, &#x60;reportCurrency&#x60;, metrics list, &#x60;groupBy&#x60;, &#x60;filters&#x60;, &#x60;sort&#x60;, &#x60;marketDataOverrides&#x60;, &#x60;corporateActionSourceId&#x60;, &#x60;includeOrderFlow&#x60;, &#x60;notionalDealingCostTableId&#x60;, entitlements | market data rules and scopes, quote intervals, FX source, model rules, pricing basis and named prices, rounding, partial-success tolerance, accrual definition |                Holding settings must be equal across recipes, and the call is refused when they differ. The request&#39;s &#x60;scenario&#x60; applies to each block relative to that block&#39;s own recipe. Metric aliases resolve once, against the scope of the request&#39;s recipe.                | Recipe-independent (identify a row) | Recipe-dependent |  | - -- | - -- |  | keys of the &#x60;Instrument&#x60;, &#x60;Portfolio&#x60; and &#x60;Transaction&#x60; families; &#x60;Holding/HoldingId&#x60;, &#x60;Holding/TaxLotId&#x60;, &#x60;Holding/Units&#x60;, &#x60;Holding/default/Units&#x60;, &#x60;Holding/default/SubHoldingKey&#x60;, &#x60;Holding/HoldingType&#x60;, &#x60;Holding/default/Type&#x60;, &#x60;Analytic/default/ValuationDate&#x60; | &#x60;Valuation/_*&#x60;, &#x60;Quotes/_*&#x60;, &#x60;Risk/_*&#x60;, &#x60;Aggregation/Errors&#x60;, &#x60;Analytic/_*&#x60; except &#x60;Analytic/default/ValuationDate&#x60;, and every other key (other &#x60;Holding/_*&#x60;, &#x60;Commitment/_*&#x60;, &#x60;LegalEntity/_*&#x60;, &#x60;Counterparty/_*&#x60;, &#x60;Lookthrough/_*&#x60;, &#x60;ProfitAndLoss/_*&#x60;, &#x60;Collateral/_*&#x60;) |                Join each block to the primary result by the groupBy key values, never by row position: blocks are not promised the same number of rows or the same order. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ValuationRequest(
    recipeId: new ResourceId(...),  // required
    asAt: DateTimeOffset.Now,  // optional — The asAt date to use
    metrics: new List<AggregateSpec>(),  // required — The set of specifications to calculate or retrieve during the valuation and present in the results. For example:  AggregateSpec(&#39;Valuation/PV&#39;,&#39;Sum&#39;) for returning the PV (present value) of holdings  AggregateSpec(&#39;Holding/default/Units&#39;,&#39;Sum&#39;) for returning the units of holidays  AggregateSpec(&#39;Instrument/default/LusidInstrumentId&#39;,&#39;Value&#39;) for returning the Lusid Instrument identifier
    groupBy: ,  // optional — The set of items by which to perform grouping. This primarily matters when one or more of the metric operators is a mapping  that reduces set size, e.g. sum or proportion. The group-by statement determines the set of keys by which to break the results out.
    filters: new List<PropertyFilter>(),  // optional — A set of filters to use to reduce the data found in a request. Equivalent to the &#39;where ...&#39; part of a Sql select statement.  For example, filter a set of values within a given range or matching a particular value.
    sort: new List<OrderBySpec>(),  // optional — A (possibly empty/null) set of specifications for how to order the results.
    reportCurrency: "...",  // optional — Three to five letter currency string indicating what currency to report in for ReportCurrency denominated queries.  If not present, then the currency of the relevant portfolio will be used in its place.
    equipWithSubtotals: true,  // optional — Flag directing the Valuation call to populate the results with subtotals of aggregates.
    returnResultAsExpandedTypes: true,  // optional — Financially meaningful results can be presented as either simple flat types or more complex expanded types.  For example, the present value (PV) of a holding could be represented either as a simple decimal (with currency implied)  or as a decimal-currency pair. This flag allows either representation to be returned. In the PV example,  the returned value would be the decimal-currency pair if this flag is true, or the decimal only if this flag is false.
    includeOrderFlow: new OrderFlowConfiguration(...),  // optional
    portfolioEntityIds: new List<PortfolioEntityId>(),  // required — The set of portfolio or portfolio group identifier(s) that is to be valued.
    valuationSchedule: new ValuationSchedule(...),  // required
    marketDataOverrides: new MarketDataOverrides(...),  // optional
    corporateActionSourceId: new ResourceId(...),  // optional
    scenario: new ScenarioReference(...),  // optional
    notionalDealingCostTableId: new ResourceId(...),  // optional
    additionalRecipes: new List<AdditionalRecipeReference>()  // optional — Further recipes to value the same request under, one after another, each returned as one block of additionalResults as if it were the recipe of a separate request. Early access: off unless enabled for the client.  Each must match the recipe on every setting that changes which rows exist, and groupBy, sort and filters may only use keys whose value is the same under every recipe.                | Shared by every block | Per recipe (taken from the block&#39;s own recipe) |  | - -- | - -- |  | portfolios and groups, effective dates, &#x60;asAt&#x60;, &#x60;reportCurrency&#x60;, metrics list, &#x60;groupBy&#x60;, &#x60;filters&#x60;, &#x60;sort&#x60;, &#x60;marketDataOverrides&#x60;, &#x60;corporateActionSourceId&#x60;, &#x60;includeOrderFlow&#x60;, &#x60;notionalDealingCostTableId&#x60;, entitlements | market data rules and scopes, quote intervals, FX source, model rules, pricing basis and named prices, rounding, partial-success tolerance, accrual definition |                Holding settings must be equal across recipes, and the call is refused when they differ. The request&#39;s &#x60;scenario&#x60; applies to each block relative to that block&#39;s own recipe. Metric aliases resolve once, against the scope of the request&#39;s recipe.                | Recipe-independent (identify a row) | Recipe-dependent |  | - -- | - -- |  | keys of the &#x60;Instrument&#x60;, &#x60;Portfolio&#x60; and &#x60;Transaction&#x60; families; &#x60;Holding/HoldingId&#x60;, &#x60;Holding/TaxLotId&#x60;, &#x60;Holding/Units&#x60;, &#x60;Holding/default/Units&#x60;, &#x60;Holding/default/SubHoldingKey&#x60;, &#x60;Holding/HoldingType&#x60;, &#x60;Holding/default/Type&#x60;, &#x60;Analytic/default/ValuationDate&#x60; | &#x60;Valuation/_*&#x60;, &#x60;Quotes/_*&#x60;, &#x60;Risk/_*&#x60;, &#x60;Aggregation/Errors&#x60;, &#x60;Analytic/_*&#x60; except &#x60;Analytic/default/ValuationDate&#x60;, and every other key (other &#x60;Holding/_*&#x60;, &#x60;Commitment/_*&#x60;, &#x60;LegalEntity/_*&#x60;, &#x60;Counterparty/_*&#x60;, &#x60;Lookthrough/_*&#x60;, &#x60;ProfitAndLoss/_*&#x60;, &#x60;Collateral/_*&#x60;) |                Join each block to the primary result by the groupBy key values, never by row position: blocks are not promised the same number of rows or the same order.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ValuationRequest>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [AggregateSpec](AggregateSpec.md) — used in `Metrics`
- [PropertyFilter](PropertyFilter.md) — used in `Filters`
- [OrderBySpec](OrderBySpec.md) — used in `Sort`
- [OrderFlowConfiguration](OrderFlowConfiguration.md)
- [PortfolioEntityId](PortfolioEntityId.md) — used in `PortfolioEntityIds`
- [ValuationSchedule](ValuationSchedule.md)
- [MarketDataOverrides](MarketDataOverrides.md)
- [ResourceId](ResourceId.md)
- [ScenarioReference](ScenarioReference.md)
- [ResourceId](ResourceId.md)
- [AdditionalRecipeReference](AdditionalRecipeReference.md) — used in `AdditionalRecipes`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

