# Finbourne.Sdk.Lusid.Model.TaxTakeOnSignOffRequest

A request to sign off a chargeable gains take-on: the take-on date and the asAt of the reconciliation that was read.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **EffectiveAt** | **DateTimeOffset** | Required | The take-on date to sign off. |
| **AsAt** | **DateTimeOffset** | Required | The asAt of the reconciliation that was read and is being signed off, as returned by GetTaxTakeOnReconciliation. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxTakeOnSignOffRequest(
    effectiveAt: DateTimeOffset.Now,  // required — The take-on date to sign off.
    asAt: DateTimeOffset.Now  // required — The asAt of the reconciliation that was read and is being signed off, as returned by GetTaxTakeOnReconciliation.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxTakeOnSignOffRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

