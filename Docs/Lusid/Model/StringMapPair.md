# Finbourne.Sdk.Lusid.Model.StringMapPair

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **SourceValue** | **string** | Required | The value to map from. Must be unique within the list (case-sensitive). May be an empty string. |
| **TargetValue** | **string** | Required | The value the sourceValue maps to. May be an empty string. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new StringMapPair(
    sourceValue: "...",  // required — The value to map from. Must be unique within the list (case-sensitive). May be an empty string.
    targetValue: "..."  // required — The value the sourceValue maps to. May be an empty string.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<StringMapPair>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

