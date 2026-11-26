# Finbourne.Sdk.Luminesce.Model.ExportColumnFormat

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Rules** | [List&lt;ExportConditionalRule&gt;](ExportConditionalRule.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var instance = new ExportColumnFormat(
    rules: new List<ExportConditionalRule>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ExportColumnFormat>(json);
```


## Related Models

- [ExportConditionalRule](ExportConditionalRule.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

