# Finbourne.Sdk.Luminesce.Model.ExportColumnFormatting

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Type** | **ExportColumnFormattingType** | Required | *No description available.* |
| **ColId** | **string** | Required | *No description available.* |
| **Format** | [ExportColumnFormattingFormat](ExportColumnFormattingFormat.md) | Optional | *No description available.* |
| **MinDigits** | **int?** | Optional | *No description available.* |
| **MaxDigits** | **int?** | Optional | *No description available.* |
| **Enabled** | **bool?** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var instance = new ExportColumnFormatting(
    type: ,  // required
    colId: "...",  // required
    format: new ExportColumnFormattingFormat(...),  // optional
    minDigits: 0,  // optional
    maxDigits: 0,  // optional
    enabled: true  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ExportColumnFormatting>(json);
```

- [ExportColumnFormattingFormat](ExportColumnFormattingFormat.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

