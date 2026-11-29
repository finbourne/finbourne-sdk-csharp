# Finbourne.Sdk.Lusid.Model.ManagementFeeRequest

The request to calculate a period's management fee for the partners of a partnership fund.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PeriodStart** | **DateTimeOffset** | Required | The start of the fee period, exclusive. |
| **PeriodEnd** | **DateTimeOffset** | Required | The end of the fee period, inclusive. |
| **Basis** | **string** | Optional | The capital base the fee is charged on. Available values: Auto, CommittedCapital, InvestedCapital. Auto charges on committed capital until the investment period ends and on invested capital after. |
| **Offsets** | [List&lt;ManagementFeeOffset&gt;](ManagementFeeOffset.md) | Optional | Fee income received by the manager that offsets the management fee. A run with an offset is refused when the partners bearing a fee in the period are charged in more than one currency. |
| **Book** | **bool** | Optional | When true, the net fee per partner is booked. |
| **Prepaid** | **bool** | Optional | When true with book, the period&#39;s fee is booked in advance: the fund prepays each partner&#39;s gross fee per component against the fee payable at the period&#39;s start, and the partnership ledger is not charged. Offsets are not prepaid. Fee runs accruing inside the period then charge the fee against the prepayment, up to its balance and at the prepayment&#39;s rate, and any excess against the payable; an offset arising inside the period reduces the payable, and any part of it above the payable is booked as a receivable from the manager. Defaults to false. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ManagementFeeRequest(
    periodStart: DateTimeOffset.Now,  // required — The start of the fee period, exclusive.
    periodEnd: DateTimeOffset.Now,  // required — The end of the fee period, inclusive.
    basis: "...",  // optional — The capital base the fee is charged on. Available values: Auto, CommittedCapital, InvestedCapital. Auto charges on committed capital until the investment period ends and on invested capital after.
    offsets: new List<ManagementFeeOffset>(),  // optional — Fee income received by the manager that offsets the management fee. A run with an offset is refused when the partners bearing a fee in the period are charged in more than one currency.
    book: true,  // optional — When true, the net fee per partner is booked.
    prepaid: true  // optional — When true with book, the period&#39;s fee is booked in advance: the fund prepays each partner&#39;s gross fee per component against the fee payable at the period&#39;s start, and the partnership ledger is not charged. Offsets are not prepaid. Fee runs accruing inside the period then charge the fee against the prepayment, up to its balance and at the prepayment&#39;s rate, and any excess against the payable; an offset arising inside the period reduces the payable, and any part of it above the payable is booked as a receivable from the manager. Defaults to false.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ManagementFeeRequest>(json);
```

- [ManagementFeeOffset](ManagementFeeOffset.md) — used in `Offsets`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

