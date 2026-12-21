# Finbourne.Sdk.Lusid.Model.TaxReturnPriorPeriodLine

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PeriodId** | **string** | Optional | The label of the earlier period the line is for. |
| **LineA** | **decimal** | Optional | Line A of the earlier period as its records now give it, less line A as filed, less any part an earlier return already carried. |
| **LineD** | **decimal** | Optional | The deemed-disposal instalments of the earlier period as its records now give them, less those filed, less any part an earlier return already carried. |
| **LineLR** | **decimal** | Optional | Line LR of the earlier period as its records now give it, less line LR as filed, less any part an earlier return already carried. |
| **Total** | **decimal** | Optional | The sum of the line A, line D and line LR differences for the earlier period. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxReturnPriorPeriodLine(
    periodId: "...",  // optional — The label of the earlier period the line is for.
    lineA: 0.0d,  // optional — Line A of the earlier period as its records now give it, less line A as filed, less any part an earlier return already carried.
    lineD: 0.0d,  // optional — The deemed-disposal instalments of the earlier period as its records now give them, less those filed, less any part an earlier return already carried.
    lineLR: 0.0d,  // optional — Line LR of the earlier period as its records now give it, less line LR as filed, less any part an earlier return already carried.
    total: 0.0d  // optional — The sum of the line A, line D and line LR differences for the earlier period.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxReturnPriorPeriodLine>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

