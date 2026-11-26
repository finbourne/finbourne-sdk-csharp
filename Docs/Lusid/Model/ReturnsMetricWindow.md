# Finbourne.Sdk.Lusid.Model.ReturnsMetricWindow

The window a metric looks back over from each period of the grid, such as the last three months or the  time since inception, and how the metric is reported over it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Lookback** | **string** | Required | *No description available.* |
| **AllowPartial** | **bool** | Optional | *No description available.* |
| **Annualised** | **bool** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ReturnsMetricWindow(
    lookback: "...",  // required
    allowPartial: true,  // optional
    annualised: true  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ReturnsMetricWindow>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

