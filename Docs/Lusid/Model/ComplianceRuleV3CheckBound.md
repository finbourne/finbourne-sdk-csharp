# Finbourne.Sdk.Lusid.Model.ComplianceRuleV3CheckBound

A single bound of a check: at most one failure limit (hard or soft) and at most one warning limit (hard or soft),  and at least one limit. Breaching a failure limit fails the group and breaching only a warning limit warns it.  Hard and soft do not change the outcome: they tag the breach.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **HardFailure** | [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md) | Optional | *No description available.* |
| **SoftFailure** | [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md) | Optional | *No description available.* |
| **HardWarning** | [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md) | Optional | *No description available.* |
| **SoftWarning** | [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRuleV3CheckBound(
    hardFailure: new ComplianceRuleV3CheckLimit(...),  // optional
    softFailure: new ComplianceRuleV3CheckLimit(...),  // optional
    hardWarning: new ComplianceRuleV3CheckLimit(...),  // optional
    softWarning: new ComplianceRuleV3CheckLimit(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRuleV3CheckBound>(json);
```


## Related Models

- [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md)
- [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md)
- [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md)
- [ComplianceRuleV3CheckLimit](ComplianceRuleV3CheckLimit.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

