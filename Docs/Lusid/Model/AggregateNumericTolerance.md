# Finbourne.Sdk.Lusid.Model.AggregateNumericTolerance

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **ReferenceSide** | **string** | Required | Reference side (source of truth). Available values: Left, Right. |
| **AbsoluteThreshold** | **decimal?** | Optional | Numeric tolerance absolute value (allowable diff compared to the reference side value). |
| **RelativeThreshold** | **decimal?** | Optional | Allowed difference as a fraction of the reference side value, e.g. 0.01 allows a 1% difference. The fraction is applied to the magnitude of the reference value, so a negative reference is tolerated in the same way as a positive one. |
| **ThresholdPriority** | **string** | Optional | Whether to apply the GreaterOf or LesserOf the absoluteThreshold vs relativeThreshold. Required when both thresholds are provided; must be omitted when only one is. Available values: GreaterOf, LesserOf. |
| **Offset** | **string** | Optional | How the threshold should be applied to the reference side value. Defaults to Either. Available values: Above, Below, Either. |
| **ToleranceType** | **string** | Required | Polymorphic discriminator. Supported types: CoreStringCross, CoreAttributeOptionality, CoreDateTolerance, Numeric, CoreMatchingSet. Available values: CoreStringCross, CoreAttributeOptionality, CoreDateTolerance, Numeric, CoreMatchingSet. |
| **RuleName** | **string** | Required | The reference name of the rule that this tolerance relaxes. |
| **Condition** | **string** | Optional | A condition over the core rule values of a pair, e.g. CoreRules[Currency].leftValue eq &#39;JPY&#39;. CoreRules[&lt;rule&gt;] without a side holds if it holds on either side. For each pair, the first numeric tolerance of the rule whose condition holds is the only one that applies. If its threshold rejects the difference, a later tolerance cannot accept it. If no condition holds, the values must agree exactly. Omit the condition to apply the tolerance to every pair. A rule can have at most one tolerance without a condition, and no two tolerances with the same condition. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AggregateNumericTolerance(
    referenceSide: "...",  // required — Reference side (source of truth). Available values: Left, Right.
    absoluteThreshold: 0.0d,  // optional — Numeric tolerance absolute value (allowable diff compared to the reference side value).
    relativeThreshold: 0.0d,  // optional — Allowed difference as a fraction of the reference side value, e.g. 0.01 allows a 1% difference. The fraction is applied to the magnitude of the reference value, so a negative reference is tolerated in the same way as a positive one.
    thresholdPriority: "...",  // optional — Whether to apply the GreaterOf or LesserOf the absoluteThreshold vs relativeThreshold. Required when both thresholds are provided; must be omitted when only one is. Available values: GreaterOf, LesserOf.
    offset: "...",  // optional — How the threshold should be applied to the reference side value. Defaults to Either. Available values: Above, Below, Either.
    toleranceType: "...",  // required — Polymorphic discriminator. Supported types: CoreStringCross, CoreAttributeOptionality, CoreDateTolerance, Numeric, CoreMatchingSet. Available values: CoreStringCross, CoreAttributeOptionality, CoreDateTolerance, Numeric, CoreMatchingSet.
    ruleName: "...",  // required — The reference name of the rule that this tolerance relaxes.
    condition: "..."  // optional — A condition over the core rule values of a pair, e.g. CoreRules[Currency].leftValue eq &#39;JPY&#39;. CoreRules[&lt;rule&gt;] without a side holds if it holds on either side. For each pair, the first numeric tolerance of the rule whose condition holds is the only one that applies. If its threshold rejects the difference, a later tolerance cannot accept it. If no condition holds, the values must agree exactly. Omit the condition to apply the tolerance to every pair. A rule can have at most one tolerance without a condition, and no two tolerances with the same condition.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AggregateNumericTolerance>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

