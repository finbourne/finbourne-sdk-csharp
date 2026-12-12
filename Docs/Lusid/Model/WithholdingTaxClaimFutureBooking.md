# Finbourne.Sdk.Lusid.Model.WithholdingTaxClaimFutureBooking

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstructionId** | **string** | Required | The id of the settlement instruction that is the booking. |
| **Kind** | **string** | Required | What the booking is: Receipt for cash, WriteOff for a write-off, or HeldConfirmation for a confirmation of held cash as windfall. Available values: Receipt, WriteOff, HeldConfirmation. |
| **Amount** | **decimal?** | Optional | The booked amount in the claim currency, with the sign of the instruction. Null when a receipt in another currency states no amount in the claim currency. |
| **Date** | **DateTimeOffset** | Required | The actual settlement datetime of the booking. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxClaimFutureBooking(
    instructionId: "...",  // required — The id of the settlement instruction that is the booking.
    kind: "...",  // required — What the booking is: Receipt for cash, WriteOff for a write-off, or HeldConfirmation for a confirmation of held cash as windfall. Available values: Receipt, WriteOff, HeldConfirmation.
    amount: 0.0d,  // optional — The booked amount in the claim currency, with the sign of the instruction. Null when a receipt in another currency states no amount in the claim currency.
    date: DateTimeOffset.Now  // required — The actual settlement datetime of the booking.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxClaimFutureBooking>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

