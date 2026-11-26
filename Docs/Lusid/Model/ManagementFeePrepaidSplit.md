# Finbourne.Sdk.Lusid.Model.ManagementFeePrepaidSplit

One partner line's prepaid management fee period, as a re-split found it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PrepaidRunId** | **string** | Required | The fee run that prepaid the period. |
| **InvestorRecordId** | **string** | Required | The investor record the fee belongs to. |
| **CommitmentLineId** | **string** | Required | The partner&#39;s register line. |
| **PeriodStart** | **DateTimeOffset** | Required | The start of the prepaid period, exclusive. |
| **PeriodEnd** | **DateTimeOffset** | Required | The end of the prepaid period, inclusive. |
| **WasStale** | **bool** | Required | Whether the split the fund&#39;s books held between the fee payable and the receivable from the manager was out of date: deriving it again from the prepayment, the accruals and the payments to the manager changed it. |
| **IsCurrent** | **bool** | Required | Whether the split the fund&#39;s books now hold is the one derived from the period&#39;s prepayment, accruals and payments to the manager. False only on a dry run over an out of date split. |
| **PaymentTransactionIds** | **List&lt;string&gt;** | Required | The payments to the manager in the period booked or amended since its split was last derived. A cancelled payment cannot be named. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ManagementFeePrepaidSplit(
    prepaidRunId: "...",  // required — The fee run that prepaid the period.
    investorRecordId: "...",  // required — The investor record the fee belongs to.
    commitmentLineId: "...",  // required — The partner&#39;s register line.
    periodStart: DateTimeOffset.Now,  // required — The start of the prepaid period, exclusive.
    periodEnd: DateTimeOffset.Now,  // required — The end of the prepaid period, inclusive.
    wasStale: true,  // required — Whether the split the fund&#39;s books held between the fee payable and the receivable from the manager was out of date: deriving it again from the prepayment, the accruals and the payments to the manager changed it.
    isCurrent: true,  // required — Whether the split the fund&#39;s books now hold is the one derived from the period&#39;s prepayment, accruals and payments to the manager. False only on a dry run over an out of date split.
    paymentTransactionIds:   // required — The payments to the manager in the period booked or amended since its split was last derived. A cancelled payment cannot be named.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ManagementFeePrepaidSplit>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

