# Finbourne.Sdk.Lusid.Model.SplitRateRounding

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Precision** | **int** | Required | *No description available.* |
| **RoundingType** | **string** | Required | Available values: None, Down, Up, Nearest. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SplitRateRounding(
    precision: 0,  // required
    roundingType: "..."  // required — Available values: None, Down, Up, Nearest.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SplitRateRounding>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

