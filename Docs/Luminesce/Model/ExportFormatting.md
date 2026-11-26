# Finbourne.Sdk.Luminesce.Model.ExportFormatting

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Timezone** | **string** | Optional | *No description available.* |
| **Locale** | **string** | Optional | *No description available.* |
| **Context** | [ExportContext](ExportContext.md) | Optional | *No description available.* |
| **Table** | [ExportTable](ExportTable.md) | Optional | *No description available.* |
| **Features** | **string** | Optional | Any combination of &#x60;none&#x60;, &#x60;sort&#x60;, &#x60;filter&#x60;, &#x60;links&#x60;, &#x60;textAndNumeric&#x60;, &#x60;fullColumnAggregations&#x60;, &#x60;grouping&#x60;, &#x60;columnProperties&#x60;, &#x60;colors&#x60;, separated by commas (e.g. &#x60;sort, filter&#x60;). |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var instance = new ExportFormatting(
    timezone: "...",  // optional
    locale: "...",  // optional
    context: new ExportContext(...),  // optional
    table: new ExportTable(...),  // optional
    features: "..."  // optional — Any combination of &#x60;none&#x60;, &#x60;sort&#x60;, &#x60;filter&#x60;, &#x60;links&#x60;, &#x60;textAndNumeric&#x60;, &#x60;fullColumnAggregations&#x60;, &#x60;grouping&#x60;, &#x60;columnProperties&#x60;, &#x60;colors&#x60;, separated by commas (e.g. &#x60;sort, filter&#x60;).
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ExportFormatting>(json);
```

- [ExportContext](ExportContext.md)
- [ExportTable](ExportTable.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

