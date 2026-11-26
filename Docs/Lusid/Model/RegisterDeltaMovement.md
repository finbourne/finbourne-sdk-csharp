# Finbourne.Sdk.Lusid.Model.RegisterDeltaMovement

A register balance delta one of a transaction type's movements carries, as the engine books it, named by that movement.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Key** | **string** | Required | The holding property key of the register balance, for example PaidInCapital or UncalledCommitment. |
| **Direction** | **string** | Required | The direction the balance moves in when the type is booked, the movement&#39;s own direction folded into the delta&#39;s. Available values: Increase, Decrease. |
| **Source** | **string** | Required | The movement figure the delta moves the balance by. Available values: Amount, Units, PortfolioAmount, ProportionOfBalance, PortfolioAmountAtAverageRate. |
| **MovementName** | **string** | Optional | The name of the movement that carries the delta. |
| **Side** | **string** | Required | The side of the movement that carries the delta. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RegisterDeltaMovement(
    key: "...",  // required — The holding property key of the register balance, for example PaidInCapital or UncalledCommitment.
    direction: "...",  // required — The direction the balance moves in when the type is booked, the movement&#39;s own direction folded into the delta&#39;s. Available values: Increase, Decrease.
    source: "...",  // required — The movement figure the delta moves the balance by. Available values: Amount, Units, PortfolioAmount, ProportionOfBalance, PortfolioAmountAtAverageRate.
    movementName: "...",  // optional — The name of the movement that carries the delta.
    side: "..."  // required — The side of the movement that carries the delta.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RegisterDeltaMovement>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

