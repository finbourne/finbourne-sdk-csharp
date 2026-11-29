# Finbourne.Sdk.Lusid.Model.PricingMethodologyOverrideTier

The stored spread tier a fund manager chose to swing a valuation point's dealing price by.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **TierIndex** | **int** | Required | The tier&#39;s position, counted from zero, among the outflow tiers for a Bid decision or the inflow tiers for an Offer decision, on the pricing methodology in force at the valuation point. |
| **LowerBoundExclusive** | **decimal** | Required | The tier&#39;s lower bound when the decision was taken. |
| **UpperBoundInclusive** | **decimal?** | Optional | The tier&#39;s upper bound when the decision was taken. Absent for an unbounded tier. |
| **Bps** | **decimal** | Required | The tier&#39;s spread when the decision was taken, in basis points. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PricingMethodologyOverrideTier(
    tierIndex: 0,  // required — The tier&#39;s position, counted from zero, among the outflow tiers for a Bid decision or the inflow tiers for an Offer decision, on the pricing methodology in force at the valuation point.
    lowerBoundExclusive: 0.0d,  // required — The tier&#39;s lower bound when the decision was taken.
    upperBoundInclusive: 0.0d,  // optional — The tier&#39;s upper bound when the decision was taken. Absent for an unbounded tier.
    bps: 0.0d  // required — The tier&#39;s spread when the decision was taken, in basis points.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PricingMethodologyOverrideTier>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

