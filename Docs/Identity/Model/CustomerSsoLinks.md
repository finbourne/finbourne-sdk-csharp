# Finbourne.Sdk.Identity.Model.CustomerSsoLinks

The details of LUSID as the service provider, to be entered into the identity provider to configure SAML
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **AssertionConsumerServiceUrl** | **string** | Optional | The URL that the identity provider sends SAML responses to (also known as the reply URL) |
| **EntityId** | **string** | Optional | The Entity ID (also known as the audience) of LUSID as the service provider |
| **RelayState** | **string** | Optional | The default relay state to configure in the identity provider, so that users are sent to the domain after signing in |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Identity.Model;

var instance = new CustomerSsoLinks(
    assertionConsumerServiceUrl: "...",  // optional — The URL that the identity provider sends SAML responses to (also known as the reply URL)
    entityId: "...",  // optional — The Entity ID (also known as the audience) of LUSID as the service provider
    relayState: "..."  // optional — The default relay state to configure in the identity provider, so that users are sent to the domain after signing in
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CustomerSsoLinks>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

