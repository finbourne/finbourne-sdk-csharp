# Finbourne.Sdk.Lusid.Model.IndicativeAmountMetric

The amount a seed amount grows to: the seed amount multiplied by one plus the return over the metric's  window. Without a window that is the return of each period, as for the lookback 'PERIODRETURN', so every  period starts again from the seed amount.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **SeedAmount** | **string** | Required | *No description available.* |
| **Window** | [ReturnsMetricWindow](ReturnsMetricWindow.md) | Optional | *No description available.* |
| **Type** | **string** | Required | Available values: Return, IndicativeAmount, Volatility. |
| **Alias** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new IndicativeAmountMetric(
    seedAmount: "...",  // required
    window: new ReturnsMetricWindow(...),  // optional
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
var instance = JsonConvert.DeserializeObject<IndicativeAmountMetric>(json);
```

- [ReturnsMetricWindow](ReturnsMetricWindow.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

