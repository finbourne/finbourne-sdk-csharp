# Finbourne.Sdk.Lusid.Api.ComplianceApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CloseComplianceBreachesV3**](#closecompliancebreachesv3) | **POST** `/api/api/compliance/v3/breaches/$close` | [EXPERIMENTAL] CloseComplianceBreachesV3: [EXPERIMENTAL] Close V3 compliance breaches. |
| [**CreateComplianceTemplate**](#createcompliancetemplate) | **POST** `/api/api/compliance/templates/{scope}` | [EARLY ACCESS] CreateComplianceTemplate: Create a Compliance Rule Template |
| [**DeleteComplianceRule**](#deletecompliancerule) | **DELETE** `/api/api/compliance/rules/{scope}/{code}` | [EARLY ACCESS] DeleteComplianceRule: Delete compliance rule. |
| [**DeleteComplianceRuleGroupV3**](#deletecompliancerulegroupv3) | **DELETE** `/api/api/compliance/v3/rulegroups/{scope}/{code}` | [EXPERIMENTAL] DeleteComplianceRuleGroupV3: [EXPERIMENTAL] Delete a V3 compliance rule group. |
| [**DeleteComplianceRuleV3**](#deletecompliancerulev3) | **DELETE** `/api/api/compliance/v3/rules/{scope}/{code}` | [EXPERIMENTAL] DeleteComplianceRuleV3: [EXPERIMENTAL] Delete a V3 compliance rule. |
| [**DeleteComplianceTemplate**](#deletecompliancetemplate) | **DELETE** `/api/api/compliance/templates/{scope}/{code}` | [EARLY ACCESS] DeleteComplianceTemplate: Delete a ComplianceRuleTemplate |
| [**DescribeComplianceRuleV3**](#describecompliancerulev3) | **GET** `/api/api/compliance/v3/rules/{scope}/{code}/$describe` | [EXPERIMENTAL] DescribeComplianceRuleV3: [EXPERIMENTAL] Describe a V3 compliance rule in plain English. |
| [**GetComplianceBreachV3**](#getcompliancebreachv3) | **GET** `/api/api/compliance/v3/breaches/{scope}/{code}` | [EXPERIMENTAL] GetComplianceBreachV3: [EXPERIMENTAL] Get a V3 compliance breach. |
| [**GetComplianceRule**](#getcompliancerule) | **GET** `/api/api/compliance/rules/{scope}/{code}` | [EARLY ACCESS] GetComplianceRule: Get compliance rule. |
| [**GetComplianceRuleBreakdown**](#getcompliancerulebreakdown) | **GET** `/api/api/compliance/runs/breakdown/{runScope}/{runCode}/{ruleScope}/{ruleCode}` | [EARLY ACCESS] GetComplianceRuleBreakdown: Get the position-level breakdown for a single rule of a compliance run. |
| [**GetComplianceRuleGroupV3**](#getcompliancerulegroupv3) | **GET** `/api/api/compliance/v3/rulegroups/{scope}/{code}` | [EXPERIMENTAL] GetComplianceRuleGroupV3: [EXPERIMENTAL] Get a V3 compliance rule group. |
| [**GetComplianceRuleResult**](#getcomplianceruleresult) | **GET** `/api/api/compliance/runs/summary/{runScope}/{runCode}/{ruleScope}/{ruleCode}` | [EARLY ACCESS] GetComplianceRuleResult: Get detailed results for a specific rule within a compliance run. |
| [**GetComplianceRuleV3**](#getcompliancerulev3) | **GET** `/api/api/compliance/v3/rules/{scope}/{code}` | [EXPERIMENTAL] GetComplianceRuleV3: [EXPERIMENTAL] Get a V3 compliance rule. |
| [**GetComplianceRunV3**](#getcompliancerunv3) | **GET** `/api/api/compliance/v3/runs/{scope}/{code}` | [EXPERIMENTAL] GetComplianceRunV3: [EXPERIMENTAL] Get a saved V3 compliance run. |
| [**GetComplianceRunV3RuleBreakdown**](#getcompliancerunv3rulebreakdown) | **GET** `/api/api/compliance/v3/runs/{runScope}/{runCode}/portfolioresults/{portfolioScope}/{portfolioCode}/rules/{ruleScope}/{ruleCode}/breakdown` | [EXPERIMENTAL] GetComplianceRunV3RuleBreakdown: [EXPERIMENTAL] Get the breakdown of a V3 compliance rule for a portfolio in a run. |
| [**GetComplianceTemplate**](#getcompliancetemplate) | **GET** `/api/api/compliance/templates/{scope}/{code}` | [EARLY ACCESS] GetComplianceTemplate: Get the requested compliance template. |
| [**GetComplianceV3PortfolioAssignment**](#getcompliancev3portfolioassignment) | **GET** `/api/api/compliance/v3/portfolioassignments/{portfolioScope}/{portfolioCode}` | [EXPERIMENTAL] GetComplianceV3PortfolioAssignment: [EXPERIMENTAL] Get the V3 compliance rules attached to a portfolio. |
| [**GetDecoratedComplianceRunSummary**](#getdecoratedcompliancerunsummary) | **GET** `/api/api/compliance/runs/summary/{scope}/{code}/$decorate` | [EARLY ACCESS] GetDecoratedComplianceRunSummary: Get decorated summary results for a specific compliance run. |
| [**GetFilteredDecoratedComplianceRunSummary**](#getfiltereddecoratedcompliancerunsummary) | **POST** `/api/api/compliance/runs/summary/$decorate` | [EARLY ACCESS] GetFilteredDecoratedComplianceRunSummary: Get decorated summary results for a specific compliance run, optionally restricted to a set of portfolios or portfolio groups. |
| [**GetLatestComplianceRunV3PortfolioResult**](#getlatestcompliancerunv3portfolioresult) | **GET** `/api/api/compliance/v3/runs/portfolioresults/{portfolioScope}/{portfolioCode}/$latest` | [EXPERIMENTAL] GetLatestComplianceRunV3PortfolioResult: [EXPERIMENTAL] Get the latest Standard pre-trade V3 compliance result for a portfolio. |
| [**ListComplianceBreachesV3**](#listcompliancebreachesv3) | **GET** `/api/api/compliance/v3/breaches` | [EXPERIMENTAL] ListComplianceBreachesV3: [EXPERIMENTAL] List V3 compliance breaches. |
| [**ListComplianceRules**](#listcompliancerules) | **GET** `/api/api/compliance/rules` | [EARLY ACCESS] ListComplianceRules: List compliance rules. |
| [**ListComplianceRulesV3**](#listcompliancerulesv3) | **GET** `/api/api/compliance/v3/rules` | [EXPERIMENTAL] ListComplianceRulesV3: [EXPERIMENTAL] List V3 compliance rules. |
| [**ListComplianceRunV3PortfolioResults**](#listcompliancerunv3portfolioresults) | **GET** `/api/api/compliance/v3/runs/portfolioresults` | [EXPERIMENTAL] ListComplianceRunV3PortfolioResults: [EXPERIMENTAL] List saved V3 compliance run portfolio results. |
| [**ListComplianceRuns**](#listcomplianceruns) | **GET** `/api/api/compliance/runs` | [EARLY ACCESS] ListComplianceRuns: List historical compliance run identifiers. |
| [**ListComplianceRunsV3**](#listcompliancerunsv3) | **GET** `/api/api/compliance/v3/runs` | [EXPERIMENTAL] ListComplianceRunsV3: [EXPERIMENTAL] List saved V3 compliance runs. |
| [**ListComplianceTemplates**](#listcompliancetemplates) | **GET** `/api/api/compliance/templates` | [EARLY ACCESS] ListComplianceTemplates: List compliance templates. |
| [**ListOrderBreachHistory**](#listorderbreachhistory) | **GET** `/api/api/compliance/runs/breaches` | [EARLY ACCESS] ListOrderBreachHistory: List Historical Order Breaches. |
| [**MarkComplianceRunV3Incomplete**](#markcompliancerunv3incomplete) | **POST** `/api/api/compliance/v3/runs/{scope}/{code}/$markincomplete` | [EXPERIMENTAL] MarkComplianceRunV3Incomplete: [EXPERIMENTAL] Mark a stalled V3 compliance run Incomplete. |
| [**ResolveComplianceV3PortfolioRules**](#resolvecompliancev3portfoliorules) | **GET** `/api/api/compliance/v3/portfolioassignments/{portfolioScope}/{portfolioCode}/$resolve` | [EXPERIMENTAL] ResolveComplianceV3PortfolioRules: [EXPERIMENTAL] Resolve the V3 compliance rules that apply to a portfolio. |
| [**RunCompliance**](#runcompliance) | **POST** `/api/api/compliance/runs` | [EARLY ACCESS] RunCompliance: Run a compliance check. |
| [**RunCompliancePreview**](#runcompliancepreview) | **POST** `/api/api/compliance/preview/runs` | [EARLY ACCESS] RunCompliancePreview: Run a compliance check. |
| [**RunComplianceV3Standard**](#runcompliancev3standard) | **POST** `/api/api/compliance/v3/runs/$standard` | [EXPERIMENTAL] RunComplianceV3Standard: [EXPERIMENTAL] Start a Standard run of one or more individual portfolios against the V3 compliance rules  attached to each. |
| [**RunComplianceV3Test**](#runcompliancev3test) | **POST** `/api/api/compliance/v3/runs/$test` | [EXPERIMENTAL] RunComplianceV3Test: [EXPERIMENTAL] Start a Test run of V3 compliance rules against one or more individual portfolios. |
| [**SetComplianceV3PortfolioAssignment**](#setcompliancev3portfolioassignment) | **PUT** `/api/api/compliance/v3/portfolioassignments/{portfolioScope}/{portfolioCode}` | [EXPERIMENTAL] SetComplianceV3PortfolioAssignment: [EXPERIMENTAL] Set the V3 compliance rules attached to a portfolio. |
| [**UpdateComplianceTemplate**](#updatecompliancetemplate) | **PUT** `/api/api/compliance/templates/{scope}/{code}` | [EARLY ACCESS] UpdateComplianceTemplate: Update a ComplianceRuleTemplate |
| [**UpsertComplianceRule**](#upsertcompliancerule) | **POST** `/api/api/compliance/rules` | [EARLY ACCESS] UpsertComplianceRule: Upsert a compliance rule. |
| [**UpsertComplianceRuleGroupV3**](#upsertcompliancerulegroupv3) | **POST** `/api/api/compliance/v3/rulegroups` | [EXPERIMENTAL] UpsertComplianceRuleGroupV3: [EXPERIMENTAL] Upsert a V3 compliance rule group. |
| [**UpsertComplianceRuleV3**](#upsertcompliancerulev3) | **POST** `/api/api/compliance/v3/rules` | [EXPERIMENTAL] UpsertComplianceRuleV3: [EXPERIMENTAL] Upsert a V3 compliance rule. |
| [**UpsertComplianceRunSummary**](#upsertcompliancerunsummary) | **POST** `/api/api/compliance/runs/summary` | [EARLY ACCESS] UpsertComplianceRunSummary: Upsert a compliance run summary. |
| [**ValidateComplianceRuleV3**](#validatecompliancerulev3) | **POST** `/api/api/compliance/v3/rules/$validate` | [EXPERIMENTAL] ValidateComplianceRuleV3: [EXPERIMENTAL] Validate a V3 compliance rule definition. |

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
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<ComplianceApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
```

---

<a id="closecompliancebreachesv3"></a>
## CloseComplianceBreachesV3

> CloseComplianceBreachesV3Response CloseComplianceBreachesV3(CloseComplianceBreachesV3Request closeComplianceBreachesV3Request)

[EXPERIMENTAL] CloseComplianceBreachesV3: [EXPERIMENTAL] Close V3 compliance breaches.

Use this endpoint to close up to 500 post-trade compliance breaches, whatever their status, with an optional  reason recorded on each. A breach that is already closed is returned as it is, with its original reason. A  breach that cannot be closed is reported in the response and does not stop the others.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var closeComplianceBreachesV3Request = new CloseComplianceBreachesV3Request(); // CloseComplianceBreachesV3Request
CloseComplianceBreachesV3Response result = apiInstance.CloseComplianceBreachesV3(closeComplianceBreachesV3Request);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **closeComplianceBreachesV3Request** | [CloseComplianceBreachesV3Request](../Model/CloseComplianceBreachesV3Request.md) | body | **required** | The breaches to close. |

### Return type

[CloseComplianceBreachesV3Response](../Model/CloseComplianceBreachesV3Response.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The breaches closed, and those that could not be. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CloseComplianceBreachesV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CloseComplianceBreachesV3Response> response = apiInstance.CloseComplianceBreachesV3WithHttpInfo(closeComplianceBreachesV3Request);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="createcompliancetemplate"></a>
## CreateComplianceTemplate

> ComplianceRuleTemplate CreateComplianceTemplate(string scope, CreateComplianceTemplateRequest createComplianceTemplateRequest)

[EARLY ACCESS] CreateComplianceTemplate: Create a Compliance Rule Template

Use this endpoint to create a compliance template.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var createComplianceTemplateRequest = new CreateComplianceTemplateRequest(); // CreateComplianceTemplateRequest
ComplianceRuleTemplate result = apiInstance.CreateComplianceTemplate(scope, createComplianceTemplateRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Compliance Rule Template. |
| **createComplianceTemplateRequest** | [CreateComplianceTemplateRequest](../Model/CreateComplianceTemplateRequest.md) | body | **required** | Request to create a compliance rule template. |

### Return type

[ComplianceRuleTemplate](../Model/ComplianceRuleTemplate.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | The newly created compliance rule template |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CreateComplianceTemplateWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleTemplate> response = apiInstance.CreateComplianceTemplateWithHttpInfo(scope, createComplianceTemplateRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletecompliancerule"></a>
## DeleteComplianceRule

> DeletedEntityResponse DeleteComplianceRule(string scope, string code)

[EARLY ACCESS] DeleteComplianceRule: Delete compliance rule.

Use this endpoint to delete a compliance rule. The rule will be recoverable for asat times earlier than the  delete time, but will otherwise appear to have never existed.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
DeletedEntityResponse result = apiInstance.DeleteComplianceRule(scope, code);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The compliance rule&#39;s scope. |
| **code** | **string** | path | **required** | The compliance rule&#39;s code. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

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
<summary>Using the DeleteComplianceRuleWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteComplianceRuleWithHttpInfo(scope, code);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletecompliancerulegroupv3"></a>
## DeleteComplianceRuleGroupV3

> DeletedEntityResponse DeleteComplianceRuleGroupV3(string scope, string code)

[EXPERIMENTAL] DeleteComplianceRuleGroupV3: [EXPERIMENTAL] Delete a V3 compliance rule group.

Use this endpoint to delete a V3 compliance rule group.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
DeletedEntityResponse result = apiInstance.DeleteComplianceRuleGroupV3(scope, code);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The rule group&#39;s scope. |
| **code** | **string** | path | **required** | The rule group&#39;s code. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The response from deleting a V3 compliance rule group. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteComplianceRuleGroupV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteComplianceRuleGroupV3WithHttpInfo(scope, code);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletecompliancerulev3"></a>
## DeleteComplianceRuleV3

> DeletedEntityResponse DeleteComplianceRuleV3(string scope, string code)

[EXPERIMENTAL] DeleteComplianceRuleV3: [EXPERIMENTAL] Delete a V3 compliance rule.

Use this endpoint to delete a V3 compliance rule.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
DeletedEntityResponse result = apiInstance.DeleteComplianceRuleV3(scope, code);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The compliance rule&#39;s scope. |
| **code** | **string** | path | **required** | The compliance rule&#39;s code. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The response from deleting a V3 compliance rule. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteComplianceRuleV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteComplianceRuleV3WithHttpInfo(scope, code);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletecompliancetemplate"></a>
## DeleteComplianceTemplate

> DeletedEntityResponse DeleteComplianceTemplate(string scope, string code)

[EARLY ACCESS] DeleteComplianceTemplate: Delete a ComplianceRuleTemplate

Delete the compliance rule template uniquely defined by the scope and code.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
DeletedEntityResponse result = apiInstance.DeleteComplianceTemplate(scope, code);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the template to be deleted. |
| **code** | **string** | path | **required** | The code of the template to be deleted. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The response from deleting a compliance rule template. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteComplianceTemplateWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteComplianceTemplateWithHttpInfo(scope, code);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="describecompliancerulev3"></a>
## DescribeComplianceRuleV3

> ComplianceRuleV3DescribeResponse DescribeComplianceRuleV3(string scope, string code, DateTimeOffset? asAt = null)

[EXPERIMENTAL] DescribeComplianceRuleV3: [EXPERIMENTAL] Describe a V3 compliance rule in plain English.

Use this endpoint to retrieve a plain-English description of a V3 compliance rule as a single  sentence. The sentence is empty for a rule the generator cannot fully express.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ComplianceRuleV3DescribeResponse result = apiInstance.DescribeComplianceRuleV3(scope, code, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The compliance rule&#39;s scope. |
| **code** | **string** | path | **required** | The compliance rule&#39;s code. |
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to retrieve the rule. Default: latest. |

### Return type

[ComplianceRuleV3DescribeResponse](../Model/ComplianceRuleV3DescribeResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The plain-English description of the V3 compliance rule. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DescribeComplianceRuleV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleV3DescribeResponse> response = apiInstance.DescribeComplianceRuleV3WithHttpInfo(scope, code, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcompliancebreachv3"></a>
## GetComplianceBreachV3

> ComplianceBreachV3Response GetComplianceBreachV3(string scope, string code, DateTimeOffset? asAt = null, List<string>? propertyKeys = null)

[EXPERIMENTAL] GetComplianceBreachV3: [EXPERIMENTAL] Get a V3 compliance breach.

Use this endpoint to retrieve a single post-trade compliance breach, with every run that has seen it.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
ComplianceBreachV3Response result = apiInstance.GetComplianceBreachV3(scope, code, asAt, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The breach&#39;s scope. |
| **code** | **string** | path | **required** | The breach&#39;s code. |
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to retrieve the breach. Default: latest. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Optional. A list of property keys from the &#39;ComplianceBreachV3&#39; domain to decorate              onto the breach, in the format {domain}/{scope}/{code}. |

### Return type

[ComplianceBreachV3Response](../Model/ComplianceBreachV3Response.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested V3 compliance breach. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetComplianceBreachV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceBreachV3Response> response = apiInstance.GetComplianceBreachV3WithHttpInfo(scope, code, asAt, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcompliancerule"></a>
## GetComplianceRule

> ComplianceRuleResponse GetComplianceRule(string scope, string code, DateTimeOffset? asAt = null, List<string>? propertyKeys = null)

[EARLY ACCESS] GetComplianceRule: Get compliance rule.

Use this endpoint to retrieve a single compliance rule.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
ComplianceRuleResponse result = apiInstance.GetComplianceRule(scope, code, asAt, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The compliance rule&#39;s scope. |
| **code** | **string** | path | **required** | The compliance rule&#39;s code. |
| **asAt** | **DateTimeOffset?** | query | optional | Optional. Asat time for query. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Compliance&#39; domain to decorate onto the rule.              These must take the format {domain}/{scope}/{code}, for example &#39;Compliance/live/UCITS&#39;. |

### Return type

[ComplianceRuleResponse](../Model/ComplianceRuleResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested compliance rule. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetComplianceRuleWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleResponse> response = apiInstance.GetComplianceRuleWithHttpInfo(scope, code, asAt, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcompliancerulebreakdown"></a>
## GetComplianceRuleBreakdown

> ComplianceRuleResultV2WithContributions GetComplianceRuleBreakdown(string runScope, string runCode, string ruleScope, string ruleCode)

[EARLY ACCESS] GetComplianceRuleBreakdown: Get the position-level breakdown for a single rule of a compliance run.

Specify a run scope and code from a previously run compliance check, and the scope and code of a rule within that run, to get the per-position contributions behind that rule's breakdown groups.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var runScope = "runScope_example";  // string
var runCode = "runCode_example";  // string
var ruleScope = "ruleScope_example";  // string
var ruleCode = "ruleCode_example";  // string
ComplianceRuleResultV2WithContributions result = apiInstance.GetComplianceRuleBreakdown(runScope, runCode, ruleScope, ruleCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **runScope** | **string** | path | **required** | Required: Run Scope. |
| **runCode** | **string** | path | **required** | Required: Run Code. |
| **ruleScope** | **string** | path | **required** | Required: Rule Scope. |
| **ruleCode** | **string** | path | **required** | Required: Rule Code. |

### Return type

[ComplianceRuleResultV2WithContributions](../Model/ComplianceRuleResultV2WithContributions.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The position-level breakdown for the requested rule of a compliance run. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetComplianceRuleBreakdownWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleResultV2WithContributions> response = apiInstance.GetComplianceRuleBreakdownWithHttpInfo(runScope, runCode, ruleScope, ruleCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcompliancerulegroupv3"></a>
## GetComplianceRuleGroupV3

> ComplianceRuleGroupV3Response GetComplianceRuleGroupV3(string scope, string code, DateTimeOffset? asAt = null)

[EXPERIMENTAL] GetComplianceRuleGroupV3: [EXPERIMENTAL] Get a V3 compliance rule group.

Use this endpoint to retrieve a single V3 compliance rule group.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ComplianceRuleGroupV3Response result = apiInstance.GetComplianceRuleGroupV3(scope, code, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The rule group&#39;s scope. |
| **code** | **string** | path | **required** | The rule group&#39;s code. |
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to retrieve the rule group. Default: latest. |

### Return type

[ComplianceRuleGroupV3Response](../Model/ComplianceRuleGroupV3Response.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested V3 compliance rule group. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetComplianceRuleGroupV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleGroupV3Response> response = apiInstance.GetComplianceRuleGroupV3WithHttpInfo(scope, code, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcomplianceruleresult"></a>
## GetComplianceRuleResult

> ComplianceRuleResultV2 GetComplianceRuleResult(string runScope, string runCode, string ruleScope, string ruleCode)

[EARLY ACCESS] GetComplianceRuleResult: Get detailed results for a specific rule within a compliance run.

Specify a run scope and code from a previously run compliance check, and the scope and code of a rule within that run, to get detailed results for that rule.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var runScope = "runScope_example";  // string
var runCode = "runCode_example";  // string
var ruleScope = "ruleScope_example";  // string
var ruleCode = "ruleCode_example";  // string
ComplianceRuleResultV2 result = apiInstance.GetComplianceRuleResult(runScope, runCode, ruleScope, ruleCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **runScope** | **string** | path | **required** | Required: Run Scope. |
| **runCode** | **string** | path | **required** | Required: Run Code. |
| **ruleScope** | **string** | path | **required** | Required: Rule Scope. |
| **ruleCode** | **string** | path | **required** | Required: Rule Code. |

### Return type

[ComplianceRuleResultV2](../Model/ComplianceRuleResultV2.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested compliance run summary details for a specific rule. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetComplianceRuleResultWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleResultV2> response = apiInstance.GetComplianceRuleResultWithHttpInfo(runScope, runCode, ruleScope, ruleCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcompliancerulev3"></a>
## GetComplianceRuleV3

> ComplianceRuleV3Response GetComplianceRuleV3(string scope, string code, DateTimeOffset? asAt = null)

[EXPERIMENTAL] GetComplianceRuleV3: [EXPERIMENTAL] Get a V3 compliance rule.

Use this endpoint to retrieve a single V3 compliance rule.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ComplianceRuleV3Response result = apiInstance.GetComplianceRuleV3(scope, code, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The compliance rule&#39;s scope. |
| **code** | **string** | path | **required** | The compliance rule&#39;s code. |
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to retrieve the rule. Default: latest. |

### Return type

[ComplianceRuleV3Response](../Model/ComplianceRuleV3Response.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested V3 compliance rule. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetComplianceRuleV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleV3Response> response = apiInstance.GetComplianceRuleV3WithHttpInfo(scope, code, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcompliancerunv3"></a>
## GetComplianceRunV3

> ComplianceRunV3Info GetComplianceRunV3(string scope, string code, DateTimeOffset? asAt = null)

[EXPERIMENTAL] GetComplianceRunV3: [EXPERIMENTAL] Get a saved V3 compliance run.

Use this endpoint to retrieve a saved V3 compliance run. A Running run returns the portfolio outcomes saved so  far. Only the portfolios, and their outcomes, that the caller is entitled to read are returned. List the run's  portfolio results with ListComplianceRunV3PortfolioResults, filtering on its RunId.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ComplianceRunV3Info result = apiInstance.GetComplianceRunV3(scope, code, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The run&#39;s scope. |
| **code** | **string** | path | **required** | The run&#39;s code. |
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to retrieve the run. Default: latest. |

### Return type

[ComplianceRunV3Info](../Model/ComplianceRunV3Info.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The saved V3 compliance run. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetComplianceRunV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRunV3Info> response = apiInstance.GetComplianceRunV3WithHttpInfo(scope, code, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcompliancerunv3rulebreakdown"></a>
## GetComplianceRunV3RuleBreakdown

> ComplianceRunV3RuleBreakdown GetComplianceRunV3RuleBreakdown(string runScope, string runCode, string portfolioScope, string portfolioCode, string ruleScope, string ruleCode, string? groupKey = null, bool? includeExcluded = null)

[EXPERIMENTAL] GetComplianceRunV3RuleBreakdown: [EXPERIMENTAL] Get the breakdown of a V3 compliance rule for a portfolio in a run.

Use this endpoint to see what one rule did for one portfolio in a run: each group with its value, its limits and  the items in it, what each item contributed, and each item the rule left out and why. Every group and item has a  plain-English sentence explaining it. Supply groupKey to see one group only, and includeExcluded=false to leave  out the excluded items. A run saved before breakdowns were recorded, or a portfolio that errored, has no  breakdown. The caller must be entitled to read the portfolio, its result, the rule and the properties the rule read.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var runScope = "runScope_example";  // string
var runCode = "runCode_example";  // string
var portfolioScope = "portfolioScope_example";  // string
var portfolioCode = "portfolioCode_example";  // string
var ruleScope = "ruleScope_example";  // string
var ruleCode = "ruleCode_example";  // string
var groupKey = "groupKey_example";  // string? (optional)
var includeExcluded = true;  // bool? (optional)
ComplianceRunV3RuleBreakdown result = apiInstance.GetComplianceRunV3RuleBreakdown(runScope, runCode, portfolioScope, portfolioCode, ruleScope, ruleCode, groupKey, includeExcluded);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **runScope** | **string** | path | **required** | The run&#39;s scope. |
| **runCode** | **string** | path | **required** | The run&#39;s code. |
| **portfolioScope** | **string** | path | **required** | The portfolio&#39;s scope. |
| **portfolioCode** | **string** | path | **required** | The portfolio&#39;s code. |
| **ruleScope** | **string** | path | **required** | The rule&#39;s scope. |
| **ruleCode** | **string** | path | **required** | The rule&#39;s code. |
| **groupKey** | **string?** | query | optional | Optional. Only this group, as the portfolio result&#39;s groupKey names it. Excluded items are then left out. |
| **includeExcluded** | **bool?** | query | optional | Optional. Whether to include the items the rule left out. Default: true. |

### Return type

[ComplianceRunV3RuleBreakdown](../Model/ComplianceRunV3RuleBreakdown.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The breakdown of the rule for the portfolio in the run. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetComplianceRunV3RuleBreakdownWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRunV3RuleBreakdown> response = apiInstance.GetComplianceRunV3RuleBreakdownWithHttpInfo(runScope, runCode, portfolioScope, portfolioCode, ruleScope, ruleCode, groupKey, includeExcluded);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcompliancetemplate"></a>
## GetComplianceTemplate

> ComplianceTemplate GetComplianceTemplate(string scope, string code, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetComplianceTemplate: Get the requested compliance template.

Use this endpoint to fetch a specific compliance template.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ComplianceTemplate result = apiInstance.GetComplianceTemplate(scope, code, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | Scope of TemplateID |
| **code** | **string** | path | **required** | Code of TemplateID |
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The time at which to get results from. Default : latest |

### Return type

[ComplianceTemplate](../Model/ComplianceTemplate.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested compliance template. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetComplianceTemplateWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceTemplate> response = apiInstance.GetComplianceTemplateWithHttpInfo(scope, code, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getcompliancev3portfolioassignment"></a>
## GetComplianceV3PortfolioAssignment

> ComplianceV3PortfolioAssignmentResponse GetComplianceV3PortfolioAssignment(string portfolioScope, string portfolioCode, DateTimeOffset? asAt = null)

[EXPERIMENTAL] GetComplianceV3PortfolioAssignment: [EXPERIMENTAL] Get the V3 compliance rules attached to a portfolio.

Use this endpoint to retrieve the ids of the V3 compliance rules attached to a portfolio. The caller must be  entitled to read the portfolio.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var portfolioScope = "portfolioScope_example";  // string
var portfolioCode = "portfolioCode_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ComplianceV3PortfolioAssignmentResponse result = apiInstance.GetComplianceV3PortfolioAssignment(portfolioScope, portfolioCode, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **portfolioScope** | **string** | path | **required** | The portfolio&#39;s scope. |
| **portfolioCode** | **string** | path | **required** | The portfolio&#39;s code. |
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to retrieve the attached rules. Default: latest. |

### Return type

[ComplianceV3PortfolioAssignmentResponse](../Model/ComplianceV3PortfolioAssignmentResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The V3 compliance rules attached to the portfolio. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetComplianceV3PortfolioAssignmentWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceV3PortfolioAssignmentResponse> response = apiInstance.GetComplianceV3PortfolioAssignmentWithHttpInfo(portfolioScope, portfolioCode, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getdecoratedcompliancerunsummary"></a>
## GetDecoratedComplianceRunSummary

> DecoratedComplianceRunSummary GetDecoratedComplianceRunSummary(string scope, string code, List<string>? propertyKeys = null)

[EARLY ACCESS] GetDecoratedComplianceRunSummary: Get decorated summary results for a specific compliance run.

Specify a run scope and code from a previously run compliance check to get an overview of result details.  portfolioResultsAvailable says whether the run recorded per-portfolio results; to get them, use  GetFilteredDecoratedComplianceRunSummary with includePortfolioResults.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var propertyKeys = new List<string>?(); // List<string>? (optional)
DecoratedComplianceRunSummary result = apiInstance.GetDecoratedComplianceRunSummary(scope, code, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | Required: Run Scope. |
| **code** | **string** | path | **required** | Required: Run Code. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Compliance&#39; domain to decorate onto each rule result.              These must take the format {domain}/{scope}/{code}, for example &#39;Compliance/live/UCITS&#39;. |

### Return type

[DecoratedComplianceRunSummary](../Model/DecoratedComplianceRunSummary.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested compliance run details. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetDecoratedComplianceRunSummaryWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DecoratedComplianceRunSummary> response = apiInstance.GetDecoratedComplianceRunSummaryWithHttpInfo(scope, code, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getfiltereddecoratedcompliancerunsummary"></a>
## GetFilteredDecoratedComplianceRunSummary

> DecoratedComplianceRunSummary GetFilteredDecoratedComplianceRunSummary(DecoratedComplianceRunSummaryRequest? decoratedComplianceRunSummaryRequest = null)

[EARLY ACCESS] GetFilteredDecoratedComplianceRunSummary: Get decorated summary results for a specific compliance run, optionally restricted to a set of portfolios or portfolio groups.

Specify a run scope and code from a previously run compliance check to get an overview of result details.  Supply an optional list of portfolios and/or portfolio groups to return only the rule results for them;  portfolio groups are expanded to their member portfolios (including nested groups). An empty or omitted list  returns the full, unfiltered summary.  For a run that records per-portfolio results (portfolioResultsAvailable is true), a rule is kept when it was  assigned to or measured on a filtered portfolio, whatever its status. For an earlier run, a rule is kept when a  filtered portfolio is among its affected portfolios.  Set includePortfolioResults to return each rule's status for every portfolio it was assigned to in  portfolioResults, limited to the filtered portfolios when the request filters. It is left out otherwise, as it  grows with the number of rules and portfolios.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var decoratedComplianceRunSummaryRequest = new DecoratedComplianceRunSummaryRequest?(); // DecoratedComplianceRunSummaryRequest? (optional)
DecoratedComplianceRunSummary result = apiInstance.GetFilteredDecoratedComplianceRunSummary(decoratedComplianceRunSummaryRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **decoratedComplianceRunSummaryRequest** | [DecoratedComplianceRunSummaryRequest?](../Model/DecoratedComplianceRunSummaryRequest?.md) | body | optional | The run to summarise, the optional portfolio/portfolio-group filter, and the property keys to decorate. |

### Return type

[DecoratedComplianceRunSummary](../Model/DecoratedComplianceRunSummary.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested compliance run details. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetFilteredDecoratedComplianceRunSummaryWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DecoratedComplianceRunSummary> response = apiInstance.GetFilteredDecoratedComplianceRunSummaryWithHttpInfo(decoratedComplianceRunSummaryRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getlatestcompliancerunv3portfolioresult"></a>
## GetLatestComplianceRunV3PortfolioResult

> ComplianceRunV3PortfolioResultInfo GetLatestComplianceRunV3PortfolioResult(string portfolioScope, string portfolioCode, DateTimeOffset? asAt = null, DateTimeOffset? instigatedFrom = null, DateTimeOffset? instigatedTo = null)

[EXPERIMENTAL] GetLatestComplianceRunV3PortfolioResult: [EXPERIMENTAL] Get the latest Standard pre-trade V3 compliance result for a portfolio.

Use this endpoint to retrieve a portfolio's most recently instigated saved result of a Standard pre-trade run.  Test and post-trade runs are ignored. Supply instigatedFrom and instigatedTo to bound when the run was started.  The caller must be entitled to read both the portfolio and its results.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var portfolioScope = "portfolioScope_example";  // string
var portfolioCode = "portfolioCode_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var instigatedFrom = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var instigatedTo = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ComplianceRunV3PortfolioResultInfo result = apiInstance.GetLatestComplianceRunV3PortfolioResult(portfolioScope, portfolioCode, asAt, instigatedFrom, instigatedTo);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **portfolioScope** | **string** | path | **required** | The portfolio&#39;s scope. |
| **portfolioCode** | **string** | path | **required** | The portfolio&#39;s code. |
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to retrieve the result. Default: latest. |
| **instigatedFrom** | **DateTimeOffset?** | query | optional | Optional. Only consider runs started at or after this datetime. |
| **instigatedTo** | **DateTimeOffset?** | query | optional | Optional. Only consider runs started at or before this datetime. |

### Return type

[ComplianceRunV3PortfolioResultInfo](../Model/ComplianceRunV3PortfolioResultInfo.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The portfolio&#39;s latest Standard pre-trade V3 compliance result. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetLatestComplianceRunV3PortfolioResultWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRunV3PortfolioResultInfo> response = apiInstance.GetLatestComplianceRunV3PortfolioResultWithHttpInfo(portfolioScope, portfolioCode, asAt, instigatedFrom, instigatedTo);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listcompliancebreachesv3"></a>
## ListComplianceBreachesV3

> PagedResourceListOfComplianceBreachV3Response ListComplianceBreachesV3(DateTimeOffset? asAt = null, bool? includeClosed = null, DateTimeOffset? fromEffectiveAt = null, DateTimeOffset? toEffectiveAt = null, string? page = null, List<string>? sortBy = null, int? limit = null, string? filter = null, List<string>? propertyKeys = null)

[EXPERIMENTAL] ListComplianceBreachesV3: [EXPERIMENTAL] List V3 compliance breaches.

Use this endpoint to list the post-trade compliance breaches in the client's scopes, with every run that has  seen each one. Closed breaches are left out unless includeClosed is true. Supports pagination.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var includeClosed = false;  // bool? (optional)
var fromEffectiveAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var toEffectiveAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
PagedResourceListOfComplianceBreachV3Response result = apiInstance.ListComplianceBreachesV3(asAt, includeClosed, fromEffectiveAt, toEffectiveAt, page, sortBy, limit, filter, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to list the breaches. Default: latest. |
| **includeClosed** | **bool?** | query | optional | Optional. Whether to include closed breaches. Default: false. Default: `false` |
| **fromEffectiveAt** | **DateTimeOffset?** | query | optional | Optional. Only breaches first raised at or after this datetime. |
| **toEffectiveAt** | **DateTimeOffset?** | query | optional | Optional. Only breaches first raised at or before this datetime. |
| **page** | **string?** | query | optional | Optional. The pagination token from a previous call. If supplied, asAt, includeClosed,              fromEffectiveAt, toEffectiveAt, filter and sortBy must be the same as on the original request. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Optional. A list of field names to sort by, each suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot;. |
| **limit** | **int?** | query | optional | Optional. When paginating, limit the number of returned results to this many. |
| **filter** | **string?** | query | optional | Optional. Expression to filter the result set, for example on portfolioId, ruleId,              status or type. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Optional. A list of property keys from the &#39;ComplianceBreachV3&#39; domain to decorate              onto each breach, in the format {domain}/{scope}/{code}. They are not carried in the pagination token, so must              be supplied again with each page. |

### Return type

[PagedResourceListOfComplianceBreachV3Response](../Model/PagedResourceListOfComplianceBreachV3Response.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The list of V3 compliance breaches. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListComplianceBreachesV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfComplianceBreachV3Response> response = apiInstance.ListComplianceBreachesV3WithHttpInfo(asAt, includeClosed, fromEffectiveAt, toEffectiveAt, page, sortBy, limit, filter, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listcompliancerules"></a>
## ListComplianceRules

> PagedResourceListOfComplianceRuleResponse ListComplianceRules(DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? propertyKeys = null)

[EARLY ACCESS] ListComplianceRules: List compliance rules.

Use this endpoint to retrieve all compliance rules, or a subset defined by an optional filter.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
PagedResourceListOfComplianceRuleResponse result = apiInstance.ListComplianceRules(asAt, page, limit, filter, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **asAt** | **DateTimeOffset?** | query | optional | Optional. Asat time. |
| **page** | **string?** | query | optional | Optional. Pagination token. |
| **limit** | **int?** | query | optional | Optional. Entries per page. |
| **filter** | **string?** | query | optional | Optional. Filter. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Compliance&#39; domain to decorate onto each rule.              These must take the format {domain}/{scope}/{code}, for example &#39;Compliance/live/UCITS&#39;. If not provided will return all the entitled properties for each rule. |

### Return type

[PagedResourceListOfComplianceRuleResponse](../Model/PagedResourceListOfComplianceRuleResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The list of compliance rules. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListComplianceRulesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfComplianceRuleResponse> response = apiInstance.ListComplianceRulesWithHttpInfo(asAt, page, limit, filter, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listcompliancerulesv3"></a>
## ListComplianceRulesV3

> PagedResourceListOfComplianceRuleV3Response ListComplianceRulesV3(DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null)

[EXPERIMENTAL] ListComplianceRulesV3: [EXPERIMENTAL] List V3 compliance rules.

Use this endpoint to retrieve the V3 compliance rules in the client's scopes.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
PagedResourceListOfComplianceRuleV3Response result = apiInstance.ListComplianceRulesV3(asAt, page, limit, filter, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to list rules. Default: latest. |
| **page** | **string?** | query | optional | Optional. The pagination token from a previous call. |
| **limit** | **int?** | query | optional | Optional. When paginating, limit the number of returned results to this many. |
| **filter** | **string?** | query | optional | Not yet supported on this experimental endpoint; supplying a filter returns a 400. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Optional. A list of field names to sort by, each suffixed by \&quot;ASC\&quot; or \&quot;DESC\&quot;. |

### Return type

[PagedResourceListOfComplianceRuleV3Response](../Model/PagedResourceListOfComplianceRuleV3Response.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The list of V3 compliance rules. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListComplianceRulesV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfComplianceRuleV3Response> response = apiInstance.ListComplianceRulesV3WithHttpInfo(asAt, page, limit, filter, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listcompliancerunv3portfolioresults"></a>
## ListComplianceRunV3PortfolioResults

> PagedResourceListOfComplianceRunV3PortfolioResultInfo ListComplianceRunV3PortfolioResults(DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null)

[EXPERIMENTAL] ListComplianceRunV3PortfolioResults: [EXPERIMENTAL] List saved V3 compliance run portfolio results.

Use this endpoint to list saved V3 compliance run portfolio results across runs, newest first by default. Only  the results the caller is entitled to read, of portfolios the caller is entitled to read, are returned.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
PagedResourceListOfComplianceRunV3PortfolioResultInfo result = apiInstance.ListComplianceRunV3PortfolioResults(asAt, page, limit, filter, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to list the results. Default: latest. |
| **page** | **string?** | query | optional | Optional. The pagination token from a previous call. |
| **limit** | **int?** | query | optional | Optional. When paginating, limit the number of returned results to this many. |
| **filter** | **string?** | query | optional | Optional. Expression to filter the results on RunId, PortfolioId, RunType, Schedule, Outcome,              EvaluationEffectiveAt, EvaluationAsAt, InstigatedAt or Id. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Optional. A list of field names to sort by, each suffixed by \&quot;ASC\&quot; or \&quot;DESC\&quot;. Default: InstigatedAt DESC. |

### Return type

[PagedResourceListOfComplianceRunV3PortfolioResultInfo](../Model/PagedResourceListOfComplianceRunV3PortfolioResultInfo.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The list of saved V3 compliance run portfolio results. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListComplianceRunV3PortfolioResultsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfComplianceRunV3PortfolioResultInfo> response = apiInstance.ListComplianceRunV3PortfolioResultsWithHttpInfo(asAt, page, limit, filter, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listcomplianceruns"></a>
## ListComplianceRuns

> PagedResourceListOfComplianceRunInfoV2 ListComplianceRuns(DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null)

[EARLY ACCESS] ListComplianceRuns: List historical compliance run identifiers.

Lists RunIds of prior compliance runs, or a subset with a filter.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
PagedResourceListOfComplianceRunInfoV2 result = apiInstance.ListComplianceRuns(asAt, page, limit, filter, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The time at which to get results from. Default : latest |
| **page** | **string?** | query | optional | Optional. The pagination token to use to continue listing compliance runs from a previous call to list compliance runs.              This value is returned from the previous call. If a pagination token is provided the sortBy, filter, and asAt fields              must not have changed since the original request. |
| **limit** | **int?** | query | optional | Optional. When paginating, limit the number of returned results to this many. |
| **filter** | **string?** | query | optional | Optional. Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Optional. A list of field names to sort by, each suffixed by \&quot;ASC\&quot; or \&quot;DESC\&quot; |

### Return type

[PagedResourceListOfComplianceRunInfoV2](../Model/PagedResourceListOfComplianceRunInfoV2.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List of previous compliance RunIds |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListComplianceRunsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfComplianceRunInfoV2> response = apiInstance.ListComplianceRunsWithHttpInfo(asAt, page, limit, filter, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listcompliancerunsv3"></a>
## ListComplianceRunsV3

> PagedResourceListOfComplianceRunV3Info ListComplianceRunsV3(DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null, string? portfolioScope = null, string? portfolioCode = null)

[EXPERIMENTAL] ListComplianceRunsV3: [EXPERIMENTAL] List saved V3 compliance runs.

Use this endpoint to list saved V3 compliance runs, newest first by default. Each run shows only the portfolios,  and their outcomes, that the caller is entitled to read. Supply both portfolioScope and portfolioCode to list  only the runs that cover that portfolio, which returns none if the caller is not entitled to read the portfolio;  filter on Status as well to find its in-progress runs.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
var portfolioScope = "portfolioScope_example";  // string? (optional)
var portfolioCode = "portfolioCode_example";  // string? (optional)
PagedResourceListOfComplianceRunV3Info result = apiInstance.ListComplianceRunsV3(asAt, page, limit, filter, sortBy, portfolioScope, portfolioCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to list the runs. Default: latest. |
| **page** | **string?** | query | optional | Optional. The pagination token from a previous call. |
| **limit** | **int?** | query | optional | Optional. When paginating, limit the number of returned results to this many. |
| **filter** | **string?** | query | optional | Optional. Expression to filter the runs on RunType, Schedule, Status, InstigatedBy,              EvaluationEffectiveAt, EvaluationAsAt, InstigatedAt, CompletedAt or Id. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Optional. A list of field names to sort by, each suffixed by \&quot;ASC\&quot; or \&quot;DESC\&quot;. Default: InstigatedAt DESC. |
| **portfolioScope** | **string?** | query | optional | Optional. With portfolioCode, list only the runs that cover this portfolio. |
| **portfolioCode** | **string?** | query | optional | Optional. With portfolioScope, list only the runs that cover this portfolio. |

### Return type

[PagedResourceListOfComplianceRunV3Info](../Model/PagedResourceListOfComplianceRunV3Info.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The list of saved V3 compliance runs. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListComplianceRunsV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfComplianceRunV3Info> response = apiInstance.ListComplianceRunsV3WithHttpInfo(asAt, page, limit, filter, sortBy, portfolioScope, portfolioCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listcompliancetemplates"></a>
## ListComplianceTemplates

> PagedResourceListOfComplianceTemplate ListComplianceTemplates(DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null)

[EARLY ACCESS] ListComplianceTemplates: List compliance templates.

Use this endpoint to fetch a list of all available compliance template ids, or a subset using a filter.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
PagedResourceListOfComplianceTemplate result = apiInstance.ListComplianceTemplates(asAt, page, limit, filter);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The time at which to get results from. Default : latest |
| **page** | **string?** | query | optional | Optional. The pagination token to use to continue listing compliance runs from a previous call to list compliance runs.              This value is returned from the previous call. If a pagination token is provided the sortBy, filter, and asAt fields              must not have changed since the original request. |
| **limit** | **int?** | query | optional | Optional. When paginating, limit the number of returned results to this many. |
| **filter** | **string?** | query | optional | Optional. Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |

### Return type

[PagedResourceListOfComplianceTemplate](../Model/PagedResourceListOfComplianceTemplate.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The list of compliance templates available. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListComplianceTemplatesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfComplianceTemplate> response = apiInstance.ListComplianceTemplatesWithHttpInfo(asAt, page, limit, filter);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listorderbreachhistory"></a>
## ListOrderBreachHistory

> PagedResourceListOfOrderBreachHistory ListOrderBreachHistory(DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null)

[EARLY ACCESS] ListOrderBreachHistory: List Historical Order Breaches.

Lists Order Ids and Run Ids of prior compliance runs, with the breached Rules Ids specified, or a subset with a filter.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
PagedResourceListOfOrderBreachHistory result = apiInstance.ListOrderBreachHistory(asAt, page, limit, filter, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The time at which to get results from. Default : latest |
| **page** | **string?** | query | optional | Optional. The pagination token to use to continue listing historical order breaches from a previous call to list historical order breaches.              This value is returned from the previous call. If a pagination token is provided the sortBy, filter, and asAt fields              must not have changed since the original request. |
| **limit** | **int?** | query | optional | Optional. When paginating, limit the number of returned results to this many. |
| **filter** | **string?** | query | optional | Optional. Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Optional. A list of field names to sort by, each suffixed by \&quot;ASC\&quot; or \&quot;DESC\&quot; |

### Return type

[PagedResourceListOfOrderBreachHistory](../Model/PagedResourceListOfOrderBreachHistory.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List of previous order breaches |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListOrderBreachHistoryWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfOrderBreachHistory> response = apiInstance.ListOrderBreachHistoryWithHttpInfo(asAt, page, limit, filter, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="markcompliancerunv3incomplete"></a>
## MarkComplianceRunV3Incomplete

> ComplianceRunV3Info MarkComplianceRunV3Incomplete(string scope, string code, MarkComplianceRunV3IncompleteRequest markComplianceRunV3IncompleteRequest)

[EXPERIMENTAL] MarkComplianceRunV3Incomplete: [EXPERIMENTAL] Mark a stalled V3 compliance run Incomplete.

Use this endpoint to end a Pending or Running run that is no longer being evaluated, recording why. The results  saved for it are kept, and its portfolio outcomes show which portfolios finished. A run that has already ended  is refused.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var markComplianceRunV3IncompleteRequest = new MarkComplianceRunV3IncompleteRequest(); // MarkComplianceRunV3IncompleteRequest
ComplianceRunV3Info result = apiInstance.MarkComplianceRunV3Incomplete(scope, code, markComplianceRunV3IncompleteRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The run&#39;s scope. |
| **code** | **string** | path | **required** | The run&#39;s code. |
| **markComplianceRunV3IncompleteRequest** | [MarkComplianceRunV3IncompleteRequest](../Model/MarkComplianceRunV3IncompleteRequest.md) | body | **required** | Why the run is marked Incomplete. |

### Return type

[ComplianceRunV3Info](../Model/ComplianceRunV3Info.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The run, marked Incomplete. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the MarkComplianceRunV3IncompleteWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRunV3Info> response = apiInstance.MarkComplianceRunV3IncompleteWithHttpInfo(scope, code, markComplianceRunV3IncompleteRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="resolvecompliancev3portfoliorules"></a>
## ResolveComplianceV3PortfolioRules

> ComplianceV3ResolvedPortfolioRulesResponse ResolveComplianceV3PortfolioRules(string portfolioScope, string portfolioCode, DateTimeOffset? asAt = null)

[EXPERIMENTAL] ResolveComplianceV3PortfolioRules: [EXPERIMENTAL] Resolve the V3 compliance rules that apply to a portfolio.

Use this endpoint to retrieve each V3 compliance rule that applies to a portfolio, once, with its definition and  how it came to apply. A rule attached to the portfolio that no longer exists is left out. The caller must be  entitled to read the portfolio.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var portfolioScope = "portfolioScope_example";  // string
var portfolioCode = "portfolioCode_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ComplianceV3ResolvedPortfolioRulesResponse result = apiInstance.ResolveComplianceV3PortfolioRules(portfolioScope, portfolioCode, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **portfolioScope** | **string** | path | **required** | The portfolio&#39;s scope. |
| **portfolioCode** | **string** | path | **required** | The portfolio&#39;s code. |
| **asAt** | **DateTimeOffset?** | query | optional | Optional. The asAt datetime at which to resolve the rules. Default: latest. |

### Return type

[ComplianceV3ResolvedPortfolioRulesResponse](../Model/ComplianceV3ResolvedPortfolioRulesResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The V3 compliance rules that apply to the portfolio. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ResolveComplianceV3PortfolioRulesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceV3ResolvedPortfolioRulesResponse> response = apiInstance.ResolveComplianceV3PortfolioRulesWithHttpInfo(portfolioScope, portfolioCode, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="runcompliance"></a>
## RunCompliance

> ComplianceRunInfoV2 RunCompliance(string runScope, string ruleScope, bool isPreTrade, string recipeIdScope, string recipeIdCode)

[EARLY ACCESS] RunCompliance: Run a compliance check.

Use this endpoint to run a compliance check using rules from a specific scope.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var runScope = "runScope_example";  // string
var ruleScope = "ruleScope_example";  // string
var isPreTrade = true;  // bool
var recipeIdScope = "recipeIdScope_example";  // string
var recipeIdCode = "recipeIdCode_example";  // string
ComplianceRunInfoV2 result = apiInstance.RunCompliance(runScope, ruleScope, isPreTrade, recipeIdScope, recipeIdCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **runScope** | **string** | query | **required** | Required: Scope to save the run results in. |
| **ruleScope** | **string** | query | **required** | Required: Scope from which to select rules to be run. |
| **isPreTrade** | **bool** | query | **required** | Required: Boolean flag indicating if a run should be PreTrade (Including orders). For post-trade only, set to false |
| **recipeIdScope** | **string** | query | **required** | Required: the scope of the recipe to be used |
| **recipeIdCode** | **string** | query | **required** | Required: The code of the recipe to be used. If left blank, the default recipe will be used. |

### Return type

[ComplianceRunInfoV2](../Model/ComplianceRunInfoV2.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The identifying information of a compliance run |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RunComplianceWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRunInfoV2> response = apiInstance.RunComplianceWithHttpInfo(runScope, ruleScope, isPreTrade, recipeIdScope, recipeIdCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="runcompliancepreview"></a>
## RunCompliancePreview

> ComplianceRunInfoV2 RunCompliancePreview(string runScope, string ruleScope, string recipeIdScope, string recipeIdCode, ComplianceRunConfiguration? complianceRunConfiguration = null)

[EARLY ACCESS] RunCompliancePreview: Run a compliance check.

Use this endpoint to run a compliance check using rules from a specific scope.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var runScope = "runScope_example";  // string
var ruleScope = "ruleScope_example";  // string
var recipeIdScope = "recipeIdScope_example";  // string
var recipeIdCode = "recipeIdCode_example";  // string
var complianceRunConfiguration = new ComplianceRunConfiguration?(); // ComplianceRunConfiguration? (optional)
ComplianceRunInfoV2 result = apiInstance.RunCompliancePreview(runScope, ruleScope, recipeIdScope, recipeIdCode, complianceRunConfiguration);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **runScope** | **string** | query | **required** | Required: Scope to save the run results in. |
| **ruleScope** | **string** | query | **required** | Required: Scope from which to select rules to be run. |
| **recipeIdScope** | **string** | query | **required** | Required: the scope of the recipe to be used |
| **recipeIdCode** | **string** | query | **required** | Required: The code of the recipe to be used. If left blank, the default recipe will be used. |
| **complianceRunConfiguration** | [ComplianceRunConfiguration?](../Model/ComplianceRunConfiguration?.md) | body | optional | Configuration options for the compliance run. |

### Return type

[ComplianceRunInfoV2](../Model/ComplianceRunInfoV2.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The identifying information of a compliance run |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RunCompliancePreviewWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRunInfoV2> response = apiInstance.RunCompliancePreviewWithHttpInfo(runScope, ruleScope, recipeIdScope, recipeIdCode, complianceRunConfiguration);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="runcompliancev3standard"></a>
## RunComplianceV3Standard

> ComplianceRunV3Info RunComplianceV3Standard(RunStandardComplianceV3Request runStandardComplianceV3Request)

[EXPERIMENTAL] RunComplianceV3Standard: [EXPERIMENTAL] Start a Standard run of one or more individual portfolios against the V3 compliance rules  attached to each.

Use this endpoint to evaluate each of one or more individual portfolios on its own against the V3 compliance  rules attached to it at the evaluation asAt, valuing holdings with the supplied recipe. The Schedule picks a  pre-trade run, which includes each portfolio's live order flow, or a post-trade run, and only the rules whose  schedule includes it are evaluated. An attached rule that is not active is skipped. A portfolio with no rules  attached gets a Success result with no rule results. The run is saved Pending and evaluated in the background:  poll GetComplianceRunV3 for its progress, and list each portfolio's result with  ListComplianceRunV3PortfolioResults as it is saved. A portfolio whose attached rules cannot be read gets an  Errored result and the others carry on. A post-trade run with neither EvaluationEffectiveAt nor EvaluationAsAt  given raises and updates the portfolios' breaches; any other run leaves them as they are.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var runStandardComplianceV3Request = new RunStandardComplianceV3Request(); // RunStandardComplianceV3Request
ComplianceRunV3Info result = apiInstance.RunComplianceV3Standard(runStandardComplianceV3Request);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **runStandardComplianceV3Request** | [RunStandardComplianceV3Request](../Model/RunStandardComplianceV3Request.md) | body | **required** | The portfolios to run, the recipe, the schedule, and optionally the run&#39;s scope and the              datetimes to evaluate at. |

### Return type

[ComplianceRunV3Info](../Model/ComplianceRunV3Info.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | The run as created, Pending. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RunComplianceV3StandardWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRunV3Info> response = apiInstance.RunComplianceV3StandardWithHttpInfo(runStandardComplianceV3Request);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="runcompliancev3test"></a>
## RunComplianceV3Test

> ComplianceRunV3Info RunComplianceV3Test(RunComplianceV3Request runComplianceV3Request)

[EXPERIMENTAL] RunComplianceV3Test: [EXPERIMENTAL] Start a Test run of V3 compliance rules against one or more individual portfolios.

Use this endpoint to evaluate one or more V3 compliance rules against one or more individual portfolios, each  evaluated on its own, valuing holdings with the supplied recipe. The Schedule picks a pre-trade run, which  includes each portfolio's live order flow, or a post-trade run, and only the rules whose schedule includes it are  evaluated. The run is saved Pending and evaluated in the background: poll GetComplianceRunV3 for its progress,  and list each portfolio's result with ListComplianceRunV3PortfolioResults as it is saved. A Test run never reads  the portfolios' attached rules, raises no breach and affects no order.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var runComplianceV3Request = new RunComplianceV3Request(); // RunComplianceV3Request
ComplianceRunV3Info result = apiInstance.RunComplianceV3Test(runComplianceV3Request);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **runComplianceV3Request** | [RunComplianceV3Request](../Model/RunComplianceV3Request.md) | body | **required** | The rules and portfolios to run, the recipe, the schedule, and optionally the run&#39;s scope              and the datetimes to evaluate at. |

### Return type

[ComplianceRunV3Info](../Model/ComplianceRunV3Info.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | The run as created, Pending. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RunComplianceV3TestWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRunV3Info> response = apiInstance.RunComplianceV3TestWithHttpInfo(runComplianceV3Request);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="setcompliancev3portfolioassignment"></a>
## SetComplianceV3PortfolioAssignment

> ComplianceV3PortfolioAssignmentResponse SetComplianceV3PortfolioAssignment(string portfolioScope, string portfolioCode, SetComplianceV3PortfolioAssignmentRequest setComplianceV3PortfolioAssignmentRequest)

[EXPERIMENTAL] SetComplianceV3PortfolioAssignment: [EXPERIMENTAL] Set the V3 compliance rules attached to a portfolio.

Use this endpoint to replace the V3 compliance rules attached to a portfolio with the rules given. An empty list  detaches them all. Every rule must exist. The caller must be entitled to update the portfolio.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var portfolioScope = "portfolioScope_example";  // string
var portfolioCode = "portfolioCode_example";  // string
var setComplianceV3PortfolioAssignmentRequest = new SetComplianceV3PortfolioAssignmentRequest(); // SetComplianceV3PortfolioAssignmentRequest
ComplianceV3PortfolioAssignmentResponse result = apiInstance.SetComplianceV3PortfolioAssignment(portfolioScope, portfolioCode, setComplianceV3PortfolioAssignmentRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **portfolioScope** | **string** | path | **required** | The portfolio&#39;s scope. |
| **portfolioCode** | **string** | path | **required** | The portfolio&#39;s code. |
| **setComplianceV3PortfolioAssignmentRequest** | [SetComplianceV3PortfolioAssignmentRequest](../Model/SetComplianceV3PortfolioAssignmentRequest.md) | body | **required** | The rules to attach to the portfolio. |

### Return type

[ComplianceV3PortfolioAssignmentResponse](../Model/ComplianceV3PortfolioAssignmentResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The V3 compliance rules now attached to the portfolio. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SetComplianceV3PortfolioAssignmentWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceV3PortfolioAssignmentResponse> response = apiInstance.SetComplianceV3PortfolioAssignmentWithHttpInfo(portfolioScope, portfolioCode, setComplianceV3PortfolioAssignmentRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="updatecompliancetemplate"></a>
## UpdateComplianceTemplate

> ComplianceRuleTemplate UpdateComplianceTemplate(string scope, string code, UpdateComplianceTemplateRequest updateComplianceTemplateRequest)

[EARLY ACCESS] UpdateComplianceTemplate: Update a ComplianceRuleTemplate

Use this endpoint to update a specified compliance template.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var updateComplianceTemplateRequest = new UpdateComplianceTemplateRequest(); // UpdateComplianceTemplateRequest
ComplianceRuleTemplate result = apiInstance.UpdateComplianceTemplate(scope, code, updateComplianceTemplateRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Compliance Rule Template. |
| **code** | **string** | path | **required** | The code of the Compliance Rule Template. |
| **updateComplianceTemplateRequest** | [UpdateComplianceTemplateRequest](../Model/UpdateComplianceTemplateRequest.md) | body | **required** | Request to update a compliance rule template. |

### Return type

[ComplianceRuleTemplate](../Model/ComplianceRuleTemplate.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated compliance rule template |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpdateComplianceTemplateWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleTemplate> response = apiInstance.UpdateComplianceTemplateWithHttpInfo(scope, code, updateComplianceTemplateRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertcompliancerule"></a>
## UpsertComplianceRule

> ComplianceRuleResponse UpsertComplianceRule(UpsertComplianceRuleRequest? upsertComplianceRuleRequest = null)

[EARLY ACCESS] UpsertComplianceRule: Upsert a compliance rule.

Use this endpoint to upsert a single compliance rule. The template and variation specified must already  exist, as must the portfolio group. The parameters passed must match those required by the template variation.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var upsertComplianceRuleRequest = new UpsertComplianceRuleRequest?(); // UpsertComplianceRuleRequest? (optional)
ComplianceRuleResponse result = apiInstance.UpsertComplianceRule(upsertComplianceRuleRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **upsertComplianceRuleRequest** | [UpsertComplianceRuleRequest?](../Model/UpsertComplianceRuleRequest?.md) | body | optional |  |

### Return type

[ComplianceRuleResponse](../Model/ComplianceRuleResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The upserted compliance rule. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertComplianceRuleWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleResponse> response = apiInstance.UpsertComplianceRuleWithHttpInfo(upsertComplianceRuleRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertcompliancerulegroupv3"></a>
## UpsertComplianceRuleGroupV3

> ComplianceRuleGroupV3Response UpsertComplianceRuleGroupV3(UpsertComplianceRuleGroupV3Request? upsertComplianceRuleGroupV3Request = null)

[EXPERIMENTAL] UpsertComplianceRuleGroupV3: [EXPERIMENTAL] Upsert a V3 compliance rule group.

Use this endpoint to create or update a single V3 compliance rule group.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var upsertComplianceRuleGroupV3Request = new UpsertComplianceRuleGroupV3Request?(); // UpsertComplianceRuleGroupV3Request? (optional)
ComplianceRuleGroupV3Response result = apiInstance.UpsertComplianceRuleGroupV3(upsertComplianceRuleGroupV3Request);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **upsertComplianceRuleGroupV3Request** | [UpsertComplianceRuleGroupV3Request?](../Model/UpsertComplianceRuleGroupV3Request?.md) | body | optional |  |

### Return type

[ComplianceRuleGroupV3Response](../Model/ComplianceRuleGroupV3Response.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The upserted V3 compliance rule group. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertComplianceRuleGroupV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleGroupV3Response> response = apiInstance.UpsertComplianceRuleGroupV3WithHttpInfo(upsertComplianceRuleGroupV3Request);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertcompliancerulev3"></a>
## UpsertComplianceRuleV3

> ComplianceRuleV3Response UpsertComplianceRuleV3(UpsertComplianceRuleV3Request? upsertComplianceRuleV3Request = null)

[EXPERIMENTAL] UpsertComplianceRuleV3: [EXPERIMENTAL] Upsert a V3 compliance rule.

Use this endpoint to create or update a single V3 compliance rule. The rule's own record fully  describes what it checks.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var upsertComplianceRuleV3Request = new UpsertComplianceRuleV3Request?(); // UpsertComplianceRuleV3Request? (optional)
ComplianceRuleV3Response result = apiInstance.UpsertComplianceRuleV3(upsertComplianceRuleV3Request);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **upsertComplianceRuleV3Request** | [UpsertComplianceRuleV3Request?](../Model/UpsertComplianceRuleV3Request?.md) | body | optional |  |

### Return type

[ComplianceRuleV3Response](../Model/ComplianceRuleV3Response.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The upserted V3 compliance rule. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertComplianceRuleV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleV3Response> response = apiInstance.UpsertComplianceRuleV3WithHttpInfo(upsertComplianceRuleV3Request);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertcompliancerunsummary"></a>
## UpsertComplianceRunSummary

> UpsertComplianceRunSummaryResult UpsertComplianceRunSummary(UpsertComplianceRunSummaryRequest? upsertComplianceRunSummaryRequest = null)

[EARLY ACCESS] UpsertComplianceRunSummary: Upsert a compliance run summary.

Use this endpoint to upsert a compliance run result summary.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var upsertComplianceRunSummaryRequest = new UpsertComplianceRunSummaryRequest?(); // UpsertComplianceRunSummaryRequest? (optional)
UpsertComplianceRunSummaryResult result = apiInstance.UpsertComplianceRunSummary(upsertComplianceRunSummaryRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **upsertComplianceRunSummaryRequest** | [UpsertComplianceRunSummaryRequest?](../Model/UpsertComplianceRunSummaryRequest?.md) | body | optional |  |

### Return type

[UpsertComplianceRunSummaryResult](../Model/UpsertComplianceRunSummaryResult.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The upserted compliance run summary. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertComplianceRunSummaryWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<UpsertComplianceRunSummaryResult> response = apiInstance.UpsertComplianceRunSummaryWithHttpInfo(upsertComplianceRunSummaryRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="validatecompliancerulev3"></a>
## ValidateComplianceRuleV3

> ComplianceRuleV3Response ValidateComplianceRuleV3(UpsertComplianceRuleV3Request? upsertComplianceRuleV3Request = null)

[EXPERIMENTAL] ValidateComplianceRuleV3: [EXPERIMENTAL] Validate a V3 compliance rule definition.

Use this endpoint to validate a V3 compliance rule definition against the vocabulary and its  referenced reference lists without persisting it. A validation failure returns a 400.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ComplianceApi>();
var upsertComplianceRuleV3Request = new UpsertComplianceRuleV3Request?(); // UpsertComplianceRuleV3Request? (optional)
ComplianceRuleV3Response result = apiInstance.ValidateComplianceRuleV3(upsertComplianceRuleV3Request);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **upsertComplianceRuleV3Request** | [UpsertComplianceRuleV3Request?](../Model/UpsertComplianceRuleV3Request?.md) | body | optional |  |

### Return type

[ComplianceRuleV3Response](../Model/ComplianceRuleV3Response.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The validated V3 compliance rule definition. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ValidateComplianceRuleV3WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ComplianceRuleV3Response> response = apiInstance.ValidateComplianceRuleV3WithHttpInfo(upsertComplianceRuleV3Request);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

