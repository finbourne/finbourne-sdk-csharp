# Finbourne.Sdk.Identity.Model.Provisioning

How users signing in through the identity provider are provisioned
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Roles** | [ProvisioningRoles](ProvisioningRoles.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Identity.Model;

var instance = new Provisioning(
    roles: new ProvisioningRoles(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<Provisioning>(json);
```


## Related Models

- [ProvisioningRoles](ProvisioningRoles.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

