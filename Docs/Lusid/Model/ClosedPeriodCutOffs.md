# Finbourne.Sdk.Lusid.Model.ClosedPeriodCutOffs

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **AsAtClosed** | **DateTimeOffset** | Optional | The asAt closed datetime for the Closed Period |
| **HoldingsAsAtClosedOverride** | **DateTimeOffset?** | Optional | The optional AsAtClosed Override to use for building holdings in the Closed Period. If not specified, the AsAtClosed on the Closed Period will be used. |
| **ValuationAsAtClosedOverride** | **DateTimeOffset?** | Optional | The optional AsAtClosed Override to use for performing valuations in the Closed Period. If not specified, the AsAtClosed on the Closed Period will be used. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ClosedPeriodCutOffs(
    asAtClosed: DateTimeOffset.Now,  // optional — The asAt closed datetime for the Closed Period
    holdingsAsAtClosedOverride: DateTimeOffset.Now,  // optional — The optional AsAtClosed Override to use for building holdings in the Closed Period. If not specified, the AsAtClosed on the Closed Period will be used.
    valuationAsAtClosedOverride: DateTimeOffset.Now  // optional — The optional AsAtClosed Override to use for performing valuations in the Closed Period. If not specified, the AsAtClosed on the Closed Period will be used.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ClosedPeriodCutOffs>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

