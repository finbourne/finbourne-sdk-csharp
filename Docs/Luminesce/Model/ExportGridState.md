# Finbourne.Sdk.Luminesce.Model.ExportGridState

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Context** | [ExportContext](ExportContext.md) | Optional | *No description available.* |
| **Table** | [ExportTable](ExportTable.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var instance = new ExportGridState(
    context: new ExportContext(...),  // optional
    table: new ExportTable(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ExportGridState>(json);
```


## Related Models

- [ExportContext](ExportContext.md)
- [ExportTable](ExportTable.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

