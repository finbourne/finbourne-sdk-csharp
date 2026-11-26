# Finbourne.Sdk.Lusid.Model.VolatilityMetric

The volatility of the returns over a window looking back from each period of the grid: the population  standard deviation of the period returns in the window (divided by the number of returns, not one fewer).  It is measured over business days. Calculated returns have a return for every calendar day, so the return  of a day that is not a business day is linked into the next business day: those of the business calendar  of the Returns entity, or every day but Saturdays and Sundays when it has none. Such a day reports the  volatility of the business day before it. A window over a count of returns therefore counts business days  for a volatility, and calendar days for the other metrics. Upserted returns are measured as they were  upserted. When the window asks for it to be annualised, the volatility is scaled by the square root of  252, a year of business days.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Window** | [ReturnsMetricWindow](ReturnsMetricWindow.md) | Required | *No description available.* |
| **Type** | **string** | Required | Available values: Return, IndicativeAmount, Volatility. |
| **Alias** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new VolatilityMetric(
    window: new ReturnsMetricWindow(...),  // required
    type: "...",  // required — Available values: Return, IndicativeAmount, Volatility.
    alias: "..."  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<VolatilityMetric>(json);
```


## Related Models

- [ReturnsMetricWindow](ReturnsMetricWindow.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

