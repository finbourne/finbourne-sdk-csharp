# Finbourne.Sdk.Insights.Api.CandelaTracesApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetTraceDiagram**](#gettracediagram) | **GET** `/insights/api/candelatraces/{traceId}/diagram` | [EARLY ACCESS] GetTraceDiagram: Get the diagram representation for a specific trace. |
| [**GetTraceLog**](#gettracelog) | **GET** `/insights/api/candelatraces/{traceId}` | [EARLY ACCESS] GetTraceLog: Get the log for a specific trace. |
| [**ListTraceEventLogs**](#listtraceeventlogs) | **GET** `/insights/api/candelatraces/{traceId}/events` | [EARLY ACCESS] ListTraceEventLogs: Get the trace event logs for a specific trace. |
| [**ListTraceLogs**](#listtracelogs) | **GET** `/insights/api/candelatraces` | [EARLY ACCESS] ListTraceLogs: Get the logs for traces. |

### Example

```csharp
using System.Collections.Generic;
using Finbourne.Sdk.Services.Insights.Api;
using Finbourne.Sdk.Insights.Client;
using Finbourne.Sdk.Insights.Extensions;
using Finbourne.Sdk.Services.Insights.Model;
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
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<CandelaTracesApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CandelaTracesApi>();
```

---

<a id="gettracediagram"></a>
## GetTraceDiagram

> TraceDiagramResponse GetTraceDiagram(string traceId)

[EARLY ACCESS] GetTraceDiagram: Get the diagram representation for a specific trace.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CandelaTracesApi>();
var traceId = "traceId_example";  // string
TraceDiagramResponse result = apiInstance.GetTraceDiagram(traceId);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **traceId** | **string** | path | **required** | The identifier of the trace. |

### Return type

[TraceDiagramResponse](../Model/TraceDiagramResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTraceDiagramWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TraceDiagramResponse> response = apiInstance.GetTraceDiagramWithHttpInfo(traceId);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettracelog"></a>
## GetTraceLog

> TraceLog GetTraceLog(string traceId)

[EARLY ACCESS] GetTraceLog: Get the log for a specific trace.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CandelaTracesApi>();
var traceId = "traceId_example";  // string
TraceLog result = apiInstance.GetTraceLog(traceId);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **traceId** | **string** | path | **required** | The identifier of the request to obtain the log for. |

### Return type

[TraceLog](../Model/TraceLog.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTraceLogWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TraceLog> response = apiInstance.GetTraceLogWithHttpInfo(traceId);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtraceeventlogs"></a>
## ListTraceEventLogs

> ResourceListOfTraceEventLog ListTraceEventLogs(string traceId, string? page = null, string? lookback = null)

[EARLY ACCESS] ListTraceEventLogs: Get the trace event logs for a specific trace.

A page can hold fewer than 10,000 events while more follow; keep following `nextPage` until it is absent. When a page cannot be returned, the response's `name` and HTTP status say what the caller should do: - 400 `InvalidParameterValue`: the page token decodes but is not a valid token for this trace. Reload the trace from its first page. - 400 `InvalidRequestFailure`, with an entry for `page` in `errors`: the page token is not base64, or is longer than 4500 characters. Reload the trace from its first page. - 400 with an entry for `lookback`: the lookback is not a duration from `PT0S` up to 3 years, or was supplied with `page`. - 400 `SearchFailed`: the query timed out. Try again. - 5xx: the query could not be run. Try again. - 404 `LogNotFound`: the trace does not exist, or the caller may not view trace logs.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CandelaTracesApi>();
var traceId = "traceId_example";  // string
var page = "page_example";  // string? (optional)
var lookback = "lookback_example";  // string? (optional)
ResourceListOfTraceEventLog result = apiInstance.ListTraceEventLogs(traceId, page, lookback);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **traceId** | **string** | path | **required** | The identifier of the request to obtain the log for. |
| **page** | **string?** | query | optional | The page token returned as &#x60;nextPage&#x60; or &#x60;previousPage&#x60; by an earlier call for the same trace. |
| **lookback** | **string?** | query | optional | Optional. Widens the search for the trace when its id does not start with the hour it was created in (&#x60;yyyyMMddHH&#x60;), as an ISO 8601 duration of whole units from &#x60;PT0S&#x60; up to 3 years (for example &#x60;PT24H&#x60;, &#x60;P30D&#x60; or &#x60;P3Y&#x60;; a year counts as 365 days and a month as 30 days). Defaults to 24 hours. Such a trace is looked for over the last 180 days and the lookback before them, and a trace created earlier than that is not found, so widen the lookback to see the recent events of a chat resumed long after it started. A trace whose id starts with its hour is looked for from that hour, whatever the lookback. Events are returned from an hour before the trace was created, over at most the last 180 days. Do not supply it with &#x60;page&#x60;: the page token keeps where the first page found the trace. Only applies when trace events are read directly from Trino; otherwise it is accepted and ignored. |

### Return type

[ResourceListOfTraceEventLog](../Model/ResourceListOfTraceEventLog.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTraceEventLogsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfTraceEventLog> response = apiInstance.ListTraceEventLogsWithHttpInfo(traceId, page, lookback);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtracelogs"></a>
## ListTraceLogs

> ResourceListOfTraceLog ListTraceLogs(string? filter = null, string? sortBy = null, int? limit = null, string? page = null)

[EARLY ACCESS] ListTraceLogs: Get the logs for traces.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CandelaTracesApi>();
var filter = "filter_example";  // string? (optional)
var sortBy = "sortBy_example";  // string? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
ResourceListOfTraceLog result = apiInstance.ListTraceLogs(filter, sortBy, limit, page);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **filter** | **string?** | query | optional | Expression to filter the result set. Read more about [filtering results from LUSID](https://support.lusid.com/filtering-results-from-lusid). |
| **sortBy** | **string?** | query | optional | Order the results by these fields. Use the &#39;-&#39; sign to denote descending order e.g. -MyFieldName. Multiple fields can be denoted by a comma e.g. -MyFieldName,AnotherFieldName,-AFurtherFieldName |
| **limit** | **int?** | query | optional | When paginating, only return this number of records. The minimum value is 0 and the maximum is 10000. |
| **page** | **string?** | query | optional | Encoded pagwwwwe string returned from a previous search result that will retrieve the next page of data. When this field is supplied, filter and sortby fields should not be supplied. |

### Return type

[ResourceListOfTraceLog](../Model/ResourceListOfTraceLog.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTraceLogsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfTraceLog> response = apiInstance.ListTraceLogsWithHttpInfo(filter, sortBy, limit, page);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

