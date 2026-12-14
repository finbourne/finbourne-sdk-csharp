# Finbourne.Sdk.Identity.Model.RotateAttachingKeyRequest

Request body for replacing the Attaching Key on a cell that is already Attached to a parent admin domain. The parent admin domain is unchanged.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Pat** | **string** | Required | The new Attaching Key issued by the parent admin portal. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Identity.Model;

var instance = new RotateAttachingKeyRequest(
    pat: "..."  // required — The new Attaching Key issued by the parent admin portal.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RotateAttachingKeyRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

