# Finbourne.Sdk.Identity.Api.IdentityProviderApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**AddSamlConfiguration**](#addsamlconfiguration) | **PUT** `/identity/api/identityprovider/saml` | [EARLY ACCESS] AddSamlConfiguration: Add SAML configuration |
| [**AddScim**](#addscim) | **PUT** `/identity/api/identityprovider/scim` | AddScim: Add SCIM |
| [**GetSamlConfiguration**](#getsamlconfiguration) | **GET** `/identity/api/identityprovider/saml` | [EARLY ACCESS] GetSamlConfiguration: Get SAML configuration |
| [**GetScim**](#getscim) | **GET** `/identity/api/identityprovider/scim` | GetScim: Get SCIM status |
| [**RemoveSamlConfiguration**](#removesamlconfiguration) | **DELETE** `/identity/api/identityprovider/saml` | [EARLY ACCESS] RemoveSamlConfiguration: Remove SAML configuration |
| [**RemoveScim**](#removescim) | **DELETE** `/identity/api/identityprovider/scim` | RemoveScim: Remove SCIM |
| [**StartSamlConfiguration**](#startsamlconfiguration) | **POST** `/identity/api/identityprovider/saml/$start` | [EARLY ACCESS] StartSamlConfiguration: Start SAML configuration |

### Example

```csharp
using System.Collections.Generic;
using Finbourne.Sdk.Services.Identity.Api;
using Finbourne.Sdk.Identity.Client;
using Finbourne.Sdk.Identity.Extensions;
using Finbourne.Sdk.Services.Identity.Model;
using Newtonsoft.Json;

// Use the ApiFactoryBuilder to build an instance of the API class.
// Credentials are loaded from the secrets.json file by default.
// See https://support.lusid.com/knowledgebase/article/KA-01667 for details.

var secretsFilename = "secrets.json";
var path = Path.Combine(Directory.GetCurrentDirectory(), secretsFilename);
// Replace with the relevant values
File.WriteAllText(
    path,
    @"{
        ""api"": {
            ""tokenUrl"": ""<your-token-url>"",
            ""baseUrl"": ""https://<your-domain>.lusid.com"",
            ""username"": ""<your-username>"",
            ""password"": ""<your-password>"",
            ""clientId"": ""<your-client-id>"",
            ""clientSecret"": ""<your-client-secret>""
        }
    }");

// uncomment the below to use configuration overrides
// var opts = new ConfigurationOptions();
// opts.TimeoutMs = 30_000;

// uncomment the below to use an api factory with overrides
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<IdentityProviderApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IdentityProviderApi>();
```

---

<a id="addsamlconfiguration"></a>
## AddSamlConfiguration

> SamlConfigurationResponse AddSamlConfiguration(AddSamlConfigurationRequest? addSamlConfigurationRequest = null)

[EARLY ACCESS] AddSamlConfiguration: Add SAML configuration

Creates or updates the SAML configuration. The X509 certificate is required when SAML is first configured with the identity provider's own values, and when they replace placeholder values (Connect), where it must be the identity provider's own certificate rather than the one saved with the placeholder values. When updating the identity provider's own values, omit the certificate to keep the current one, or provide a different certificate to rotate it. Placeholder values are always saved with a new certificate whose private key is discarded, and any certificate sent with them is ignored. The issuer and login URL must both be placeholder values or both be the identity provider's own values. The previous certificate is deleted once the new one is in use

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IdentityProviderApi>();
var addSamlConfigurationRequest = new AddSamlConfigurationRequest?(); // AddSamlConfigurationRequest? (optional)
SamlConfigurationResponse result = apiInstance.AddSamlConfiguration(addSamlConfigurationRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **addSamlConfigurationRequest** | [AddSamlConfigurationRequest?](../Model/AddSamlConfigurationRequest?.md) | body | optional | The SAML configuration |

### Return type

[SamlConfigurationResponse](../Model/SamlConfigurationResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | The created or updated SAML configuration |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AddSamlConfigurationWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<SamlConfigurationResponse> response = apiInstance.AddSamlConfigurationWithHttpInfo(addSamlConfigurationRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="addscim"></a>
## AddScim

> AddScimResponse AddScim(string? apiTokenAction = null, DateTimeOffset? oldApiTokenDeactivation = null)

AddScim: Add SCIM

Generates an API token to be used for SCIM

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IdentityProviderApi>();
var apiTokenAction = "apiTokenAction_example";  // string? (optional)
var oldApiTokenDeactivation = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
AddScimResponse result = apiInstance.AddScim(apiTokenAction, oldApiTokenDeactivation);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **apiTokenAction** | **string?** | query | optional | The action to take. For the API token. Defaults to \&quot;ensure\&quot; |
| **oldApiTokenDeactivation** | **DateTimeOffset?** | query | optional | Optional deactivation date for the old API token. Only used if apiTokenAction is \&quot;regenerate\&quot; |

### Return type

[AddScimResponse](../Model/AddScimResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The base URL and API token to be used |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AddScimWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<AddScimResponse> response = apiInstance.AddScimWithHttpInfo(apiTokenAction, oldApiTokenDeactivation);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getsamlconfiguration"></a>
## GetSamlConfiguration

> SamlConfigurationResponse GetSamlConfiguration()

[EARLY ACCESS] GetSamlConfiguration: Get SAML configuration

Gets the SAML configuration of the domain, including the details of LUSID as the service provider to enter into the identity provider

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IdentityProviderApi>();
SamlConfigurationResponse result = apiInstance.GetSamlConfiguration();
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters
This endpoint does not need any parameter.

### Return type

[SamlConfigurationResponse](../Model/SamlConfigurationResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The SAML configuration |  -  |
| **404** | No SAML configuration exists for the domain |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetSamlConfigurationWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<SamlConfigurationResponse> response = apiInstance.GetSamlConfigurationWithHttpInfo();
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getscim"></a>
## GetScim

> ScimStatusResponse GetScim()

GetScim: Get SCIM status

Gets whether SCIM is enabled for the domain. The API token itself is never returned

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IdentityProviderApi>();
ScimStatusResponse result = apiInstance.GetScim();
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters
This endpoint does not need any parameter.

### Return type

[ScimStatusResponse](../Model/ScimStatusResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The SCIM status |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetScimWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ScimStatusResponse> response = apiInstance.GetScimWithHttpInfo();
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="removesamlconfiguration"></a>
## RemoveSamlConfiguration

> void RemoveSamlConfiguration()

[EARLY ACCESS] RemoveSamlConfiguration: Remove SAML configuration

Removes the SAML configuration and deletes its X509 certificate

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IdentityProviderApi>();
apiInstance.RemoveSamlConfiguration();
```

### Parameters
This endpoint does not need any parameter.

### Return type

void (empty response body)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | No Content |  -  |
| **404** | No SAML configuration exists for the domain |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RemoveSamlConfigurationWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
apiInstance.RemoveSamlConfigurationWithHttpInfo();
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="removescim"></a>
## RemoveScim

> void RemoveScim()

RemoveScim: Remove SCIM

Deactivates any existing SCIM API token

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IdentityProviderApi>();
apiInstance.RemoveScim();
```

### Parameters
This endpoint does not need any parameter.

### Return type

void (empty response body)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | No Content |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RemoveScimWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
apiInstance.RemoveScimWithHttpInfo();
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="startsamlconfiguration"></a>
## StartSamlConfiguration

> CustomerSsoLinks StartSamlConfiguration()

[EARLY ACCESS] StartSamlConfiguration: Start SAML configuration

Starts the SAML configuration with placeholder values, so that the details of LUSID as the service provider can be entered into the identity provider before its own values are known. The placeholder values are saved with a new certificate whose private key is discarded. If placeholder values are already saved, they are saved again with a new certificate, keeping the reply address, audience and role rule, and the previous certificate is deleted. A new configuration takes its roles from the fbn-groups SAML attribute until it is connected. Fails if the identity provider's own values are already saved. Returns only the details of LUSID to enter into the identity provider; the whole SAML configuration is returned by Get SAML configuration

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IdentityProviderApi>();
CustomerSsoLinks result = apiInstance.StartSamlConfiguration();
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters
This endpoint does not need any parameter.

### Return type

[CustomerSsoLinks](../Model/CustomerSsoLinks.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | The details of LUSID to enter into the identity provider |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the StartSamlConfigurationWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CustomerSsoLinks> response = apiInstance.StartSamlConfigurationWithHttpInfo();
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

