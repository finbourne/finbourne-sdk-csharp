# Finbourne.Sdk.Lusid.Model.SwingSpreadApplied

The stored spread applied to a share class's baseline price and the tier it came from.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Bps** | **decimal** | Required | The spread applied, in basis points. |
| **TierMatched** | [SwingSpreadTierBounds](SwingSpreadTierBounds.md) | Required | *No description available.* |
| **Measure** | **decimal?** | Optional | For a DilutionOfNav basis, the dilution of NAV the tier was matched on, as a percentage of the previous valuation point&#39;s NAV. Absent for the other bases, whose measure is the audit&#39;s netCashflow or netCashflowPctOfNav, and under an override that chose its tier. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SwingSpreadApplied(
    bps: 0.0d,  // required — The spread applied, in basis points.
    tierMatched: new SwingSpreadTierBounds(...),  // required
    measure: 0.0d  // optional — For a DilutionOfNav basis, the dilution of NAV the tier was matched on, as a percentage of the previous valuation point&#39;s NAV. Absent for the other bases, whose measure is the audit&#39;s netCashflow or netCashflowPctOfNav, and under an override that chose its tier.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SwingSpreadApplied>(json);
```

- [SwingSpreadTierBounds](SwingSpreadTierBounds.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

