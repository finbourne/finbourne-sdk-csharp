# Finbourne.Sdk.Lusid.Model.SaveAllocationsRequest

The request body for the SaveAllocations endpoint.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Placements** | [List&lt;PlacementAllocationsToSave&gt;](PlacementAllocationsToSave.md) | Required | The placements to save allocations for, each with the full set of allocations it is to hold. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SaveAllocationsRequest(
    placements: new List<PlacementAllocationsToSave>()  // required — The placements to save allocations for, each with the full set of allocations it is to hold.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SaveAllocationsRequest>(json);
```


## Related Models

- [PlacementAllocationsToSave](PlacementAllocationsToSave.md) — used in `Placements`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

