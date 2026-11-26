# Finbourne.Sdk.Identity.Model.ScimStatusResponse

Whether SCIM provisioning is enabled for the domain. Never includes the token
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Enabled** | **bool** | Optional | Whether SCIM is enabled, i.e. at least one SCIM API token is still valid |
| **BaseUrl** | **string** | Optional | The base URL to configure in the identity provider for SCIM. Null when SCIM is not enabled |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Identity.Model;

var instance = new ScimStatusResponse(
    enabled: true,  // optional — Whether SCIM is enabled, i.e. at least one SCIM API token is still valid
    baseUrl: "..."  // optional — The base URL to configure in the identity provider for SCIM. Null when SCIM is not enabled
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ScimStatusResponse>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

