# Finbourne.Sdk.Lusid.Model.ComplianceRunV3MissingDataItem

One piece of data a group could not be evaluated without.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Message** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3MissingDataItem(
    message: "..."  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3MissingDataItem>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

