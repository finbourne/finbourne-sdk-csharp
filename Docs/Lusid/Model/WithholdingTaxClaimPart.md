# Finbourne.Sdk.Lusid.Model.WithholdingTaxClaimPart

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **DividendTransactionId** | **string** | Required | The id of the dividend transaction that booked the part. |
| **SubHoldingKeys** | [Dictionary&lt;string, PerpetualProperty&gt;](PerpetualProperty.md) | Optional | The sub-holding keys of the part. |
| **ClaimAmount** | **decimal** | Required | The amount of tax to reclaim on the part, in the claim currency. |
| **BaseAmountAtCreation** | **decimal?** | Optional | The amount of the part in the base currency, at the exchange rate of the dividend&#39;s trade date. Null when the dividend recorded no rate. |
| **BaseOutstandingAtCreation** | **decimal?** | Optional | The amount that the part still owes in the base currency, at the exchange rate of the dividend&#39;s trade date. Null when the dividend recorded no rate. |
| **Status** | **string** | Required | The status of the part. Available values: Open, PartiallyReceived, FullyReceived, WrittenOff. |
| **Received** | **decimal** | Required | The amount received in cash on the part, in the claim currency. |
| **WrittenOff** | **decimal** | Required | The amount written off on the part, in the claim currency. |
| **Outstanding** | **decimal** | Required | The amount that the part still owes, in the claim currency. |
| **InstructionIds** | **List&lt;string&gt;** | Required | The ids of the settlement instructions that settled or wrote off the part, in settlement date order. |
| **CorrectedUpBy** | **decimal?** | Optional | The amount by which a correction raised the part after a write-off or a receipt that states the claim amount at booking, in the claim currency. The booking with the latest settlement date decides, so a later booking that records the corrected claim clears it. A later booking on the whole claim clears it too. Null when no such booking shows a rise that the part still owes. A booking that covers several parts of the claim shows on the claim, not on a part. |
| **Held** | **decimal** | Optional | The cash that the part holds beyond its amount, in the claim currency, with the sign of the claim amount. Zero when it holds none. |
| **OverreceivedBy** | **decimal?** | Optional | The part of the held cash that a correction caused, in the claim currency, with the sign of the claim amount: the amount by which the part is now below the claim amount at booking that a receipt states, up to the held cash. It has no value when no correction caused held cash. A booking that covers several parts of the claim shows on the claim, not on a part. |
| **Windfall** | **decimal** | Optional | The held cash of the part that confirmations took as windfall, in the claim currency, with the sign of the claim amount. Zero when none is confirmed. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxClaimPart(
    dividendTransactionId: "...",  // required — The id of the dividend transaction that booked the part.
    subHoldingKeys: new PerpetualProperty(...),  // optional — The sub-holding keys of the part.
    claimAmount: 0.0d,  // required — The amount of tax to reclaim on the part, in the claim currency.
    baseAmountAtCreation: 0.0d,  // optional — The amount of the part in the base currency, at the exchange rate of the dividend&#39;s trade date. Null when the dividend recorded no rate.
    baseOutstandingAtCreation: 0.0d,  // optional — The amount that the part still owes in the base currency, at the exchange rate of the dividend&#39;s trade date. Null when the dividend recorded no rate.
    status: "...",  // required — The status of the part. Available values: Open, PartiallyReceived, FullyReceived, WrittenOff.
    received: 0.0d,  // required — The amount received in cash on the part, in the claim currency.
    writtenOff: 0.0d,  // required — The amount written off on the part, in the claim currency.
    outstanding: 0.0d,  // required — The amount that the part still owes, in the claim currency.
    instructionIds: ,  // required — The ids of the settlement instructions that settled or wrote off the part, in settlement date order.
    correctedUpBy: 0.0d,  // optional — The amount by which a correction raised the part after a write-off or a receipt that states the claim amount at booking, in the claim currency. The booking with the latest settlement date decides, so a later booking that records the corrected claim clears it. A later booking on the whole claim clears it too. Null when no such booking shows a rise that the part still owes. A booking that covers several parts of the claim shows on the claim, not on a part.
    held: 0.0d,  // optional — The cash that the part holds beyond its amount, in the claim currency, with the sign of the claim amount. Zero when it holds none.
    overreceivedBy: 0.0d,  // optional — The part of the held cash that a correction caused, in the claim currency, with the sign of the claim amount: the amount by which the part is now below the claim amount at booking that a receipt states, up to the held cash. It has no value when no correction caused held cash. A booking that covers several parts of the claim shows on the claim, not on a part.
    windfall: 0.0d  // optional — The held cash of the part that confirmations took as windfall, in the claim currency, with the sign of the claim amount. Zero when none is confirmed.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxClaimPart>(json);
```

- [PerpetualProperty](PerpetualProperty.md) — used in `SubHoldingKeys`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

