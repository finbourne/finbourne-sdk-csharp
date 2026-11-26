# Finbourne.Sdk.Lusid.Model.FacilityPayableLine

A principal line on the facility payable in a Fund's journal.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Date** | **DateTimeOffset** | Required | The line&#39;s activity date. |
| **Principal** | **decimal** | Required | The principal the line puts on the payable: positive for a draw, negative for a repayment. |
| **Currency** | **string** | Required | The currency of the line. |
| **GeneralLedgerAccountCode** | **string** | Optional | The general ledger account the Fund&#39;s posting rules mapped the line to. Absent when no rule mapped it. |
| **TransactionId** | **string** | Required | The transaction that booked the line. |
| **FacilityId** | **string** | Optional | The Facility the transaction names. Absent when it names none. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FacilityPayableLine(
    date: DateTimeOffset.Now,  // required — The line&#39;s activity date.
    principal: 0.0d,  // required — The principal the line puts on the payable: positive for a draw, negative for a repayment.
    currency: "...",  // required — The currency of the line.
    generalLedgerAccountCode: "...",  // optional — The general ledger account the Fund&#39;s posting rules mapped the line to. Absent when no rule mapped it.
    transactionId: "...",  // required — The transaction that booked the line.
    facilityId: "..."  // optional — The Facility the transaction names. Absent when it names none.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FacilityPayableLine>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

