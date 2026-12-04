# Finbourne.Sdk.Lusid.Model.CloseComplianceBreachesV3Request

Closes several compliance breaches, reporting the ones that could not be closed.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Ids** | [List&lt;ResourceId&gt;](ResourceId.md) | Required | *No description available.* |
| **Reason** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new CloseComplianceBreachesV3Request(
    ids: new List<ResourceId>(),  // required
    reason: "..."  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CloseComplianceBreachesV3Request>(json);
```


## Related Models

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

