# Finbourne.Sdk.Luminesce.Model.ExportTable

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **HiddenColumns** | **List&lt;string&gt;** | Optional | *No description available.* |
| **RenamedColumns** | **Dictionary&lt;string, string&gt;** | Optional | *No description available.* |
| **Formatting** | [List&lt;ExportColumnFormatting&gt;](ExportColumnFormatting.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var instance = new ExportTable(
    hiddenColumns: ,  // optional
    renamedColumns: ,  // optional
    formatting: new List<ExportColumnFormatting>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ExportTable>(json);
```

- [ExportColumnFormatting](ExportColumnFormatting.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

