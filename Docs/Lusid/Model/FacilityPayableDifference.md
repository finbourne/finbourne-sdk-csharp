# Finbourne.Sdk.Lusid.Model.FacilityPayableDifference

A date on which a Facility's principal balance and its payable differ.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Date** | **DateTimeOffset** | Required | The date the principal balance and the payable differ on. |
| **Balance** | **decimal** | Required | The principal balance at the end of the date. |
| **Payable** | **decimal** | Required | The principal on the payable at the end of the date. |
| **Difference** | **decimal** | Required | The principal balance less the payable. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FacilityPayableDifference(
    date: DateTimeOffset.Now,  // required — The date the principal balance and the payable differ on.
    balance: 0.0d,  // required — The principal balance at the end of the date.
    payable: 0.0d,  // required — The principal on the payable at the end of the date.
    difference: 0.0d  // required — The principal balance less the payable.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FacilityPayableDifference>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

