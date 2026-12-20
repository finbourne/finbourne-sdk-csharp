# Finbourne.Sdk.Lusid.Model.ComplianceRuleV3ComputedFilterCheck

The limits a computed filter's measure is checked against: an optional upper limit, an optional lower limit, and the  unit both are expressed in.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Unit** | **string** | Required | Available values: Absolute, Percentage. |
| **Upper** | [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md) | Optional | *No description available.* |
| **Lower** | [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRuleV3ComputedFilterCheck(
    unit: "...",  // required — Available values: Absolute, Percentage.
    upper: new ComplianceRuleV3CheckLimit(...),  // optional
    lower: new ComplianceRuleV3CheckLimit(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRuleV3ComputedFilterCheck>(json);
```

- [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md)
- [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

