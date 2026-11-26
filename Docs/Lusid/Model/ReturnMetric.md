# Finbourne.Sdk.Lusid.Model.ReturnMetric

The rate of return over each period of the grid, or over a window looking back from each period when  one is given.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Window** | [ReturnsMetricWindow](ReturnsMetricWindow.md) | Optional | *No description available.* |
| **Type** | **string** | Required | Available values: Return, IndicativeAmount, Volatility. |
| **Alias** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ReturnMetric(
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
var instance = JsonConvert.DeserializeObject<ReturnMetric>(json);
```


## Related Models

- [ReturnsMetricWindow](ReturnsMetricWindow.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

