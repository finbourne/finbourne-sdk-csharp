# Finbourne.Sdk.Identity.Api.CellManagementApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**AcceptCellAttachment**](#acceptcellattachment) | **POST** `/identity/api/cellmanagement/acceptattachment` | [EARLY ACCESS] AcceptCellAttachment: Accept (or retry) a cell attachment |
| [**DetachParentCell**](#detachparentcell) | **PUT** `/identity/api/cellmanagement/detach` | [EARLY ACCESS] DetachParentCell: Detach this cell from its parent |
| [**GetCellParentStatus**](#getcellparentstatus) | **GET** `/identity/api/cellmanagement/parentcell` | [EARLY ACCESS] GetCellParentStatus: Get cell parent status |
| [**RefuseCellAttachment**](#refusecellattachment) | **POST** `/identity/api/cellmanagement/refuseattachment` | [EARLY ACCESS] RefuseCellAttachment: Refuse a Proposed cell attachment |
| [**RemovePrimaryDomain**](#removeprimarydomain) | **DELETE** `/identity/api/cellmanagement/primarydomain` | [EARLY ACCESS] RemovePrimaryDomain: Remove primary domain |
| [**RotateAttachingKey**](#rotateattachingkey) | **PUT** `/identity/api/cellmanagement/attachingkey/rotate` | [EARLY ACCESS] RotateAttachingKey: Rotate the stored Attaching Key on an Attached cell |
| [**RotateDomainKeys**](#rotatedomainkeys) | **POST** `/identity/api/cellmanagement/rotatedomainkeys` | [EARLY ACCESS] RotateDomainKeys: Rotate the keys this cell&#39;s domains use with the parent admin portal |
| [**SetAttachingKey**](#setattachingkey) | **PUT** `/identity/api/cellmanagement/attachingkey` | [EARLY ACCESS] SetAttachingKey: Store the Attaching Key pasted from the parent admin portal |
| [**SetParentCell**](#setparentcell) | **PUT** `/identity/api/cellmanagement/parentcell` | [EARLY ACCESS] SetParentCell: Set parent cell |
| [**SetPrimaryDomain**](#setprimarydomain) | **PUT** `/identity/api/cellmanagement/primarydomain` | [EARLY ACCESS] SetPrimaryDomain: Set primary domain |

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
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<CellManagementApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
```

---

<a id="acceptcellattachment"></a>
## AcceptCellAttachment

> CellParentStatusResponse AcceptCellAttachment()

[EARLY ACCESS] AcceptCellAttachment: Accept (or retry) a cell attachment

Confirms a Proposed attachment, or retries one that previously failed, and registers the cell with the parent admin domain. The cell must be `Proposed` (with an Attaching Key already set through `SetAttachingKey`) or `Failed`. A retry resumes from the last completed registration step, so it is safe to call repeatedly after a failure. To abandon a failed attempt instead, call `DetachParentCell`. Only the designated primary domain may call this. Requires JWT authentication.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
CellParentStatusResponse result = apiInstance.AcceptCellAttachment();
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters
This endpoint does not need any parameter.

### Return type

[CellParentStatusResponse](../Model/CellParentStatusResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated cell parent status |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AcceptCellAttachmentWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CellParentStatusResponse> response = apiInstance.AcceptCellAttachmentWithHttpInfo();
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="detachparentcell"></a>
## DetachParentCell

> CellParentStatusResponse DetachParentCell(DetachParentCellRequest detachParentCellRequest)

[EARLY ACCESS] DetachParentCell: Detach this cell from its parent

Double-invoke pattern. The first call with `Confirm=false` moves the cell to Detaching; the second call with `Confirm=true` detaches it: the parent admin domain's access to this cell is revoked, the stored Attaching Key is deleted, and the parent admin domain is notified where possible. The cell must be `Attached`, `Attaching`, `Failed` or `Detaching`. To retry a Failed attachment instead of abandoning it, call `AcceptCellAttachment`. Only the designated primary domain may call this. Requires JWT authentication.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
var detachParentCellRequest = new DetachParentCellRequest(); // DetachParentCellRequest
CellParentStatusResponse result = apiInstance.DetachParentCell(detachParentCellRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **detachParentCellRequest** | [DetachParentCellRequest](../Model/DetachParentCellRequest.md) | body | **required** |  |

### Return type

[CellParentStatusResponse](../Model/CellParentStatusResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated cell parent status |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DetachParentCellWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CellParentStatusResponse> response = apiInstance.DetachParentCellWithHttpInfo(detachParentCellRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcellparentstatus"></a>
## GetCellParentStatus

> CellParentStatusResponse GetCellParentStatus()

[EARLY ACCESS] GetCellParentStatus: Get cell parent status

Returns the current cell parent relationship status including primary domain, admin domain name, and attachment status.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
CellParentStatusResponse result = apiInstance.GetCellParentStatus();
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters
This endpoint does not need any parameter.

### Return type

[CellParentStatusResponse](../Model/CellParentStatusResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The cell parent status |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetCellParentStatusWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CellParentStatusResponse> response = apiInstance.GetCellParentStatusWithHttpInfo();
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="refusecellattachment"></a>
## RefuseCellAttachment

> CellParentStatusResponse RefuseCellAttachment()

[EARLY ACCESS] RefuseCellAttachment: Refuse a Proposed cell attachment

Rejects a Proposed attachment, deletes the stored Attaching Key, and returns the cell to Standalone. Only the designated primary domain may call this. Requires JWT authentication.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
CellParentStatusResponse result = apiInstance.RefuseCellAttachment();
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters
This endpoint does not need any parameter.

### Return type

[CellParentStatusResponse](../Model/CellParentStatusResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated cell parent status |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RefuseCellAttachmentWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CellParentStatusResponse> response = apiInstance.RefuseCellAttachmentWithHttpInfo();
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="removeprimarydomain"></a>
## RemovePrimaryDomain

> CellParentStatusResponse RemovePrimaryDomain()

[EARLY ACCESS] RemovePrimaryDomain: Remove primary domain

Removes the primary domain designation for this cell. Only the current primary domain or FINBOURNE staff can perform this. Requires JWT authentication (PAT tokens are rejected).

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
CellParentStatusResponse result = apiInstance.RemovePrimaryDomain();
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters
This endpoint does not need any parameter.

### Return type

[CellParentStatusResponse](../Model/CellParentStatusResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated cell parent status |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RemovePrimaryDomainWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CellParentStatusResponse> response = apiInstance.RemovePrimaryDomainWithHttpInfo();
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="rotateattachingkey"></a>
## RotateAttachingKey

> CellParentStatusResponse RotateAttachingKey(RotateAttachingKeyRequest rotateAttachingKeyRequest)

[EARLY ACCESS] RotateAttachingKey: Rotate the stored Attaching Key on an Attached cell

Replaces the stored Attaching Key with a new one issued by the parent admin portal, for example after the key has been refreshed there. The cell's attachment status and parent admin domain are unchanged. The cell must currently be `Attached`. Only the designated primary domain may call this. Requires JWT authentication (PAT tokens are rejected).

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
var rotateAttachingKeyRequest = new RotateAttachingKeyRequest(); // RotateAttachingKeyRequest
CellParentStatusResponse result = apiInstance.RotateAttachingKey(rotateAttachingKeyRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **rotateAttachingKeyRequest** | [RotateAttachingKeyRequest](../Model/RotateAttachingKeyRequest.md) | body | **required** |  |

### Return type

[CellParentStatusResponse](../Model/CellParentStatusResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated cell parent status |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RotateAttachingKeyWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CellParentStatusResponse> response = apiInstance.RotateAttachingKeyWithHttpInfo(rotateAttachingKeyRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="rotatedomainkeys"></a>
## RotateDomainKeys

> CellParentStatusResponse RotateDomainKeys()

[EARLY ACCESS] RotateDomainKeys: Rotate the keys this cell's domains use with the parent admin portal

Schedules every key that this cell's domains use to authenticate with the parent admin portal for replacement, whatever its expiry date. Replacement happens asynchronously, within about an hour of the call, and each new key is sent to the parent admin portal. Use this when a key may have been compromised, or when the parent admin portal no longer holds a domain's current key. The cell must currently be `Attached`. Only the designated primary domain may call this. Requires JWT authentication (PAT tokens are rejected).

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
CellParentStatusResponse result = apiInstance.RotateDomainKeys();
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters
This endpoint does not need any parameter.

### Return type

[CellParentStatusResponse](../Model/CellParentStatusResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The cell parent status |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RotateDomainKeysWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CellParentStatusResponse> response = apiInstance.RotateDomainKeysWithHttpInfo();
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="setattachingkey"></a>
## SetAttachingKey

> CellParentStatusResponse SetAttachingKey(SetAttachingKeyRequest setAttachingKeyRequest)

[EARLY ACCESS] SetAttachingKey: Store the Attaching Key pasted from the parent admin portal

Stores the Attaching Key issued by the parent admin portal and records a Proposed attachment to the given parent admin domain. Only the designated primary domain may call this. Requires JWT authentication (PAT tokens are rejected).

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
var setAttachingKeyRequest = new SetAttachingKeyRequest(); // SetAttachingKeyRequest
CellParentStatusResponse result = apiInstance.SetAttachingKey(setAttachingKeyRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **setAttachingKeyRequest** | [SetAttachingKeyRequest](../Model/SetAttachingKeyRequest.md) | body | **required** |  |

### Return type

[CellParentStatusResponse](../Model/CellParentStatusResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated cell parent status |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SetAttachingKeyWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CellParentStatusResponse> response = apiInstance.SetAttachingKeyWithHttpInfo(setAttachingKeyRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="setparentcell"></a>
## SetParentCell

> CellParentStatusResponse SetParentCell(SetParentCellRequest setParentCellRequest)

[EARLY ACCESS] SetParentCell: Set parent cell

Sets the parent cell for this cell. Uses a double-invoke pattern: first call (confirm=false) sets status to Proposed, second call (confirm=true) transitions to Attaching. Only the designated primary domain can call this. Requires JWT authentication (PAT tokens are rejected).

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
var setParentCellRequest = new SetParentCellRequest(); // SetParentCellRequest
CellParentStatusResponse result = apiInstance.SetParentCell(setParentCellRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **setParentCellRequest** | [SetParentCellRequest](../Model/SetParentCellRequest.md) | body | **required** |  |

### Return type

[CellParentStatusResponse](../Model/CellParentStatusResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated cell parent status |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SetParentCellWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CellParentStatusResponse> response = apiInstance.SetParentCellWithHttpInfo(setParentCellRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="setprimarydomain"></a>
## SetPrimaryDomain

> CellParentStatusResponse SetPrimaryDomain()

[EARLY ACCESS] SetPrimaryDomain: Set primary domain

Designates the calling domain as the primary domain for this cell. Requires JWT authentication (PAT tokens are rejected).

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CellManagementApi>();
CellParentStatusResponse result = apiInstance.SetPrimaryDomain();
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters
This endpoint does not need any parameter.

### Return type

[CellParentStatusResponse](../Model/CellParentStatusResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated cell parent status |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SetPrimaryDomainWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CellParentStatusResponse> response = apiInstance.SetPrimaryDomainWithHttpInfo();
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

