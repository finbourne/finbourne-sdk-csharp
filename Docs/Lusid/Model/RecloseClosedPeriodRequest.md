# Finbourne.Sdk.Lusid.Model.RecloseClosedPeriodRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **AsAtClosed** | **DateTimeOffset** | Required | The new asAt closed datetime for the Closed Period. It must not be earlier than the current one, nor later than the latest asAt in LUSID. |
| **HoldingsAsAtClosedOverride** | **DateTimeOffset?** | Optional | The new AsAtClosed Override to use for building holdings in the Closed Period. If not specified, holdings use the AsAtClosed. The cut-off holdings read at must not move earlier, so leaving out an existing override is only valid if the AsAtClosed covers it. |
| **ValuationAsAtClosedOverride** | **DateTimeOffset?** | Optional | The new AsAtClosed Override to use for performing valuations in the Closed Period. If not specified, valuations use the AsAtClosed. The cut-off valuations read at must not move earlier, so leaving out an existing override is only valid if the AsAtClosed covers it. |
| **Reason** | **string** | Optional | An optional reason for the re-close, stored on every version of every Closed Period it changes. |
| **Preview** | **bool** | Optional | When true, returns the changes the re-close would make without making them. Defaults to false. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecloseClosedPeriodRequest(
    asAtClosed: DateTimeOffset.Now,  // required — The new asAt closed datetime for the Closed Period. It must not be earlier than the current one, nor later than the latest asAt in LUSID.
    holdingsAsAtClosedOverride: DateTimeOffset.Now,  // optional — The new AsAtClosed Override to use for building holdings in the Closed Period. If not specified, holdings use the AsAtClosed. The cut-off holdings read at must not move earlier, so leaving out an existing override is only valid if the AsAtClosed covers it.
    valuationAsAtClosedOverride: DateTimeOffset.Now,  // optional — The new AsAtClosed Override to use for performing valuations in the Closed Period. If not specified, valuations use the AsAtClosed. The cut-off valuations read at must not move earlier, so leaving out an existing override is only valid if the AsAtClosed covers it.
    reason: "...",  // optional — An optional reason for the re-close, stored on every version of every Closed Period it changes.
    preview: true  // optional — When true, returns the changes the re-close would make without making them. Defaults to false.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecloseClosedPeriodRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

