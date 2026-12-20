# Finbourne.Sdk.Lusid.Model.TaxChangeField

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Name** | **string** | Required | The name of the figure, for example Units, Cost, IndexedCost, ChargeableGain, Amount, ProvisionAmount, Status or Leaf. |
| **Before** | **decimal?** | Optional | The figure at fromAsAt, where it is a number. Absent when the item was not known at fromAsAt. |
| **After** | **decimal?** | Optional | The figure at toAsAt, where it is a number. Absent when the item was not known at toAsAt. |
| **BeforeText** | **string** | Optional | The figure at fromAsAt, where it is not a number. Absent when the item was not known at fromAsAt. |
| **AfterText** | **string** | Optional | The figure at toAsAt, where it is not a number. Absent when the item was not known at toAsAt. |
| **Changed** | **bool** | Required | Whether the figure differs between the two as-at times. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxChangeField(
    name: "...",  // required — The name of the figure, for example Units, Cost, IndexedCost, ChargeableGain, Amount, ProvisionAmount, Status or Leaf.
    before: 0.0d,  // optional — The figure at fromAsAt, where it is a number. Absent when the item was not known at fromAsAt.
    after: 0.0d,  // optional — The figure at toAsAt, where it is a number. Absent when the item was not known at toAsAt.
    beforeText: "...",  // optional — The figure at fromAsAt, where it is not a number. Absent when the item was not known at fromAsAt.
    afterText: "...",  // optional — The figure at toAsAt, where it is not a number. Absent when the item was not known at toAsAt.
    changed: true  // required — Whether the figure differs between the two as-at times.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxChangeField>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

