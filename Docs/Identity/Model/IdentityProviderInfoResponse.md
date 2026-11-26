# Finbourne.Sdk.Identity.Model.IdentityProviderInfoResponse

The identity provider details
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Issuer** | **string** | Optional | The issuer (also known as the Entity ID) of the identity provider |
| **LoginUrl** | **string** | Optional | The URL of the identity provider that users are sent to in order to sign in |
| **X509Certificate** | **string** | Optional | The X509 signing certificate of the identity provider currently in use, as a base64 encoded DER certificate |
| **X509CertificateExpiry** | **DateTimeOffset?** | Optional | The expiry of the X509 certificate currently in use |
| **X509CertificateThumbprint** | **string** | Optional | The base64url encoded SHA-256 thumbprint of the X509 certificate currently in use |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Identity.Model;

var instance = new IdentityProviderInfoResponse(
    issuer: "...",  // optional — The issuer (also known as the Entity ID) of the identity provider
    loginUrl: "...",  // optional — The URL of the identity provider that users are sent to in order to sign in
    x509Certificate: "...",  // optional — The X509 signing certificate of the identity provider currently in use, as a base64 encoded DER certificate
    x509CertificateExpiry: DateTimeOffset.Now,  // optional — The expiry of the X509 certificate currently in use
    x509CertificateThumbprint: "..."  // optional — The base64url encoded SHA-256 thumbprint of the X509 certificate currently in use
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<IdentityProviderInfoResponse>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

