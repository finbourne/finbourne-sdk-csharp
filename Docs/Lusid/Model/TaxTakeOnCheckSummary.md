# Finbourne.Sdk.Lusid.Model.TaxTakeOnCheckSummary

The number of take-on reconciliation checks by status.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Total** | **int** | Optional | The number of checks. |
| **Passed** | **int** | Optional | The number of checks whose two sides agree within tolerance. |
| **Failed** | **int** | Optional | The number of checks whose two sides differ by more than the tolerance. |
| **NotApplicable** | **int** | Optional | The number of checks that have nothing to compare, for example the indexation date of a record loaded without one. |
| **AllPassing** | **bool** | Optional | True when there is at least one passing check and no failing check. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxTakeOnCheckSummary(
    total: 0,  // optional — The number of checks.
    passed: 0,  // optional — The number of checks whose two sides agree within tolerance.
    failed: 0,  // optional — The number of checks whose two sides differ by more than the tolerance.
    notApplicable: 0,  // optional — The number of checks that have nothing to compare, for example the indexation date of a record loaded without one.
    allPassing: true  // optional — True when there is at least one passing check and no failing check.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxTakeOnCheckSummary>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

