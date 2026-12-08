# Finbourne.Sdk.Horizon.Api.TradePublicationFrameworkApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetRunFileContent**](#getrunfilecontent) | **GET** `/horizon/api/trade-publication-framework/instances/{instanceId}/runs/{runId}/files/{fileUuid}/content` | [EXPERIMENTAL] GetRunFileContent: Download a file a run delivered, rebuilt from the run&#39;s retained build rows in the instance&#39;s output format |
| [**GetTpfFileDeliveries**](#gettpffiledeliveries) | **GET** `/horizon/api/trade-publication-framework/instances/{instanceId}/deliveries` | [EXPERIMENTAL] GetTpfFileDeliveries: Search TPF file deliveries for a specific instance |
| [**GetTpfTransactionHistorySearch**](#gettpftransactionhistorysearch) | **POST** `/horizon/api/trade-publication-framework/transactions/search` | [EXPERIMENTAL] GetTpfTransactionHistorySearch: Search TPF transactions across instances |
| [**GetTransactionPayload**](#gettransactionpayload) | **GET** `/horizon/api/trade-publication-framework/instances/{instanceId}/runs/{runId}/transactions/payload` | [EXPERIMENTAL] GetTransactionPayload: Transaction payloads for a run, with pagination support. When transactionId is supplied the single matching payload is returned; otherwise all payloads for the instance/run are returned. |
| [**ListFailedDeliveries**](#listfaileddeliveries) | **GET** `/horizon/api/trade-publication-framework/instances/{instanceId}/failed` | [EXPERIMENTAL] ListFailedDeliveries: List failed deliveries for a given TPF instance, filtered by resolved state, with pagination support. |
| [**ListInstanceRunHistory**](#listinstancerunhistory) | **GET** `/horizon/api/trade-publication-framework/instances/{instanceId}/runs` | [EXPERIMENTAL] ListInstanceRunHistory: List run history for a given TPF instance, with pagination support. |
| [**ListInstancesWithStatus**](#listinstanceswithstatus) | **GET** `/horizon/api/trade-publication-framework/instances` | [EXPERIMENTAL] ListInstancesWithStatus: Lists all instances of the Trade Publication Framework (TPF). |
| [**ListRunFiles**](#listrunfiles) | **GET** `/horizon/api/trade-publication-framework/instances/{instanceId}/runs/{runId}/files` | [EXPERIMENTAL] ListRunFiles: List the file deliveries of a run, one row per file and destination. Each row&#39;s destinations list holds exactly one element; key rows on fileUuid. |
| [**ListRunTransactions**](#listruntransactions) | **GET** `/horizon/api/trade-publication-framework/instances/{instanceId}/runs/{runId}/transactions` | [EXPERIMENTAL] ListRunTransactions: List Transactions in a run. |
| [**ReplayTransactions**](#replaytransactions) | **POST** `/horizon/api/trade-publication-framework/instances/{instanceId}/replay` | [EXPERIMENTAL] ReplayTransactions: Replay one or more transactions through a TPF instance |
| [**ResolveFailedDelivery**](#resolvefaileddelivery) | **PUT** `/horizon/api/trade-publication-framework/instances/{instanceId}/failed/{batchReferenceId}/resolve` | [EXPERIMENTAL] ResolveFailedDelivery: Resolve a failed delivery without resending |
| [**RetryTpfSftpDelivery**](#retrytpfsftpdelivery) | **POST** `/horizon/api/trade-publication-framework/instances/{instanceId}/files/{fileUuid}/retry-sftp` | [EXPERIMENTAL] RetryTpfSftpDelivery: Resend a TPF file to the destination it was delivered to or failed to reach (SFTP or Drive) |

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
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<TradePublicationFrameworkApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
```

---

<a id="getrunfilecontent"></a>
## GetRunFileContent

> System.IO.Stream GetRunFileContent(string instanceId, string runId, string fileUuid)

[EXPERIMENTAL] GetRunFileContent: Download a file a run delivered, rebuilt from the run's retained build rows in the instance's output format

Returns the file exactly as the instance built it, so it can be pushed by hand when Horizon cannot. The content is rebuilt the way a resend rebuilds it, so it is only available while the build rows are retained and the response is 410 once retention has purged them. An encrypted instance's file is returned as plaintext.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var instanceId = "instanceId_example";  // string
var runId = "runId_example";  // string
var fileUuid = "fileUuid_example";  // string
System.IO.Stream result = apiInstance.GetRunFileContent(instanceId, runId, fileUuid);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **instanceId** | **string** | path | **required** | Integration instance ID. |
| **runId** | **string** | path | **required** | Run ID within the instance, or any later attempt of it. |
| **fileUuid** | **string** | path | **required** | File delivery UUID, as returned by the run-files listing. |

### Return type

**System.IO.Stream**

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/csv`, `application/xml`, `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The file as the instance built it, text/csv or application/xml |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The requested TPF instance, run or file does not exist. |  -  |
| **410** | The build rows the file is rebuilt from have been purged by retention. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetRunFileContentWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<System.IO.Stream> response = apiInstance.GetRunFileContentWithHttpInfo(instanceId, runId, fileUuid);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettpffiledeliveries"></a>
## GetTpfFileDeliveries

> PagedResourceListOfTpfFileDeliveryResponse GetTpfFileDeliveries(string instanceId, string? filter = null, List<string>? sortBy = null, int? limit = null, string? page = null)

[EXPERIMENTAL] GetTpfFileDeliveries: Search TPF file deliveries for a specific instance

Retrieve file delivery records for a Trade Publication Framework instance. Returns an aggregated view of file delivery outcomes across all runs. Filterable via a Finbourne Filtering DSL expression and sortable. Supports pagination for large result sets.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var instanceId = "instanceId_example";  // string
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
var limit = 50;  // int? (optional)
var page = "\"\"";  // string? (optional)
PagedResourceListOfTpfFileDeliveryResponse result = apiInstance.GetTpfFileDeliveries(instanceId, filter, sortBy, limit, page);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **instanceId** | **string** | path | **required** | Integration instance ID |
| **filter** | **string?** | query | optional | Filter expression (e.g. \&quot;DestinationStatus eq &#39;Delivered&#39;\&quot;). Filterable properties: runId, referenceId, runStartTime, fileName, generatedAt, rowCount, fileHash, destinationType, destinationPath, destinationName, deliveredAt, destinationStatus, destinationError, attempt |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Sort fields (e.g. \&quot;generatedAt DESC\&quot;). Up to 2 fields allowed |
| **limit** | **int?** | query | optional | Page size for pagination (default 50, max 500) Default: `50` |
| **page** | **string?** | query | optional | Pagination token from previous response Default: `&quot;&quot;` |

### Return type

[PagedResourceListOfTpfFileDeliveryResponse](../Model/PagedResourceListOfTpfFileDeliveryResponse.md)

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
<summary>Using the GetTpfFileDeliveriesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfTpfFileDeliveryResponse> response = apiInstance.GetTpfFileDeliveriesWithHttpInfo(instanceId, filter, sortBy, limit, page);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettpftransactionhistorysearch"></a>
## GetTpfTransactionHistorySearch

> PagedResourceListOfTpfTransactionSearchResponse GetTpfTransactionHistorySearch(TpfTransactionSearchRequest? tpfTransactionSearchRequest = null)

[EXPERIMENTAL] GetTpfTransactionHistorySearch: Search TPF transactions across instances

Matches on transaction ID and/or instrument identifier, optionally narrowed by instance, trade date range, publication status and a Finbourne Filtering expression. Multiple values within transactionIds or instrumentIdentifiers are OR'd; the two filters are AND'd. Instrument identifiers are matched exactly against the stored instrument id; Isin, Figi, Ticker, Cusip, Sedol or ClientInternal values are also resolved against LUSID instruments in the default scope. Transaction IDs that are empty or have leading or trailing whitespace are rejected (400). Filterable properties (via the filter body field): transactionId, instanceName, runStartTime, instrumentName, instrumentType, instrumentId, tradeDate, settlementDate, eventType, skipReason, failureReason, failureStage, fileName, sentAt, portfolioScope, portfolioCode, runId. Publication status is filtered by the status body field, not the filter. Sortable by the same properties. RunStartTime DESC is the default tiebreaker; an internal row id is the final one, so the order is always the same. Supports pagination.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var tpfTransactionSearchRequest = new TpfTransactionSearchRequest?(); // TpfTransactionSearchRequest? (optional)
PagedResourceListOfTpfTransactionSearchResponse result = apiInstance.GetTpfTransactionHistorySearch(tpfTransactionSearchRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **tpfTransactionSearchRequest** | [TpfTransactionSearchRequest?](../Model/TpfTransactionSearchRequest?.md) | body | optional | Search filters, sort order, and pagination options. |

### Return type

[PagedResourceListOfTpfTransactionSearchResponse](../Model/PagedResourceListOfTpfTransactionSearchResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTpfTransactionHistorySearchWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfTpfTransactionSearchResponse> response = apiInstance.GetTpfTransactionHistorySearchWithHttpInfo(tpfTransactionSearchRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettransactionpayload"></a>
## GetTransactionPayload

> PagedResourceListOfTransactionPayload GetTransactionPayload(string instanceId, string runId, string? transactionId = null, string? page = null, int? pageSize = null, string? filter = null, List<string>? sortBy = null, string? portfolioScope = null, string? portfolioCode = null)

[EXPERIMENTAL] GetTransactionPayload: Transaction payloads for a run, with pagination support. When transactionId is supplied the single matching payload is returned; otherwise all payloads for the instance/run are returned.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var instanceId = "instanceId_example";  // string
var runId = "runId_example";  // string
var transactionId = "transactionId_example";  // string? (optional)
var page = "\"\"";  // string? (optional)
var pageSize = 100;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
var portfolioScope = "portfolioScope_example";  // string? (optional)
var portfolioCode = "portfolioCode_example";  // string? (optional)
PagedResourceListOfTransactionPayload result = apiInstance.GetTransactionPayload(instanceId, runId, transactionId, page, pageSize, filter, sortBy, portfolioScope, portfolioCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **instanceId** | **string** | path | **required** | Integration instance ID. |
| **runId** | **string** | path | **required** | Run ID within the instance. |
| **transactionId** | **string?** | query | optional | Return only this transaction&#39;s payload. Applied together with &lt;i&gt;filter&lt;/i&gt;. |
| **page** | **string?** | query | optional | The pagination token from the previous response; &lt;i&gt;filter&lt;/i&gt; and &lt;i&gt;sortBy&lt;/i&gt; must be unchanged. Default: `&quot;&quot;` |
| **pageSize** | **int?** | query | optional | Number of results per page. Default: `100` |
| **filter** | **string?** | query | optional | A Finbourne filter on: transactionId, publicationStatus (Sent, Failed) and the instance&#39;s own output columns, e.g. SIDE eq &#39;B&#39;. Values are compared as text, range operators included, so QTY gt &#39;50&#39; is a text comparison, and null is not accepted. Only output columns named with letters, digits and underscores can be filtered on; the rest can still be sorted. An unknown field is rejected with the fields the run accepts. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Up to two filterable fields, each suffixed \&quot; ASC\&quot; or \&quot; DESC\&quot;. Output columns order nulls, then numbers by value, then the rest as text. Defaults to transactionId ASC. |
| **portfolioScope** | **string?** | query | optional |  |
| **portfolioCode** | **string?** | query | optional |  |

### Return type

[PagedResourceListOfTransactionPayload](../Model/PagedResourceListOfTransactionPayload.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The requested TPF instance or run does not exist. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTransactionPayloadWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfTransactionPayload> response = apiInstance.GetTransactionPayloadWithHttpInfo(instanceId, runId, transactionId, page, pageSize, filter, sortBy, portfolioScope, portfolioCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listfaileddeliveries"></a>
## ListFailedDeliveries

> PagedResourceListOfFailedDeliveryResponse ListFailedDeliveries(string instanceId, bool? resolved = null, string? page = null, int? pageSize = null)

[EXPERIMENTAL] ListFailedDeliveries: List failed deliveries for a given TPF instance, filtered by resolved state, with pagination support.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var instanceId = "instanceId_example";  // string
var resolved = false;  // bool? (optional)
var page = "\"\"";  // string? (optional)
var pageSize = 100;  // int? (optional)
PagedResourceListOfFailedDeliveryResponse result = apiInstance.ListFailedDeliveries(instanceId, resolved, page, pageSize);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **instanceId** | **string** | path | **required** |  |
| **resolved** | **bool?** | query | optional |  Default: `false` |
| **page** | **string?** | query | optional |  Default: `&quot;&quot;` |
| **pageSize** | **int?** | query | optional |  Default: `100` |

### Return type

[PagedResourceListOfFailedDeliveryResponse](../Model/PagedResourceListOfFailedDeliveryResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The requested TPF instance does not exist. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListFailedDeliveriesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfFailedDeliveryResponse> response = apiInstance.ListFailedDeliveriesWithHttpInfo(instanceId, resolved, page, pageSize);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listinstancerunhistory"></a>
## ListInstanceRunHistory

> PagedResourceListOfInstanceRunResponse ListInstanceRunHistory(string instanceId, string? page = null, int? pageSize = null, string? filter = null, List<string>? sortBy = null)

[EXPERIMENTAL] ListInstanceRunHistory: List run history for a given TPF instance, with pagination support.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var instanceId = "instanceId_example";  // string
var page = "\"\"";  // string? (optional)
var pageSize = 100;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
PagedResourceListOfInstanceRunResponse result = apiInstance.ListInstanceRunHistory(instanceId, page, pageSize, filter, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **instanceId** | **string** | path | **required** |  |
| **page** | **string?** | query | optional | The pagination token from the previous response; &lt;i&gt;filter&lt;/i&gt; and &lt;i&gt;sortBy&lt;/i&gt; must be unchanged. Default: `&quot;&quot;` |
| **pageSize** | **int?** | query | optional |  Default: `100` |
| **filter** | **string?** | query | optional | A Finbourne filter on any response field except duration, e.g. startTime gte &#39;2026-04-01T00:00:00Z&#39; and status eq &#39;Auto-retry&#39;. status is the displayed status. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Up to two filterable fields, each suffixed \&quot; ASC\&quot; or \&quot; DESC\&quot;. Defaults to newest first. |

### Return type

[PagedResourceListOfInstanceRunResponse](../Model/PagedResourceListOfInstanceRunResponse.md)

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
<summary>Using the ListInstanceRunHistoryWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfInstanceRunResponse> response = apiInstance.ListInstanceRunHistoryWithHttpInfo(instanceId, page, pageSize, filter, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listinstanceswithstatus"></a>
## ListInstancesWithStatus

> InstancesResponse ListInstancesWithStatus()

[EXPERIMENTAL] ListInstancesWithStatus: Lists all instances of the Trade Publication Framework (TPF).

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
InstancesResponse result = apiInstance.ListInstancesWithStatus();
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters
This endpoint does not need any parameter.

### Return type

[InstancesResponse](../Model/InstancesResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListInstancesWithStatusWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<InstancesResponse> response = apiInstance.ListInstancesWithStatusWithHttpInfo();
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listrunfiles"></a>
## ListRunFiles

> PagedResourceListOfRunFileResponse ListRunFiles(string instanceId, string runId, string? page = null, int? pageSize = null, string? filter = null, List<string>? sortBy = null)

[EXPERIMENTAL] ListRunFiles: List the file deliveries of a run, one row per file and destination. Each row's destinations list holds exactly one element; key rows on fileUuid.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var instanceId = "instanceId_example";  // string
var runId = "runId_example";  // string
var page = "\"\"";  // string? (optional)
var pageSize = 100;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
PagedResourceListOfRunFileResponse result = apiInstance.ListRunFiles(instanceId, runId, page, pageSize, filter, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **instanceId** | **string** | path | **required** | Integration instance ID. |
| **runId** | **string** | path | **required** | Run ID within the instance. |
| **page** | **string?** | query | optional | The pagination token from the previous response; &lt;i&gt;filter&lt;/i&gt; and &lt;i&gt;sortBy&lt;/i&gt; must be unchanged. Default: `&quot;&quot;` |
| **pageSize** | **int?** | query | optional | Number of results per page. Default: `100` |
| **filter** | **string?** | query | optional | A Finbourne filter on: fileName, generatedAt, rowCount, fileHash, encrypted, destinationType, destinationPath, destinationName, status, fileUuid, deliveredAt. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Up to two filterable fields, each suffixed \&quot; ASC\&quot; or \&quot; DESC\&quot;. Defaults to newest first (GeneratedAt DESC, Id DESC). |

### Return type

[PagedResourceListOfRunFileResponse](../Model/PagedResourceListOfRunFileResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The requested TPF instance or run does not exist. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListRunFilesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfRunFileResponse> response = apiInstance.ListRunFilesWithHttpInfo(instanceId, runId, page, pageSize, filter, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listruntransactions"></a>
## ListRunTransactions

> PagedResourceListOfTransactionResponse ListRunTransactions(string instanceId, string runId, string? status = null, string? page = null, int? pageSize = null, string? filter = null, List<string>? sortBy = null)

[EXPERIMENTAL] ListRunTransactions: List Transactions in a run.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var instanceId = "instanceId_example";  // string
var runId = "runId_example";  // string
var status = "status_example";  // string? (optional)
var page = "\"\"";  // string? (optional)
var pageSize = 100;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
PagedResourceListOfTransactionResponse result = apiInstance.ListRunTransactions(instanceId, runId, status, page, pageSize, filter, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **instanceId** | **string** | path | **required** | Integration instance ID. |
| **runId** | **string** | path | **required** | Run ID within the instance. |
| **status** | **string?** | query | optional | Filter by publication status (Sent, Skipped, Failed). This is the publication outcome, not the batched-transaction status. |
| **page** | **string?** | query | optional | The pagination token from the previous response; &lt;i&gt;filter&lt;/i&gt; and &lt;i&gt;sortBy&lt;/i&gt; must be unchanged. Default: `&quot;&quot;` |
| **pageSize** | **int?** | query | optional | Number of results per page. Default: `100` |
| **filter** | **string?** | query | optional | A Finbourne filter on: transactionId, portfolioScope, portfolioCode, instrumentId, instrumentType, instrumentName, tradeDate, settlementDate, status, skipReason, failureReason, outputFileName, sentAt, eventType. The status field here is the batched-transaction status (Complete, Skipped, Failed), not the publication status — use the ?status&#x3D; query parameter for that. eventType is the TPF event type (New, Amended, Cancelled, ..., or Queued for an element not yet built). Comparing a field with null is rejected. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Up to two filterable fields, each suffixed \&quot; ASC\&quot; or \&quot; DESC\&quot;. Defaults to Id ASC. |

### Return type

[PagedResourceListOfTransactionResponse](../Model/PagedResourceListOfTransactionResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The requested TPF instance or run does not exist. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListRunTransactionsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfTransactionResponse> response = apiInstance.ListRunTransactionsWithHttpInfo(instanceId, runId, status, page, pageSize, filter, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="replaytransactions"></a>
## ReplayTransactions

> ReplayTransactionsResponse ReplayTransactions(string instanceId, ReplayTransactionsRequest replayTransactionsRequest)

[EXPERIMENTAL] ReplayTransactions: Replay one or more transactions through a TPF instance

Each item names a transaction within its portfolio. An item with sendAsNew set is published as New even when it is identical to the last row sent; one without it is built as the next normal run would build it. A DryRun returns one outcome per item. A Committed replay queues a run and returns no outcomes. The run skips an item whose latest row is an instrument event or failed at delivery, with the reason the DryRun gives, and sends the rest.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var instanceId = "instanceId_example";  // string
var replayTransactionsRequest = new ReplayTransactionsRequest(); // ReplayTransactionsRequest
ReplayTransactionsResponse result = apiInstance.ReplayTransactions(instanceId, replayTransactionsRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **instanceId** | **string** | path | **required** |  |
| **replayTransactionsRequest** | [ReplayTransactionsRequest](../Model/ReplayTransactionsRequest.md) | body | **required** |  |

### Return type

[ReplayTransactionsResponse](../Model/ReplayTransactionsResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The requested TPF instance does not exist. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ReplayTransactionsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ReplayTransactionsResponse> response = apiInstance.ReplayTransactionsWithHttpInfo(instanceId, replayTransactionsRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="resolvefaileddelivery"></a>
## ResolveFailedDelivery

> ResolveFailedDeliveryResponse ResolveFailedDelivery(string instanceId, string batchReferenceId, ResolveFailedDeliveryRequest resolveFailedDeliveryRequest)

[EXPERIMENTAL] ResolveFailedDelivery: Resolve a failed delivery without resending

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var instanceId = "instanceId_example";  // string
var batchReferenceId = "batchReferenceId_example";  // string
var resolveFailedDeliveryRequest = new ResolveFailedDeliveryRequest(); // ResolveFailedDeliveryRequest
ResolveFailedDeliveryResponse result = apiInstance.ResolveFailedDelivery(instanceId, batchReferenceId, resolveFailedDeliveryRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **instanceId** | **string** | path | **required** |  |
| **batchReferenceId** | **string** | path | **required** |  |
| **resolveFailedDeliveryRequest** | [ResolveFailedDeliveryRequest](../Model/ResolveFailedDeliveryRequest.md) | body | **required** |  |

### Return type

[ResolveFailedDeliveryResponse](../Model/ResolveFailedDeliveryResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | No failed delivery was found for the batch. |  -  |
| **409** | The failed deliveries for the batch have already been resolved. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ResolveFailedDeliveryWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResolveFailedDeliveryResponse> response = apiInstance.ResolveFailedDeliveryWithHttpInfo(instanceId, batchReferenceId, resolveFailedDeliveryRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="retrytpfsftpdelivery"></a>
## RetryTpfSftpDelivery

> TpfRetrySftpResponse RetryTpfSftpDelivery(string instanceId, string fileUuid, bool? confirmDuplicate = null)

[EXPERIMENTAL] RetryTpfSftpDelivery: Resend a TPF file to the destination it was delivered to or failed to reach (SFTP or Drive)

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<TradePublicationFrameworkApi>();
var instanceId = "instanceId_example";  // string
var fileUuid = "fileUuid_example";  // string
var confirmDuplicate = false;  // bool? (optional)
TpfRetrySftpResponse result = apiInstance.RetryTpfSftpDelivery(instanceId, fileUuid, confirmDuplicate);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **instanceId** | **string** | path | **required** | Integration instance ID |
| **fileUuid** | **string** | path | **required** | File delivery UUID to resend, as returned by the run-files and file-deliveries listings |
| **confirmDuplicate** | **bool?** | query | optional | Resend even though the file already reached this destination Default: `false` |

### Return type

[TpfRetrySftpResponse](../Model/TpfRetrySftpResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Resend queued |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | File delivery record not found |  -  |
| **409** | The resend was refused: the errorDetails entry names the reason, such as a duplicate delivery or a disabled instance |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RetryTpfSftpDeliveryWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TpfRetrySftpResponse> response = apiInstance.RetryTpfSftpDeliveryWithHttpInfo(instanceId, fileUuid, confirmDuplicate);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

