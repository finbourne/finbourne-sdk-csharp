# Finbourne.Sdk.Lusid.Model.WithholdingTaxClaimInstructionCorrection

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstructionId** | **string** | Required | The id of the settlement instruction. |
| **Kind** | **string** | Required | What the instruction is after the write: Receipt for cash, WriteOff for a write-off, or HeldConfirmation for a confirmation of held cash as windfall. For a deletion: what it was before. Available values: Receipt, WriteOff, HeldConfirmation. |
| **Type** | **string** | Required | What the write changed: AmountChanged, DateChanged, Cancelled, Reactivated when a cancelled instruction was made active again, Deleted when the instruction was deleted or a write put it on another transaction or another claim, Rebooked when it was booked on the claim again after that, or KindChanged when it became a receipt, a write-off or a confirmation of held cash. Available values: AmountChanged, DateChanged, Cancelled, Reactivated, Deleted, Rebooked, KindChanged. |
| **ModifiedAsAt** | **DateTimeOffset** | Required | The asAt datetime at which the write was entered. |
| **AmountBefore** | **decimal?** | Optional | For AmountChanged and Deleted: the amount that the instruction stated before the write, in the claim currency. Null when it stated none, and for any other type. |
| **AmountAfter** | **decimal?** | Optional | For AmountChanged and Rebooked: the amount that the instruction states after the write, in the claim currency. Null when it states none, and for any other type. |
| **DateBefore** | **DateTimeOffset?** | Optional | For DateChanged and Deleted: the actual settlement datetime of the instruction before the write. Null for any other type. |
| **DateAfter** | **DateTimeOffset?** | Optional | For DateChanged and Rebooked: the actual settlement datetime of the instruction after the write. Null for any other type. |
| **KindBefore** | **string** | Optional | For KindChanged: what the instruction was before the write. Kind then gives what it is after. Null for any other type. Available values: Receipt, WriteOff, HeldConfirmation. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxClaimInstructionCorrection(
    instructionId: "...",  // required — The id of the settlement instruction.
    kind: "...",  // required — What the instruction is after the write: Receipt for cash, WriteOff for a write-off, or HeldConfirmation for a confirmation of held cash as windfall. For a deletion: what it was before. Available values: Receipt, WriteOff, HeldConfirmation.
    type: "...",  // required — What the write changed: AmountChanged, DateChanged, Cancelled, Reactivated when a cancelled instruction was made active again, Deleted when the instruction was deleted or a write put it on another transaction or another claim, Rebooked when it was booked on the claim again after that, or KindChanged when it became a receipt, a write-off or a confirmation of held cash. Available values: AmountChanged, DateChanged, Cancelled, Reactivated, Deleted, Rebooked, KindChanged.
    modifiedAsAt: DateTimeOffset.Now,  // required — The asAt datetime at which the write was entered.
    amountBefore: 0.0d,  // optional — For AmountChanged and Deleted: the amount that the instruction stated before the write, in the claim currency. Null when it stated none, and for any other type.
    amountAfter: 0.0d,  // optional — For AmountChanged and Rebooked: the amount that the instruction states after the write, in the claim currency. Null when it states none, and for any other type.
    dateBefore: DateTimeOffset.Now,  // optional — For DateChanged and Deleted: the actual settlement datetime of the instruction before the write. Null for any other type.
    dateAfter: DateTimeOffset.Now,  // optional — For DateChanged and Rebooked: the actual settlement datetime of the instruction after the write. Null for any other type.
    kindBefore: "..."  // optional — For KindChanged: what the instruction was before the write. Kind then gives what it is after. Null for any other type. Available values: Receipt, WriteOff, HeldConfirmation.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxClaimInstructionCorrection>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

