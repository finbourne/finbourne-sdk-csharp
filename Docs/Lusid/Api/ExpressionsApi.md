# Finbourne.Sdk.Lusid.Api.ExpressionsApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ValidateExpression**](#validateexpression) | **POST** `/api/api/expressions/$validate` | [EXPERIMENTAL] ValidateExpression: ValidateExpression |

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
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<ExpressionsApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ExpressionsApi>();
```

---

<a id="validateexpression"></a>
## ValidateExpression

> ValidateExpressionResponse ValidateExpression(ValidateExpressionRequest validateExpressionRequest)

[EXPERIMENTAL] ValidateExpression: ValidateExpression

Check whether an expression is valid as a filter, derived property formula, reconciliation rule, data quality  rule or custom data model condition, without saving anything. The expression is evaluated against either an  entity type or a relational dataset definition, and goes through the same checks as saving it in that usage.                An invalid expression returns a 200 with isValid false and the errors found, rather than a 400. A 400 means  the request itself is not valid, and a 404 that a dataset, custom entity type or custom data model it names  does not exist or cannot be read, or that the custom data model is not for the entity type.                For validateAs ReconciliationRule, entityType is a reconciliation type rather than a LUSID domain: Holding,  CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, Instrument, LegalEntity,  Portfolio or Person, or a custom entity type named with a '~' prefix.                For validateAs CustomDataModelCondition, customDataModelId also checks the condition against the allowed and  required keys of that model and its parents. Without it only the grammar, the entity type and the Boolean  result are checked, so a condition reported valid may still be rejected when saved to a particular model.                expectedValueType and resolvedValueType are one of String, Decimal, DateTime, Boolean, StringList,  DecimalList, DateTimeList or BooleanList. Filter, DataQualityRule and CustomDataModelCondition expressions must  resolve to Boolean.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<ExpressionsApi>();
var validateExpressionRequest = new ValidateExpressionRequest(); // ValidateExpressionRequest
ValidateExpressionResponse result = apiInstance.ValidateExpression(validateExpressionRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **validateExpressionRequest** | [ValidateExpressionRequest](../Model/ValidateExpressionRequest.md) | body | **required** | The expression to validate and the usage to validate it as. |

### Return type

[ValidateExpressionResponse](../Model/ValidateExpressionResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Whether the expression is valid, the value type it resolves to and any errors found. |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | A relational dataset definition, custom entity type or custom data model named in the request does not exist or cannot be read, or the custom data model is not for the entity type. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ValidateExpressionWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValidateExpressionResponse> response = apiInstance.ValidateExpressionWithHttpInfo(validateExpressionRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

