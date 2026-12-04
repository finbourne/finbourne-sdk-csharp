# Finbourne.Sdk.Lusid.Model.AllocationReceivable

One investor's position on a booked capital call, on one register.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InvestorRecordId** | **string** | Optional | The investor record. |
| **Called** | **decimal** | Optional | What the investor record was called for. |
| **Received** | **decimal** | Optional | What has been received and applied so far. |
| **Outstanding** | **decimal** | Optional | What is still owed. Never negative: an overpayment becomes a refund payable instead. |
| **DaysPastDue** | **int** | Optional | How many days past the due date the outstanding amount is, or zero when not yet due or nothing is owed. |
| **Bucket** | **string** | Optional | The ageing bucket: Current, 1-30, 31-60, 61-90 or 90+. |
| **Portfolio** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **Side** | **string** | Optional | Whether the record owes on its own line (LP) or as a feeder&#39;s roll-up on the master (ROLLUP). |
| **RefundPayable** | **decimal** | Optional | What the fund still owes the investor record back: receipts beyond what it owed, less the refunds paid out. Zero once the event is reversed, when the reversal&#39;s own refund takes over. |
| **Defaulted** | **decimal** | Optional | What a booked Default on the call moved to the defaulted state: still owed by the investor record, but no longer counted in outstanding as capital the fund expects. The general ledger does not move. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationReceivable(
    investorRecordId: "...",  // optional — The investor record.
    called: 0.0d,  // optional — What the investor record was called for.
    received: 0.0d,  // optional — What has been received and applied so far.
    outstanding: 0.0d,  // optional — What is still owed. Never negative: an overpayment becomes a refund payable instead.
    daysPastDue: 0,  // optional — How many days past the due date the outstanding amount is, or zero when not yet due or nothing is owed.
    bucket: "...",  // optional — The ageing bucket: Current, 1-30, 31-60, 61-90 or 90+.
    portfolio: new ResourceId(...),  // optional
    side: "...",  // optional — Whether the record owes on its own line (LP) or as a feeder&#39;s roll-up on the master (ROLLUP).
    refundPayable: 0.0d,  // optional — What the fund still owes the investor record back: receipts beyond what it owed, less the refunds paid out. Zero once the event is reversed, when the reversal&#39;s own refund takes over.
    defaulted: 0.0d  // optional — What a booked Default on the call moved to the defaulted state: still owed by the investor record, but no longer counted in outstanding as capital the fund expects. The general ledger does not move.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationReceivable>(json);
```

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

