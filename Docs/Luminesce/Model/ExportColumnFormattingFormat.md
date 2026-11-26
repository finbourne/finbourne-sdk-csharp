# Finbourne.Sdk.Luminesce.Model.ExportColumnFormattingFormat


## oneOf Type

`ExportColumnFormattingFormat` can be one of the following types:

* [string](./string.md)
* [ExportColumnFormat](./ExportColumnFormat.md)

## Usage

### Creating from a compatible type

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var inner = new string(...);
var instance = new ExportColumnFormattingFormat(inner);
```

### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ExportColumnFormattingFormat>(json);
```

## Related Models

- [string](./string.md)
- [ExportColumnFormat](./ExportColumnFormat.md)

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

