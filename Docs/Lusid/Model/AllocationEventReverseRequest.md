# Finbourne.Sdk.Lusid.Model.AllocationEventReverseRequest

The request used to reverse a booked Allocation Event: why, and when the mirror postings are dated.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Reason** | **string** | Required | Why the booked event is being reversed. |
| **EffectiveAt** | **DateTimeOffset?** | Optional | The date to post the mirror entries at. Defaults to the original event date unless that period is closed, when it defaults to the current date. |
| **Backdated** | **bool** | Optional | Whether to post the mirror entries at the original event date even when that period is closed. Defaults to false. |
| **ReceiptReference** | **string** | Optional | The reference, or posting id, of a cure receipt on the event to reverse instead of the event: the defaulter&#39;s receipt against its defaulted receivable. Its cash becomes a refund payable to the defaulter and the Default&#39;s defaulted receivable and overcall are restored. Refused while a refund payment the cure gave rise to stands. |
| **RefundPaymentReference** | **string** | Optional | The reference of a refund payment on the event to reverse instead of the event: the refund becomes payable again and its cash comes back into the books. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventReverseRequest(
    reason: "...",  // required — Why the booked event is being reversed.
    effectiveAt: DateTimeOffset.Now,  // optional — The date to post the mirror entries at. Defaults to the original event date unless that period is closed, when it defaults to the current date.
    backdated: true,  // optional — Whether to post the mirror entries at the original event date even when that period is closed. Defaults to false.
    receiptReference: "...",  // optional — The reference, or posting id, of a cure receipt on the event to reverse instead of the event: the defaulter&#39;s receipt against its defaulted receivable. Its cash becomes a refund payable to the defaulter and the Default&#39;s defaulted receivable and overcall are restored. Refused while a refund payment the cure gave rise to stands.
    refundPaymentReference: "..."  // optional — The reference of a refund payment on the event to reverse instead of the event: the refund becomes payable again and its cash comes back into the books.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventReverseRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

