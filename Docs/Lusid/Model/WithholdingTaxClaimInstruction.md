# Finbourne.Sdk.Lusid.Model.WithholdingTaxClaimInstruction

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstructionId** | **string** | Required | The id of the settlement instruction. |
| **Kind** | **string** | Required | What the instruction is: Receipt for cash, WriteOff for a write-off, or HeldConfirmation for a confirmation of held cash as windfall. Available values: Receipt, WriteOff, HeldConfirmation. |
| **Amount** | **decimal?** | Optional | The amount that the instruction states, in the claim currency. For a receipt in another currency that states no amount in the claim currency: the amount that LUSID applied to this claim, or null when LUSID did not apply it. |
| **Date** | **DateTimeOffset** | Required | The actual settlement datetime of the instruction. |
| **Status** | **string** | Required | What LUSID did with the instruction: Applied, Rejected when LUSID refused it on the claim, Invalid when LUSID could not put it on the claim, or Inactive when it was cancelled. Available values: Applied, Rejected, Invalid, Inactive. |
| **ProblemCode** | **string** | Optional | Why LUSID did not apply the instruction. Null when the instruction is Applied or Inactive. |
| **ReasonCode** | **string** | Optional | The reason code of a write-off or of a confirmation of held cash. Null for a receipt. |
| **PaidCurrency** | **string** | Optional | The currency of the cash paid, for a receipt in another currency than the claim currency. Null otherwise. |
| **PaidAmount** | **decimal?** | Optional | The cash paid, in the paid currency, for a receipt in another currency than the claim currency. Null otherwise. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxClaimInstruction(
    instructionId: "...",  // required — The id of the settlement instruction.
    kind: "...",  // required — What the instruction is: Receipt for cash, WriteOff for a write-off, or HeldConfirmation for a confirmation of held cash as windfall. Available values: Receipt, WriteOff, HeldConfirmation.
    amount: 0.0d,  // optional — The amount that the instruction states, in the claim currency. For a receipt in another currency that states no amount in the claim currency: the amount that LUSID applied to this claim, or null when LUSID did not apply it.
    date: DateTimeOffset.Now,  // required — The actual settlement datetime of the instruction.
    status: "...",  // required — What LUSID did with the instruction: Applied, Rejected when LUSID refused it on the claim, Invalid when LUSID could not put it on the claim, or Inactive when it was cancelled. Available values: Applied, Rejected, Invalid, Inactive.
    problemCode: "...",  // optional — Why LUSID did not apply the instruction. Null when the instruction is Applied or Inactive.
    reasonCode: "...",  // optional — The reason code of a write-off or of a confirmation of held cash. Null for a receipt.
    paidCurrency: "...",  // optional — The currency of the cash paid, for a receipt in another currency than the claim currency. Null otherwise.
    paidAmount: 0.0d  // optional — The cash paid, in the paid currency, for a receipt in another currency than the claim currency. Null otherwise.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxClaimInstruction>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

