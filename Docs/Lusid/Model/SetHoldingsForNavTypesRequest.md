# Finbourne.Sdk.Lusid.Model.SetHoldingsForNavTypesRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **NavTypes** | [List&lt;NavTypeHoldingsRequest&gt;](NavTypeHoldingsRequest.md) | Required | The holdings to set, one entry per NAV type. Each entry names its NAV type and contains the target holdings and optional reconciliation and movement overrides for it. A NAV type may appear only once. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SetHoldingsForNavTypesRequest(
    navTypes: new List<NavTypeHoldingsRequest>()  // required — The holdings to set, one entry per NAV type. Each entry names its NAV type and contains the target holdings and optional reconciliation and movement overrides for it. A NAV type may appear only once.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SetHoldingsForNavTypesRequest>(json);
```


## Related Models

- [NavTypeHoldingsRequest](NavTypeHoldingsRequest.md) — used in `NavTypes`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

