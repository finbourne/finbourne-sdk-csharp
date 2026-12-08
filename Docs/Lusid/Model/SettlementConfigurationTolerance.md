# Finbourne.Sdk.Lusid.Model.SettlementConfigurationTolerance

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **AbsoluteAmount** | **decimal?** | Optional | The largest difference tolerated, as an amount in the settlement currency. Must not be negative. |
| **Percentage** | **decimal?** | Optional | The largest difference tolerated, as a fraction of the amount due, so that 0.0001 is 0.01%. Must be between 0 and 1. |
| **DifferenceMovementName** | **string** | Optional | The movement name on the journal entry line that books a difference within the tolerance. Required if either the absolute amount or the percentage is greater than zero. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SettlementConfigurationTolerance(
    absoluteAmount: 0.0d,  // optional — The largest difference tolerated, as an amount in the settlement currency. Must not be negative.
    percentage: 0.0d,  // optional — The largest difference tolerated, as a fraction of the amount due, so that 0.0001 is 0.01%. Must be between 0 and 1.
    differenceMovementName: "..."  // optional — The movement name on the journal entry line that books a difference within the tolerance. Required if either the absolute amount or the percentage is greater than zero.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SettlementConfigurationTolerance>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

