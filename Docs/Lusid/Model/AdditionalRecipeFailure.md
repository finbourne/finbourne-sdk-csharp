# Finbourne.Sdk.Lusid.Model.AdditionalRecipeFailure

Why an additional recipe failed while running, with the values the error response of a separate  valuation under that recipe carries.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Name** | **string** | Optional | The name of the failure, for example &#39;MarketResolverFailure&#39;. |
| **Code** | **int** | Optional | The LUSID error code of the failure. |
| **HttpStatus** | **int** | Optional | The HTTP status a separate valuation under this recipe returns for the failure. |
| **Title** | **string** | Optional | A short description of the failure. |
| **Detail** | **string** | Optional | A longer description of the failure. |
| **ErrorDetails** | **List&lt;Dictionary&lt;string, string&gt;&gt;** | Optional | The items of the failure, each with an &#39;id&#39; and a &#39;detail&#39;. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AdditionalRecipeFailure(
    name: "...",  // optional — The name of the failure, for example &#39;MarketResolverFailure&#39;.
    code: 0,  // optional — The LUSID error code of the failure.
    httpStatus: 0,  // optional — The HTTP status a separate valuation under this recipe returns for the failure.
    title: "...",  // optional — A short description of the failure.
    detail: "...",  // optional — A longer description of the failure.
    errorDetails:   // optional — The items of the failure, each with an &#39;id&#39; and a &#39;detail&#39;.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AdditionalRecipeFailure>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

