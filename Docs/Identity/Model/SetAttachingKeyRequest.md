# Finbourne.Sdk.Identity.Model.SetAttachingKeyRequest

Request body for setting the Attaching Key on a child cell. Together the values identify the parent admin domain, this cell as the parent knows it, and the key used to authenticate the attachment.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Pat** | **string** | Required | The Attaching Key issued by the parent admin portal when the cell was registered there. |
| **ParentDomainName** | **string** | Required | The parent admin domain that issued the Attaching Key. Once set, the parent admin domain cannot be changed by later calls. |
| **ParentAssignedCellId** | **long** | Optional | The identifier the parent admin portal assigned to this cell, shown alongside the Attaching Key. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Identity.Model;

var instance = new SetAttachingKeyRequest(
    pat: "...",  // required — The Attaching Key issued by the parent admin portal when the cell was registered there.
    parentDomainName: "...",  // required — The parent admin domain that issued the Attaching Key. Once set, the parent admin domain cannot be changed by later calls.
    parentAssignedCellId: 0L  // optional — The identifier the parent admin portal assigned to this cell, shown alongside the Attaching Key.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SetAttachingKeyRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

