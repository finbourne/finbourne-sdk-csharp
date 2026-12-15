# Finbourne.Sdk.Lusid.Model.SpreadCurveDependency

For supplying a spread curve in the market data overrides of a valuation request.  A spread curve (complex market data of type SpreadCurveData) is added to a rates curve by a market data  rule that names it by market asset (see `spreadCurves` on MarketDataKeyRule and MarketDataSpecificRule).  When that rule reads the market data overrides, the spread curve it names is the override supplied under  a SpreadCurveDependency with the same market asset.  No instrument declares this dependency.
> **Inherits from:** [EconomicDependency](EconomicDependency.md)

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **MarketAsset** | **string** | Required | The market asset of the spread curve, as a market data rule names it, for example \&quot;Spread/USD/CORP-A\&quot;. |
| **Date** | **DateTimeOffset** | Required | The effectiveDate of the entity that this is a dependency for.  Unless there is an obvious date this should be, like for a historic reset, then this is the valuation date. |
| **DependencyType** | **string** | Required | Available values: OpaqueDependency, CashDependency, DiscountingDependency, EquityCurveDependency, EquityVolDependency, FxDependency, FxForwardsDependency, FxVolDependency, IndexProjectionDependency, IrVolDependency, QuoteDependency, Vendor, CalendarDependency, InflationFixingDependency, SpreadCurveDependency. Default: `DependencyTypeEnum.SpreadCurveDependency` |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SpreadCurveDependency(
    marketAsset: "...",  // required — The market asset of the spread curve, as a market data rule names it, for example \&quot;Spread/USD/CORP-A\&quot;.
    date: DateTimeOffset.Now,  // required — The effectiveDate of the entity that this is a dependency for.  Unless there is an obvious date this should be, like for a historic reset, then this is the valuation date.
    dependencyType: "..."  // required — Available values: OpaqueDependency, CashDependency, DiscountingDependency, EquityCurveDependency, EquityVolDependency, FxDependency, FxForwardsDependency, FxVolDependency, IndexProjectionDependency, IrVolDependency, QuoteDependency, Vendor, CalendarDependency, InflationFixingDependency, SpreadCurveDependency.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SpreadCurveDependency>(json);
```




[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

