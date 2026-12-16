# Finbourne.Sdk.Lusid.Api.CompositePortfoliosApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ChangeCompositePortfolioMembership**](#changecompositeportfoliomembership) | **POST** `/api/api/compositeportfolios/{scope}/{code}/constituents` | [EXPERIMENTAL] ChangeCompositePortfolioMembership: Change composite portfolio membership |
| [**CreateCompositePortfolio**](#createcompositeportfolio) | **POST** `/api/api/compositeportfolios/{scope}` | [EXPERIMENTAL] CreateCompositePortfolio: Create composite portfolio |

### Example

```csharp
using System.Collections.Generic;
using Finbourne.Sdk.Services.Lusid.Api;
using Finbourne.Sdk.Lusid.Client;
using Finbourne.Sdk.Lusid.Extensions;
using Finbourne.Sdk.Services.Lusid.Model;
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
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<CompositePortfoliosApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CompositePortfoliosApi>();
```

---

<a id="changecompositeportfoliomembership"></a>
## ChangeCompositePortfolioMembership

> PortfolioWithWarnings ChangeCompositePortfolioMembership(string scope, string code, ChangeCompositePortfolioMembershipRequest? changeCompositePortfolioMembershipRequest = null)

[EXPERIMENTAL] ChangeCompositePortfolioMembership: Change composite portfolio membership

Add a constituent to a composite portfolio from a date, or end a constituent's membership at a date. Supply  FromDate, or neither date, to add the constituent from that date or from its creation date. Supply ToDate  alone to end the constituent's open membership at that date. FromDate and ToDate must not be supplied  together.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CompositePortfoliosApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var changeCompositePortfolioMembershipRequest = new ChangeCompositePortfolioMembershipRequest?(); // ChangeCompositePortfolioMembershipRequest? (optional)
PortfolioWithWarnings result = apiInstance.ChangeCompositePortfolioMembership(scope, code, changeCompositePortfolioMembershipRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the composite portfolio. |
| **code** | **string** | path | **required** | The code of the composite portfolio. Together with the scope this uniquely identifies              the composite portfolio. |
| **changeCompositePortfolioMembershipRequest** | [ChangeCompositePortfolioMembershipRequest?](../Model/ChangeCompositePortfolioMembershipRequest?.md) | body | optional | The membership change to apply. |

### Return type

[PortfolioWithWarnings](../Model/PortfolioWithWarnings.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The composite portfolio with its membership changed, and any warnings about its configuration |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ChangeCompositePortfolioMembershipWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PortfolioWithWarnings> response = apiInstance.ChangeCompositePortfolioMembershipWithHttpInfo(scope, code, changeCompositePortfolioMembershipRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="createcompositeportfolio"></a>
## CreateCompositePortfolio

> PortfolioWithWarnings CreateCompositePortfolio(string scope, CreateCompositePortfolioRequest? createCompositePortfolioRequest = null)

[EXPERIMENTAL] CreateCompositePortfolio: Create composite portfolio

Create a composite portfolio from a set of constituent portfolios. Every constituent must be a transaction  portfolio or a derived transaction portfolio, and must share the base currency of the composite portfolio.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CompositePortfoliosApi>();
var scope = "scope_example";  // string
var createCompositePortfolioRequest = new CreateCompositePortfolioRequest?(); // CreateCompositePortfolioRequest? (optional)
PortfolioWithWarnings result = apiInstance.CreateCompositePortfolio(scope, createCompositePortfolioRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope in which to create the composite portfolio. |
| **createCompositePortfolioRequest** | [CreateCompositePortfolioRequest?](../Model/CreateCompositePortfolioRequest?.md) | body | optional | The definition of the composite portfolio. |

### Return type

[PortfolioWithWarnings](../Model/PortfolioWithWarnings.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | The created composite portfolio, with populated id, and any warnings about its configuration |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CreateCompositePortfolioWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PortfolioWithWarnings> response = apiInstance.CreateCompositePortfolioWithHttpInfo(scope, createCompositePortfolioRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

