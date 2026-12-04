# Finbourne.Sdk.Lusid.Model.AllocationEventReceipt

One receipt of cash against a booked capital call, as recorded.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InvestorRecordId** | **string** | Optional | The investor record the cash came from. |
| **Amount** | **decimal** | Optional | The cash received, in the event currency after any FX conversion. |
| **ReceiptDate** | **DateTimeOffset** | Optional | The date the cash was received. |
| **Applied** | **decimal** | Optional | How much of the receipt was applied to what the investor owed. |
| **Refund** | **decimal** | Optional | How much of the receipt exceeded what the investor owed and became a refund payable. |
| **PaymentCurrency** | **string** | Optional | The ISO 4217 code of the currency the cash arrived in, when it differs from the event currency. |
| **PaymentFxRate** | **decimal?** | Optional | The rate the payment was converted at, as units of event currency per unit of payment currency. Required with a payment currency. |
| **FxDifference** | **decimal** | Optional | The part of the difference between the payment converted at the notice rate and at the payment rate that the fund did not absorb; positive when the rate moved against the fund. Zero without a notice rate. |
| **BankCharge** | **decimal** | Optional | Any bank charge deducted from the cash before it arrived, in the event currency. |
| **BankChargeBearer** | **string** | Optional | Who bears the bank charge: Partner leaves it outstanding on the investor, Fund books it as a fund expense. Defaults to the map&#39;s policy. |
| **ShortfallWrittenOff** | **decimal** | Optional | Any small shortfall within the map&#39;s tolerance that was written off rather than left outstanding. |
| **PostingId** | **string** | Optional | The identifier of the receipt posting on the investor&#39;s line. |
| **SettledLineId** | **string** | Optional | The register line the receipt settled, as the booking posted it. Written by the booking, not by the caller; absent on a receipt recorded before the line was kept. |
| **Reference** | **string** | Optional | The caller&#39;s reference the receipt was recorded under, as sent. Absent on a receipt sent without one. |
| **Stands** | **bool** | Optional | Whether the receipt still stands. False once it has been reversed, which only a cure is: it then settles nothing. |
| **IsCure** | **bool** | Optional | Whether the receipt cured a defaulted receivable: part of it settled what a Default moved to the defaulted state. |
| **Cured** | **decimal** | Optional | How much of what the receipt applied cured a defaulted receivable; 0 for any other receipt. |
| **ReversedOn** | **DateTimeOffset?** | Optional | The date the receipt&#39;s reversal was posted at, when it has been reversed. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventReceipt(
    investorRecordId: "...",  // optional — The investor record the cash came from.
    amount: 0.0d,  // optional — The cash received, in the event currency after any FX conversion.
    receiptDate: DateTimeOffset.Now,  // optional — The date the cash was received.
    applied: 0.0d,  // optional — How much of the receipt was applied to what the investor owed.
    refund: 0.0d,  // optional — How much of the receipt exceeded what the investor owed and became a refund payable.
    paymentCurrency: "...",  // optional — The ISO 4217 code of the currency the cash arrived in, when it differs from the event currency.
    paymentFxRate: 0.0d,  // optional — The rate the payment was converted at, as units of event currency per unit of payment currency. Required with a payment currency.
    fxDifference: 0.0d,  // optional — The part of the difference between the payment converted at the notice rate and at the payment rate that the fund did not absorb; positive when the rate moved against the fund. Zero without a notice rate.
    bankCharge: 0.0d,  // optional — Any bank charge deducted from the cash before it arrived, in the event currency.
    bankChargeBearer: "...",  // optional — Who bears the bank charge: Partner leaves it outstanding on the investor, Fund books it as a fund expense. Defaults to the map&#39;s policy.
    shortfallWrittenOff: 0.0d,  // optional — Any small shortfall within the map&#39;s tolerance that was written off rather than left outstanding.
    postingId: "...",  // optional — The identifier of the receipt posting on the investor&#39;s line.
    settledLineId: "...",  // optional — The register line the receipt settled, as the booking posted it. Written by the booking, not by the caller; absent on a receipt recorded before the line was kept.
    reference: "...",  // optional — The caller&#39;s reference the receipt was recorded under, as sent. Absent on a receipt sent without one.
    stands: true,  // optional — Whether the receipt still stands. False once it has been reversed, which only a cure is: it then settles nothing.
    isCure: true,  // optional — Whether the receipt cured a defaulted receivable: part of it settled what a Default moved to the defaulted state.
    cured: 0.0d,  // optional — How much of what the receipt applied cured a defaulted receivable; 0 for any other receipt.
    reversedOn: DateTimeOffset.Now  // optional — The date the receipt&#39;s reversal was posted at, when it has been reversed.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventReceipt>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

