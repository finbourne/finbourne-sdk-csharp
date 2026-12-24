# Finbourne.Sdk.Lusid.Model.AggregateRuleValues

An aggregate matching rule and its values. The difference is the measured magnitude compared against  any applied tolerance.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RuleName** | **string** | Required | The name of the rule. |
| **LeftValue** | **string** | Optional | The left-side value. |
| **RightValue** | **string** | Optional | The right-side value. |
| **Difference** | **string** | Optional | The unsigned size of the difference: ABS(leftValue - rightValue) for a number, the Levenshtein distance for a string, days for a date, 0 or 1 for a boolean. Null if neither side has a value. |
| **AppliedTolerance** | [ToleranceBase](ToleranceBase.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AggregateRuleValues(
    ruleName: "...",  // required — The name of the rule.
    leftValue: "...",  // optional — The left-side value.
    rightValue: "...",  // optional — The right-side value.
    difference: "...",  // optional — The unsigned size of the difference: ABS(leftValue - rightValue) for a number, the Levenshtein distance for a string, days for a date, 0 or 1 for a boolean. Null if neither side has a value.
    appliedTolerance: new ToleranceBase(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AggregateRuleValues>(json);
```

- [ToleranceBase](ToleranceBase.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

