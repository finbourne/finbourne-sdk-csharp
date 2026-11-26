# Finbourne.Sdk.Lusid.Model.HoldingEntitlementsResponse

The holding entitlements that were upserted, and the failures for those that could not be.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Values** | [Dictionary&lt;string, HoldingEntitlement&gt;](HoldingEntitlement.md) | Optional | The collection of successfully upserted entitlements |
| **Failed** | [Dictionary&lt;string, ErrorDetail&gt;](ErrorDetail.md) | Optional | The collection of error information for entitlements that could not be upserted |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new HoldingEntitlementsResponse(
    values: new HoldingEntitlement(...),  // optional — The collection of successfully upserted entitlements
    failed: new ErrorDetail(...)  // optional — The collection of error information for entitlements that could not be upserted
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<HoldingEntitlementsResponse>(json);
```


## Related Models

- [HoldingEntitlement](HoldingEntitlement.md) — used in `Values`
- [ErrorDetail](ErrorDetail.md) — used in `Failed`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

