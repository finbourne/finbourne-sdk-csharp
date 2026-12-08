# Finbourne.Sdk.Lusid.Model.ExpressionError

A problem with an expression, with where in the expression it arose.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Name** | **string** | Optional | The name of the error, as a LUSID error response for the same failure would give it. |
| **Code** | **int** | Optional | The LUSID error code, as a LUSID error response for the same failure would give it. |
| **Title** | **string** | Optional | A short description of the problem. |
| **Detail** | **string** | Optional | A full description of the problem. |
| **ErrorDetails** | **List&lt;Dictionary&lt;string, string&gt;&gt;** | Optional | Any additional information about the problem. A problem with a particular request field gives the field under &#39;field&#39; and the message under &#39;message&#39;. |
| **Start** | **int?** | Optional | The zero-based offset, in UTF-16 code units, of the start of the part of the expression the problem arose in. Null when the problem has no location in the expression, for example when the whole expression resolves to the wrong value type. |
| **Length** | **int?** | Optional | The length, in UTF-16 code units, of the part of the expression the problem arose in. Zero where the expression ends before something it needs. Null exactly when start is null. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ExpressionError(
    name: "...",  // optional — The name of the error, as a LUSID error response for the same failure would give it.
    code: 0,  // optional — The LUSID error code, as a LUSID error response for the same failure would give it.
    title: "...",  // optional — A short description of the problem.
    detail: "...",  // optional — A full description of the problem.
    errorDetails: ,  // optional — Any additional information about the problem. A problem with a particular request field gives the field under &#39;field&#39; and the message under &#39;message&#39;.
    start: 0,  // optional — The zero-based offset, in UTF-16 code units, of the start of the part of the expression the problem arose in. Null when the problem has no location in the expression, for example when the whole expression resolves to the wrong value type.
    length: 0  // optional — The length, in UTF-16 code units, of the part of the expression the problem arose in. Zero where the expression ends before something it needs. Null exactly when start is null.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ExpressionError>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

