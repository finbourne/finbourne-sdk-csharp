# Finbourne.Sdk.Identity.Model.AddSamlConfigurationRequest

A request to create or update the SAML configuration of the domain
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Idp** | [IdentityProviderInfo](IdentityProviderInfo.md) | Required | *No description available.* |
| **Provisioning** | [Provisioning](Provisioning.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Identity.Model;

var instance = new AddSamlConfigurationRequest(
    idp: new IdentityProviderInfo(...),  // required
    provisioning: new Provisioning(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AddSamlConfigurationRequest>(json);
```


## Related Models

- [IdentityProviderInfo](IdentityProviderInfo.md)
- [Provisioning](Provisioning.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

