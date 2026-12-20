# Finbourne.Sdk.Lusid.Model.ComplianceRuleV3CheckLimit

A limit the measured value must not pass: its value, whether a value landing exactly on it satisfies it, and an  optional property to read the value from.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Value** | **decimal** | Required | *No description available.* |
| **Inclusive** | **bool** | Required | *No description available.* |
| **Property** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRuleV3CheckLimit(
    value: 0.0d,  // required
    inclusive: true,  // required
    property: "..."  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRuleV3CheckLimit>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

