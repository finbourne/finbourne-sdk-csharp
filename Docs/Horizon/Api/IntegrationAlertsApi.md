# Finbourne.Sdk.Horizon.Api.IntegrationAlertsApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**AcknowledgeAlert**](#acknowledgealert) | **POST** `/horizon/api/integrations/alerts/{alertId}/acknowledge` | [EXPERIMENTAL] AcknowledgeAlert: Acknowledge an alert |
| [**DismissAlert**](#dismissalert) | **POST** `/horizon/api/integrations/alerts/{alertId}/dismiss` | [EXPERIMENTAL] DismissAlert: Dismiss an alert |
| [**ListAlerts**](#listalerts) | **GET** `/horizon/api/integrations/alerts` | [EXPERIMENTAL] ListAlerts: List open alerts |
| [**SnoozeAlert**](#snoozealert) | **POST** `/horizon/api/integrations/alerts/{alertId}/snooze` | [EXPERIMENTAL] SnoozeAlert: Snooze an alert |

### Example

```csharp
using System.Collections.Generic;
using Finbourne.Sdk.Services.Horizon.Api;
using Finbourne.Sdk.Horizon.Client;
using Finbourne.Sdk.Horizon.Extensions;
using Finbourne.Sdk.Services.Horizon.Model;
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
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<IntegrationAlertsApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IntegrationAlertsApi>();
```

---

<a id="acknowledgealert"></a>
## AcknowledgeAlert

> IntegrationAlertResponse AcknowledgeAlert(long alertId, AlertNoteRequest? alertNoteRequest = null)

[EXPERIMENTAL] AcknowledgeAlert: Acknowledge an alert

Marks the alert as seen by the caller. It stays open until its condition clears or it is dismissed, but it is not notified again. The user must be entitled to acknowledge alerts on the instance's integration.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IntegrationAlertsApi>();
var alertId = 789L;  // long
var alertNoteRequest = new AlertNoteRequest?(); // AlertNoteRequest? (optional)
IntegrationAlertResponse result = apiInstance.AcknowledgeAlert(alertId, alertNoteRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **alertId** | **long** | path | **required** | The alert&#39;s identifier, as returned by the list. |
| **alertNoteRequest** | [AlertNoteRequest?](../Model/AlertNoteRequest?.md) | body | optional | An optional note on why. |

### Return type

[IntegrationAlertResponse](../Model/IntegrationAlertResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json`
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The alert does not exist. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AcknowledgeAlertWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<IntegrationAlertResponse> response = apiInstance.AcknowledgeAlertWithHttpInfo(alertId, alertNoteRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="dismissalert"></a>
## DismissAlert

> IntegrationAlertResponse DismissAlert(long alertId, AlertNoteRequest? alertNoteRequest = null)

[EXPERIMENTAL] DismissAlert: Dismiss an alert

Resolves the alert by hand with the reason ManualDismiss. The condition is not re-raised for the same occurrence. The user must be entitled to dismiss alerts on the instance's integration.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IntegrationAlertsApi>();
var alertId = 789L;  // long
var alertNoteRequest = new AlertNoteRequest?(); // AlertNoteRequest? (optional)
IntegrationAlertResponse result = apiInstance.DismissAlert(alertId, alertNoteRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **alertId** | **long** | path | **required** | The alert&#39;s identifier, as returned by the list. |
| **alertNoteRequest** | [AlertNoteRequest?](../Model/AlertNoteRequest?.md) | body | optional | An optional note on why. |

### Return type

[IntegrationAlertResponse](../Model/IntegrationAlertResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json`
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The alert does not exist. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DismissAlertWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<IntegrationAlertResponse> response = apiInstance.DismissAlertWithHttpInfo(alertId, alertNoteRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listalerts"></a>
## ListAlerts

> PagedResourceListOfIntegrationAlertResponse ListAlerts(List<string>? integrationTypes = null, List<string>? ruleTypes = null, List<string>? severities = null, string? instanceId = null, bool? includeSnoozed = null, int? limit = null, string? page = null)

[EXPERIMENTAL] ListAlerts: List open alerts

Returns the open alerts on the instances of every integration the caller may read alerts for, most severe and most recent first, one page at a time. Resolved alerts are not returned.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IntegrationAlertsApi>();
var integrationTypes = new List<string>?(); // List<string>? (optional)
var ruleTypes = new List<string>?(); // List<string>? (optional)
var severities = new List<string>?(); // List<string>? (optional)
var instanceId = "instanceId_example";  // string? (optional)
var includeSnoozed = false;  // bool? (optional)
var limit = 100;  // int? (optional)
var page = "\"\"";  // string? (optional)
PagedResourceListOfIntegrationAlertResponse result = apiInstance.ListAlerts(integrationTypes, ruleTypes, severities, instanceId, includeSnoozed, limit, page);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **integrationTypes** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Only alerts on instances of these integration types. |
| **ruleTypes** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Only alerts raised by these rule types, e.g. MustStartBy. |
| **severities** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Only alerts at these severities, e.g. Critical or High. |
| **instanceId** | **string?** | query | optional | Only alerts on this instance. |
| **includeSnoozed** | **bool?** | query | optional | Also return alerts whose rule on the instance is under a snooze. False when omitted. Default: `false` |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. 100 when omitted, and at most 500. Default: `100` |
| **page** | **string?** | query | optional | The pagination token from the previous response; the filters must be unchanged. Default: `&quot;&quot;` |

### Return type

[PagedResourceListOfIntegrationAlertResponse](../Model/PagedResourceListOfIntegrationAlertResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListAlertsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfIntegrationAlertResponse> response = apiInstance.ListAlertsWithHttpInfo(integrationTypes, ruleTypes, severities, instanceId, includeSnoozed, limit, page);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="snoozealert"></a>
## SnoozeAlert

> IntegrationAlertResponse SnoozeAlert(long alertId, AlertSnoozeRequest alertSnoozeRequest)

[EXPERIMENTAL] SnoozeAlert: Snooze an alert

Silences the alert, and any new alert of the same rule on the same instance, until the given instant, which must be in the future and at most 30 days away. The alert stays open and is hidden from the list unless snoozed alerts are asked for. The user must be entitled to snooze alerts on the instance's integration.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<IntegrationAlertsApi>();
var alertId = 789L;  // long
var alertSnoozeRequest = new AlertSnoozeRequest(); // AlertSnoozeRequest
IntegrationAlertResponse result = apiInstance.SnoozeAlert(alertId, alertSnoozeRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **alertId** | **long** | path | **required** | The alert&#39;s identifier, as returned by the list. |
| **alertSnoozeRequest** | [AlertSnoozeRequest](../Model/AlertSnoozeRequest.md) | body | **required** | When the snooze ends and an optional note on why. |

### Return type

[IntegrationAlertResponse](../Model/IntegrationAlertResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json`
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The alert does not exist. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SnoozeAlertWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<IntegrationAlertResponse> response = apiInstance.SnoozeAlertWithHttpInfo(alertId, alertSnoozeRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

