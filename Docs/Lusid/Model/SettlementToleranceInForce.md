# Finbourne.Sdk.Lusid.Model.SettlementToleranceInForce

The settlement tolerance in force on a settlement leg, and the limit every instruction on the leg is tested against.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Limit** | **decimal** | Optional | The largest difference an instruction may have from the bucket&#39;s open balance and still close the bucket, in the bucket&#39;s settlement currency. For a percentage, the percentage of the bucket&#39;s full contractual amount, or for a strategy-tagged transaction of the full contractual amount of all its splits together, so it does not change as instructions settle part of the bucket. When both limits are set, the lower of the two. Zero when the tolerance allows no difference. The same figure as the thresholdAmount of an instruction&#39;s toleranceOutcome on the bucket, except where transactions share an alternative matching id: an instruction that names the shared id is tested against the limit on their combined amount, while each bucket shows the limit on its own. |
| **Basis** | **string** | Optional | The limit that binds, which is the lower of the two when both are set: &#39;Absolute&#39; or &#39;Percentage&#39;. Available values: Absolute, Percentage. |
| **DifferenceMovementName** | **string** | Optional | The movement name of the journal entry line that books a difference within the tolerance. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SettlementToleranceInForce(
    limit: 0.0d,  // optional — The largest difference an instruction may have from the bucket&#39;s open balance and still close the bucket, in the bucket&#39;s settlement currency. For a percentage, the percentage of the bucket&#39;s full contractual amount, or for a strategy-tagged transaction of the full contractual amount of all its splits together, so it does not change as instructions settle part of the bucket. When both limits are set, the lower of the two. Zero when the tolerance allows no difference. The same figure as the thresholdAmount of an instruction&#39;s toleranceOutcome on the bucket, except where transactions share an alternative matching id: an instruction that names the shared id is tested against the limit on their combined amount, while each bucket shows the limit on its own.
    basis: "...",  // optional — The limit that binds, which is the lower of the two when both are set: &#39;Absolute&#39; or &#39;Percentage&#39;. Available values: Absolute, Percentage.
    differenceMovementName: "..."  // optional — The movement name of the journal entry line that books a difference within the tolerance.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SettlementToleranceInForce>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

