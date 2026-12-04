# Finbourne.Sdk.Lusid.Model.SetExternalDealingEstimatesCompletenessRequest

A declaration that the external dealing estimates of the fund named in the route are complete, or not, at a dealing point, made without resending any of them.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **DealingPoint** | **DateTimeOffset** | Required | *No description available.* |
| **Complete** | **bool** | Required | *No description available.* |
| **SourceSystem** | **string** | Optional | *No description available.* |
| **Reason** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SetExternalDealingEstimatesCompletenessRequest(
    dealingPoint: DateTimeOffset.Now,  // required
    complete: true,  // required
    sourceSystem: "...",  // optional
    reason: "..."  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SetExternalDealingEstimatesCompletenessRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

