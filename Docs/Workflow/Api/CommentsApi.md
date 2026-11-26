# Finbourne.Sdk.Workflow.Api.CommentsApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreateTaskComment**](#createtaskcomment) | **POST** `/workflow/api/tasks/{id}/comments` | [EXPERIMENTAL] CreateTaskComment: Add a Comment to a Task |
| [**ListTaskComments**](#listtaskcomments) | **GET** `/workflow/api/tasks/{id}/comments` | [EXPERIMENTAL] ListTaskComments: List the Comments of a Task |

### Example

```csharp
using System.Collections.Generic;
using Finbourne.Sdk.Services.Workflow.Api;
using Finbourne.Sdk.Workflow.Client;
using Finbourne.Sdk.Workflow.Extensions;
using Finbourne.Sdk.Services.Workflow.Model;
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
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<CommentsApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CommentsApi>();
```

---

<a id="createtaskcomment"></a>
## CreateTaskComment

> TaskComment CreateTaskComment(string id, CreateTaskCommentRequest createTaskCommentRequest)

[EXPERIMENTAL] CreateTaskComment: Add a Comment to a Task

Adding a Comment does not change the state of the Task, fire any of its triggers or run any of its             actions. The author of the Comment is the user making the request

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CommentsApi>();
var id = "id_example";  // string
var createTaskCommentRequest = new CreateTaskCommentRequest(); // CreateTaskCommentRequest
TaskComment result = apiInstance.CreateTaskComment(id, createTaskCommentRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **id** | **string** | path | **required** | The Id of the Task to add the Comment to |
| **createTaskCommentRequest** | [CreateTaskCommentRequest](../Model/CreateTaskCommentRequest.md) | body | **required** | The Comment to add |

### Return type

[TaskComment](../Model/TaskComment.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Created |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | Task not found. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CreateTaskCommentWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaskComment> response = apiInstance.CreateTaskCommentWithHttpInfo(id, createTaskCommentRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtaskcomments"></a>
## ListTaskComments

> PagedResourceListOfTaskComment ListTaskComments(string id, DateTimeOffset? asAt = null, string? filter = null, int? limit = null, string? page = null)

[EXPERIMENTAL] ListTaskComments: List the Comments of a Task

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<CommentsApi>();
var id = "id_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var limit = 10;  // int? (optional)
var page = "page_example";  // string? (optional)
PagedResourceListOfTaskComment result = apiInstance.ListTaskComments(id, asAt, filter, limit, page);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **id** | **string** | path | **required** | The Id of the Task that owns the Comments |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Comments and to find the Task that owns them. A Task             that has since been deleted still lists its Comments at an asAt from before it was deleted. Defaults to the             latest version of the Task and of each Comment if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. Read more about filtering results from LUSID here:             https://support.lusid.com/filtering-results-from-lusid. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Default: `10` |
| **page** | **string?** | query | optional | The pagination token to use to continue listing Comments from a previous call to list             Comments. This value is returned from the previous call. If a pagination token is provided the filter and             asAt fields must not have changed since the original request. |

### Return type

[PagedResourceListOfTaskComment](../Model/PagedResourceListOfTaskComment.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `application/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | Task not found. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTaskCommentsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfTaskComment> response = apiInstance.ListTaskCommentsWithHttpInfo(id, asAt, filter, limit, page);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

