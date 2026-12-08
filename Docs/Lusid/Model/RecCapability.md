# Finbourne.Sdk.Lusid.Model.RecCapability

One operation that the calling user can try on a rec entity, with each of its two gates reported separately.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PermittedByStatus** | **bool** | Required | True if the state of the rec permits the operation. The state can change before the caller tries the operation. |
| **PermittedByEntitlement** | **bool** | Required | True if the calling user holds the entitlement action for the operation. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecCapability(
    permittedByStatus: true,  // required — True if the state of the rec permits the operation. The state can change before the caller tries the operation.
    permittedByEntitlement: true  // required — True if the calling user holds the entitlement action for the operation.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecCapability>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

