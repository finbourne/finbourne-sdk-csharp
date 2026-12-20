# Finbourne.Sdk.Lusid.Model.TaxTakeOnReconciliationResponse

The reconciliation of a chargeable gains take-on: what LUSID holds against the take-on as loaded, one row for each check.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **FundId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **EffectiveAt** | **DateTimeOffset** | Optional | The take-on date the reconciliation was read at. |
| **AsAt** | **DateTimeOffset** | Optional | The asAt the reconciliation was read at. |
| **IsCompany** | **bool** | Optional | True when the Fund is a company, so the checks cover each of its member funds within the return. |
| **Summary** | [TaxTakeOnCheckSummary](TaxTakeOnCheckSummary.md) | Optional | *No description available.* |
| **Checks** | [List&lt;TaxTakeOnCheckRow&gt;](TaxTakeOnCheckRow.md) | Optional | The checks, one row for each item compared. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxTakeOnReconciliationResponse(
    fundId: new ResourceId(...),  // optional
    effectiveAt: DateTimeOffset.Now,  // optional — The take-on date the reconciliation was read at.
    asAt: DateTimeOffset.Now,  // optional — The asAt the reconciliation was read at.
    isCompany: true,  // optional — True when the Fund is a company, so the checks cover each of its member funds within the return.
    summary: new TaxTakeOnCheckSummary(...),  // optional
    checks: new List<TaxTakeOnCheckRow>()  // optional — The checks, one row for each item compared.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxTakeOnReconciliationResponse>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [TaxTakeOnCheckSummary](TaxTakeOnCheckSummary.md)
- [TaxTakeOnCheckRow](TaxTakeOnCheckRow.md) — used in `Checks`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

