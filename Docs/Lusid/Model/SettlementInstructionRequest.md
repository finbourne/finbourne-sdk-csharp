# Finbourne.Sdk.Lusid.Model.SettlementInstructionRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **SettlementInstructionId** | **string** | Required | The instruction identifier. Unique within the portfolio. |
| **TransactionId** | **string** | Required | The ID for the transaction being instructed. |
| **SettlementCategory** | **string** | Required | A category representing the set of movement types that this instruction applies to. Available values: StockSettlement, CashSettlement, DeferredCashReceipt. |
| **InstructionType** | **string** | Optional | The type of instruction which can be Complete or CancelAutomatic. Complete means that the instruction is intended to completely settle a settlement bucket. CancelAutomatic means that it is intended to cancel Automatic settlement. Available values: Complete, CancelAutomatic, Partial. |
| **InstrumentIdentifiers** | **Dictionary&lt;string, string&gt;** | Required | A set of instrument identifiers that can resolve the settlement instruction to a unique instrument. |
| **ContractualSettlementDate** | **DateTimeOffset?** | Optional | The contractual settlement date. Used to match the instruction to the correct settlement bucket. Required when the portfolio&#39;s settlement method for the instruction&#39;s settlement category is Automatic, or when that category has an override settlement method, whatever value the override returns and whatever the transaction type. An instruction without the date is then refused. The date can be left out only when the settlement method for the category is Instructed and the category has no override settlement method. An instruction of type CancelAutomatic always needs the date, and it must equal the actual settlement date. A date that differs from the transaction&#39;s settlement date is accepted, but the instruction then does not match the settlement bucket and does not settle it. |
| **ActualSettlementDate** | **DateTimeOffset** | Required | The date that settlement takes place. |
| **Units** | **decimal** | Required | The number of units for the instruction. |
| **SubHoldingKeyOverrides** | [Dictionary&lt;string, PerpetualProperty&gt;](PerpetualProperty.md) | Optional | Allows one or more sub-holding keys to be overridden for any movement being settled by an instruction. Providing a key and value will set the sub-holding key to the specified value; Providing a key only will nullify the sub-holding key. Not referenced sub-holding keys will not be impacted.  |
| **CustodianAccountOverride** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **InstructionToPortfolioRate** | **decimal?** | Optional | The exchange rate between the Settlement Instruction and Portfolio. |
| **SettlementInLieu** | [SettlementInLieu](SettlementInLieu.md) | Optional | *No description available.* |
| **Properties** | [List&lt;PerpetualProperty&gt;](PerpetualProperty.md) | Optional | A list of unique settlement instruction properties and associated values to store for the instruction. Each property must be from the &#39;SettlementInstruction&#39; domain. |
| **ApplyTolerance** | **bool?** | Optional | Whether the portfolio&#39;s settlement tolerance may be applied to this instruction. If not provided, a new instruction defaults to true and an existing instruction keeps its current value. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SettlementInstructionRequest(
    settlementInstructionId: "...",  // required — The instruction identifier. Unique within the portfolio.
    transactionId: "...",  // required — The ID for the transaction being instructed.
    settlementCategory: "...",  // required — A category representing the set of movement types that this instruction applies to. Available values: StockSettlement, CashSettlement, DeferredCashReceipt.
    instructionType: "...",  // optional — The type of instruction which can be Complete or CancelAutomatic. Complete means that the instruction is intended to completely settle a settlement bucket. CancelAutomatic means that it is intended to cancel Automatic settlement. Available values: Complete, CancelAutomatic, Partial.
    instrumentIdentifiers: ,  // required — A set of instrument identifiers that can resolve the settlement instruction to a unique instrument.
    contractualSettlementDate: DateTimeOffset.Now,  // optional — The contractual settlement date. Used to match the instruction to the correct settlement bucket. Required when the portfolio&#39;s settlement method for the instruction&#39;s settlement category is Automatic, or when that category has an override settlement method, whatever value the override returns and whatever the transaction type. An instruction without the date is then refused. The date can be left out only when the settlement method for the category is Instructed and the category has no override settlement method. An instruction of type CancelAutomatic always needs the date, and it must equal the actual settlement date. A date that differs from the transaction&#39;s settlement date is accepted, but the instruction then does not match the settlement bucket and does not settle it.
    actualSettlementDate: DateTimeOffset.Now,  // required — The date that settlement takes place.
    units: 0.0d,  // required — The number of units for the instruction.
    subHoldingKeyOverrides: new PerpetualProperty(...),  // optional — Allows one or more sub-holding keys to be overridden for any movement being settled by an instruction. Providing a key and value will set the sub-holding key to the specified value; Providing a key only will nullify the sub-holding key. Not referenced sub-holding keys will not be impacted. 
    custodianAccountOverride: new ResourceId(...),  // optional
    instructionToPortfolioRate: 0.0d,  // optional — The exchange rate between the Settlement Instruction and Portfolio.
    settlementInLieu: new SettlementInLieu(...),  // optional
    properties: new List<PerpetualProperty>(),  // optional — A list of unique settlement instruction properties and associated values to store for the instruction. Each property must be from the &#39;SettlementInstruction&#39; domain.
    applyTolerance: true  // optional — Whether the portfolio&#39;s settlement tolerance may be applied to this instruction. If not provided, a new instruction defaults to true and an existing instruction keeps its current value.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SettlementInstructionRequest>(json);
```

- [PerpetualProperty](PerpetualProperty.md) — used in `SubHoldingKeyOverrides`
- [ResourceId](ResourceId.md)
- [SettlementInLieu](SettlementInLieu.md)
- [PerpetualProperty](PerpetualProperty.md) — used in `Properties`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

