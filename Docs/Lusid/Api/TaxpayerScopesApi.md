# Finbourne.Sdk.Lusid.Api.TaxpayerScopesApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteTaxpayerScope**](#deletetaxpayerscope) | **DELETE** `/api/api/taxpayerscopes/{scope}/{code}` | [EARLY ACCESS] DeleteTaxpayerScope: Delete a Taxpayer Scope. |
| [**GetTaxpayerScope**](#gettaxpayerscope) | **GET** `/api/api/taxpayerscopes/{scope}/{code}` | [EARLY ACCESS] GetTaxpayerScope: Get a Taxpayer Scope. |
| [**ListTaxpayerScopes**](#listtaxpayerscopes) | **GET** `/api/api/taxpayerscopes` | [EARLY ACCESS] ListTaxpayerScopes: List Taxpayer Scopes. |
| [**UpsertTaxpayerScope**](#upserttaxpayerscope) | **PUT** `/api/api/taxpayerscopes/{scope}/{code}` | [EARLY ACCESS] UpsertTaxpayerScope: Upsert a Taxpayer Scope. |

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
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<TaxpayerScopesApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TaxpayerScopesApi>();
```

---

<a id="deletetaxpayerscope"></a>
## DeleteTaxpayerScope

> DeletedEntityResponse DeleteTaxpayerScope(string scope, string code, DateTimeOrCutLabel? effectiveAt = null)

[EARLY ACCESS] DeleteTaxpayerScope: Delete a Taxpayer Scope.

Delete a Taxpayer Scope from the given effective datetime. It remains retrievable at earlier effective datetimes.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TaxpayerScopesApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
DeletedEntityResponse result = apiInstance.DeleteTaxpayerScope(scope, code, effectiveAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Taxpayer Scope to be deleted. |
| **code** | **string** | path | **required** | The code of the Taxpayer Scope to be deleted. Together with the scope this uniquely identifies the Taxpayer Scope. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label from which the Taxpayer Scope is deleted. Defaults to the current LUSID system datetime if not specified. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the Taxpayer Scope was deleted. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteTaxpayerScopeWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteTaxpayerScopeWithHttpInfo(scope, code, effectiveAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxpayerscope"></a>
## GetTaxpayerScope

> TaxpayerScope GetTaxpayerScope(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetTaxpayerScope: Get a Taxpayer Scope.

Retrieve a particular Taxpayer Scope, with the options in force at an effective and asAt datetime.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TaxpayerScopesApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
TaxpayerScope result = apiInstance.GetTaxpayerScope(scope, code, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Taxpayer Scope. |
| **code** | **string** | path | **required** | The code of the Taxpayer Scope. Together with the scope this uniquely identifies the Taxpayer Scope. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to retrieve the Taxpayer Scope. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the Taxpayer Scope. Defaults to returning the latest version if not specified. |

### Return type

[TaxpayerScope](../Model/TaxpayerScope.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Taxpayer Scope. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxpayerScopeWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxpayerScope> response = apiInstance.GetTaxpayerScopeWithHttpInfo(scope, code, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtaxpayerscopes"></a>
## ListTaxpayerScopes

> PagedResourceListOfTaxpayerScope ListTaxpayerScopes(DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null)

[EARLY ACCESS] ListTaxpayerScopes: List Taxpayer Scopes.

List all the Taxpayer Scopes matching the given criteria.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TaxpayerScopesApi>();
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
PagedResourceListOfTaxpayerScope result = apiInstance.ListTaxpayerScopes(effectiveAt, asAt, page, limit, filter, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to list the Taxpayer Scopes. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list Taxpayer Scopes. Defaults to returning the latest version of each Taxpayer Scope if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing Taxpayer Scopes; this value is returned from the previous call. If a pagination token is provided, the filter, effectiveAt and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the results. The filterable fields are Id.Scope, Id.Code, DisplayName, Description, EquivalenceGroupDatasetId.Scope, EquivalenceGroupDatasetId.Code and Version. For example, to filter on the display name, specify \&quot;DisplayName startswith &#39;Example&#39;\&quot;. For more information about filtering results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of field names to sort by, each suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot;. |

### Return type

[PagedResourceListOfTaxpayerScope](../Model/PagedResourceListOfTaxpayerScope.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Taxpayer Scopes. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTaxpayerScopesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfTaxpayerScope> response = apiInstance.ListTaxpayerScopesWithHttpInfo(effectiveAt, asAt, page, limit, filter, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upserttaxpayerscope"></a>
## UpsertTaxpayerScope

> TaxpayerScope UpsertTaxpayerScope(string scope, string code, UpsertTaxpayerScopeRequest upsertTaxpayerScopeRequest)

[EARLY ACCESS] UpsertTaxpayerScope: Upsert a Taxpayer Scope.

Create a Taxpayer Scope, or replace all of its options from an effective datetime. A change becomes a new  bitemporal version: the options in force at earlier effective datetimes, and as of earlier asAt datetimes,  remain retrievable. An option that the request leaves out takes its default, and not the value it had before.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TaxpayerScopesApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var upsertTaxpayerScopeRequest = new UpsertTaxpayerScopeRequest(); // UpsertTaxpayerScopeRequest
TaxpayerScope result = apiInstance.UpsertTaxpayerScope(scope, code, upsertTaxpayerScopeRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Taxpayer Scope. |
| **code** | **string** | path | **required** | The code of the Taxpayer Scope. Together with the scope this uniquely identifies the Taxpayer Scope. |
| **upsertTaxpayerScopeRequest** | [UpsertTaxpayerScopeRequest](../Model/UpsertTaxpayerScopeRequest.md) | body | **required** | The options of the Taxpayer Scope from the effective datetime in the request, or the current LUSID system datetime if not specified. |

### Return type

[TaxpayerScope](../Model/TaxpayerScope.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The Taxpayer Scope as it stands from the effective datetime. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertTaxpayerScopeWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxpayerScope> response = apiInstance.UpsertTaxpayerScopeWithHttpInfo(scope, code, upsertTaxpayerScopeRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

