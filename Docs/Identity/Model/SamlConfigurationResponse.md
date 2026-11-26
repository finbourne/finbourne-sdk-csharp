# Finbourne.Sdk.Identity.Model.SamlConfigurationResponse

The SAML configuration of the domain
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Idp** | [IdentityProviderInfoResponse](IdentityProviderInfoResponse.md) | Optional | *No description available.* |
| **Lusid** | [CustomerSsoLinks](CustomerSsoLinks.md) | Optional | *No description available.* |
| **Provisioning** | [Provisioning](Provisioning.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Identity.Model;

var instance = new SamlConfigurationResponse(
    idp: new IdentityProviderInfoResponse(...),  // optional
    lusid: new CustomerSsoLinks(...),  // optional
    provisioning: new Provisioning(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SamlConfigurationResponse>(json);
```


## Related Models

- [IdentityProviderInfoResponse](IdentityProviderInfoResponse.md)
- [CustomerSsoLinks](CustomerSsoLinks.md)
- [Provisioning](Provisioning.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

