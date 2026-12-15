# Finbourne.Sdk.Lusid.Model.BuildComplexMarketDataRequest

Names a curve to build and read. The curve is named in one of two ways, and exactly one must be given:  by its stored identity (`marketDataId`), or by a recipe and a market data key (`recipeId` and `marketDataKey`).
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **EffectiveAt** | [DateTimeOrCutLabel](DateTimeOrCutLabel.md) | Required | The effective datetime or cut label on which to build the curve. |
| **MarketDataId** | [ComplexMarketDataId](ComplexMarketDataId.md) | Optional | *No description available.* |
| **RecipeId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **MarketDataKey** | **string** | Optional | The market data key a pricer would ask for, in full and without wildcards, for example \&quot;Rates.USD.USDOIS\&quot;.  Requires &#x60;recipeId&#x60;. |
| **MarketDataOverrides** | [MarketDataOverrides](MarketDataOverrides.md) | Optional | *No description available.* |
| **Dates** | **List&lt;DateTimeOffset&gt;** | Optional | Further dates at which to read the curve, beyond its own nodes, which are always returned.  Dates and tenors together may number at most 200. |
| **Tenors** | **List&lt;string&gt;** | Optional | Further points at which to read the curve, as tenors from the curve&#39;s base date, for example \&quot;5Y\&quot;.  For more information on tenors, see [Specifying tenors in LUSID](https://support.lusid.com/docs/specifying-tenors-in-lusid)  Dates and tenors together may number at most 200. |
| **Options** | [BuiltCurveReadOptions](BuiltCurveReadOptions.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new BuildComplexMarketDataRequest(
    effectiveAt: new DateTimeOrCutLabel(...),  // required — The effective datetime or cut label on which to build the curve.
    marketDataId: new ComplexMarketDataId(...),  // optional
    recipeId: new ResourceId(...),  // optional
    marketDataKey: "...",  // optional — The market data key a pricer would ask for, in full and without wildcards, for example \&quot;Rates.USD.USDOIS\&quot;.  Requires &#x60;recipeId&#x60;.
    marketDataOverrides: new MarketDataOverrides(...),  // optional
    dates: ,  // optional — Further dates at which to read the curve, beyond its own nodes, which are always returned.  Dates and tenors together may number at most 200.
    tenors: ,  // optional — Further points at which to read the curve, as tenors from the curve&#39;s base date, for example \&quot;5Y\&quot;.  For more information on tenors, see [Specifying tenors in LUSID](https://support.lusid.com/docs/specifying-tenors-in-lusid)  Dates and tenors together may number at most 200.
    options: new BuiltCurveReadOptions(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<BuildComplexMarketDataRequest>(json);
```


## Related Models

- [DateTimeOrCutLabel](DateTimeOrCutLabel.md) — used in `EffectiveAt`
- [ComplexMarketDataId](ComplexMarketDataId.md)
- [ResourceId](ResourceId.md)
- [MarketDataOverrides](MarketDataOverrides.md)
- [BuiltCurveReadOptions](BuiltCurveReadOptions.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

