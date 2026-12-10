# Finbourne.Sdk.Lusid.Model.SecurityOfferConstituent

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **NewInstrument** | [NewInstrument](NewInstrument.md) | Required | *No description available.* |
| **UnitsRatio** | [UnitsRatio](UnitsRatio.md) | Required | *No description available.* |
| **SettlementDate** | **DateTimeOffset** | Required | *No description available.* |
| **MinPieceSize** | **decimal?** | Optional | *No description available.* |
| **MinIncrement** | **decimal?** | Optional | *No description available.* |
| **CostAllocationFactor** | **decimal?** | Optional | Optional. The share of the cost of the old holding that is carried to this constituent, from 0 to 1. Only supported on a BankruptcyEvent. Supply it on every security constituent of the election or on none. Without a cash constituent the factors must add up to 1 (within 0.000001). With a cash constituent the cash share of the cost is 1 minus the sum of the factors. Without it the cost is split by the units each constituent delivers. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SecurityOfferConstituent(
    newInstrument: new NewInstrument(...),  // required
    unitsRatio: new UnitsRatio(...),  // required
    settlementDate: DateTimeOffset.Now,  // required
    minPieceSize: 0.0d,  // optional
    minIncrement: 0.0d,  // optional
    costAllocationFactor: 0.0d  // optional — Optional. The share of the cost of the old holding that is carried to this constituent, from 0 to 1. Only supported on a BankruptcyEvent. Supply it on every security constituent of the election or on none. Without a cash constituent the factors must add up to 1 (within 0.000001). With a cash constituent the cash share of the cost is 1 minus the sum of the factors. Without it the cost is split by the units each constituent delivers.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SecurityOfferConstituent>(json);
```


## Related Models

- [NewInstrument](NewInstrument.md)
- [UnitsRatio](UnitsRatio.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

