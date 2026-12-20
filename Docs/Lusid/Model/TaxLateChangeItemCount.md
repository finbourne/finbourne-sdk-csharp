# Finbourne.Sdk.Lusid.Model.TaxLateChangeItemCount

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Level** | **string** | Required | The level of the tax records. Available values: ReturnLine, Provision, PoolRecord, Holding, DisposalMatch, Classification. |
| **Added** | **int** | Required | The number of items at this level known only as the records stand. |
| **Removed** | **int** | Required | The number of items at this level known only when the return was finalised. |
| **Changed** | **int** | Required | The number of items at this level whose figures differ. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxLateChangeItemCount(
    level: "...",  // required — The level of the tax records. Available values: ReturnLine, Provision, PoolRecord, Holding, DisposalMatch, Classification.
    added: 0,  // required — The number of items at this level known only as the records stand.
    removed: 0,  // required — The number of items at this level known only when the return was finalised.
    changed: 0  // required — The number of items at this level whose figures differ.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxLateChangeItemCount>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

