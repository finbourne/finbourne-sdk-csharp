# Finbourne.Sdk.Luminesce.Model.ExportContext

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **GroupBy** | [ExportGroupBy](ExportGroupBy.md) | Optional | *No description available.* |
| **Values** | [List&lt;ExportAggregate&gt;](ExportAggregate.md) | Optional | *No description available.* |
| **ValuePlacements** | **Dictionary&lt;string, string&gt;** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var instance = new ExportContext(
    groupBy: new ExportGroupBy(...),  // optional
    values: new List<ExportAggregate>(),  // optional
    valuePlacements:   // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ExportContext>(json);
```


## Related Models

- [ExportGroupBy](ExportGroupBy.md)
- [ExportAggregate](ExportAggregate.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

