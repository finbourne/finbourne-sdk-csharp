# Finbourne.Sdk.Lusid.Model.AllocationEventNoticeTransfer

The transfer a notice reports, from the leg the partner is on: the other party to the leg, the lines the  interest moves between, the fraction and the terms.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **CounterpartyInvestorRecordId** | **string** | Optional | The investor record on the other side of the leg: the transferor on the transferee&#39;s notice, the transferee on the transferor&#39;s. Absent when the register does not say who holds the source line. |
| **FromLineId** | **string** | Required | The register line the interest moves from. |
| **ToLineId** | **string** | Required | The register line the interest moves to. |
| **Fraction** | **decimal** | Required | The fraction of the source line transferred. |
| **PnlSplit** | **string** | Required | How the period&#39;s profit and loss is split around the transfer date: InterimClose or DailyProration. |
| **Consideration** | [AllocationEventTransferConsideration](AllocationEventTransferConsideration.md) | Optional | *No description available.* |
| **ConsentReference** | **string** | Optional | A reference to the consent obtained for the transfer, when one was. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventNoticeTransfer(
    counterpartyInvestorRecordId: "...",  // optional — The investor record on the other side of the leg: the transferor on the transferee&#39;s notice, the transferee on the transferor&#39;s. Absent when the register does not say who holds the source line.
    fromLineId: "...",  // required — The register line the interest moves from.
    toLineId: "...",  // required — The register line the interest moves to.
    fraction: 0.0d,  // required — The fraction of the source line transferred.
    pnlSplit: "...",  // required — How the period&#39;s profit and loss is split around the transfer date: InterimClose or DailyProration.
    consideration: new AllocationEventTransferConsideration(...),  // optional
    consentReference: "..."  // optional — A reference to the consent obtained for the transfer, when one was.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventNoticeTransfer>(json);
```

- [AllocationEventTransferConsideration](AllocationEventTransferConsideration.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

