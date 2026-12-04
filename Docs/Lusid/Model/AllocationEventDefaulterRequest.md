# Finbourne.Sdk.Lusid.Model.AllocationEventDefaulterRequest

One line that defaulted on the call a Default names, as a request names it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **CommitmentLineId** | **string** | Required | The commitment line that defaulted. It must have been called on the defaulted call, have something outstanding on it, and not be defaulted on it already. |
| **Amount** | **decimal?** | Optional | The amount the line defaulted on, in the call currency: above zero and at most what the line still owes on the call. Absent means its whole outstanding. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventDefaulterRequest(
    commitmentLineId: "...",  // required — The commitment line that defaulted. It must have been called on the defaulted call, have something outstanding on it, and not be defaulted on it already.
    amount: 0.0d  // optional — The amount the line defaulted on, in the call currency: above zero and at most what the line still owes on the call. Absent means its whole outstanding.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventDefaulterRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

