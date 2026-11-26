# Finbourne.Sdk.Lusid.Model.AggregateMatchingRule

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RuleName** | **string** | Required | The reference name of the rule. |
| **LeftFormula** | **string** | Required | Derivation formula evaluated against the left side of the reconciliation. |
| **LeftOperation** | **string** | Required | Group-level operation applied to the left side&#39;s per-item values during reconciliation. Sum adds up decimal values. UniformValue requires all items on the side to carry the same value of any type, and compares it with the other side&#39;s value. UniformValue must be used on both sides or on neither. Available values: Sum, UniformValue. |
| **RightFormula** | **string** | Required | Derivation formula evaluated against the right side of the reconciliation. |
| **RightOperation** | **string** | Required | Group-level operation applied to the right side&#39;s per-item values during reconciliation. Sum adds up decimal values. UniformValue requires all items on the side to carry the same value of any type, and compares it with the other side&#39;s value. UniformValue must be used on both sides or on neither. Available values: Sum, UniformValue. |
| **IsCaseSensitive** | **bool?** | Optional | Whether the comparison of a string rule is case sensitive. Optional, defaults to false. Only a rule whose values are strings can declare it. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AggregateMatchingRule(
    ruleName: "...",  // required — The reference name of the rule.
    leftFormula: "...",  // required — Derivation formula evaluated against the left side of the reconciliation.
    leftOperation: "...",  // required — Group-level operation applied to the left side&#39;s per-item values during reconciliation. Sum adds up decimal values. UniformValue requires all items on the side to carry the same value of any type, and compares it with the other side&#39;s value. UniformValue must be used on both sides or on neither. Available values: Sum, UniformValue.
    rightFormula: "...",  // required — Derivation formula evaluated against the right side of the reconciliation.
    rightOperation: "...",  // required — Group-level operation applied to the right side&#39;s per-item values during reconciliation. Sum adds up decimal values. UniformValue requires all items on the side to carry the same value of any type, and compares it with the other side&#39;s value. UniformValue must be used on both sides or on neither. Available values: Sum, UniformValue.
    isCaseSensitive: true  // optional — Whether the comparison of a string rule is case sensitive. Optional, defaults to false. Only a rule whose values are strings can declare it.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AggregateMatchingRule>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

