# Finbourne.Sdk.Lusid.Model.ManagementFeeResult

The outcome of a management fee calculation.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **FundId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **PeriodStart** | **DateTimeOffset** | Required | The start of the fee period, exclusive. |
| **PeriodEnd** | **DateTimeOffset** | Required | The end of the fee period, inclusive. |
| **Basis** | **string** | Required | The capital base the fee is charged on. Available values: Auto, CommittedCapital, InvestedCapital. Auto charges on committed capital until the investment period ends and on invested capital after. |
| **Lines** | [List&lt;ManagementFeeLine&gt;](ManagementFeeLine.md) | Required | The fee per partner. |
| **Totals** | [ManagementFeeTotals](ManagementFeeTotals.md) | Optional | *No description available.* |
| **BookedTransactionIds** | **List&lt;string&gt;** | Required | The identifiers of the transactions booked, if any. |
| **FundTransactionIds** | **List&lt;string&gt;** | Optional | The identifiers of the fee transactions the run holds in the fund&#39;s own books, one per partner and fee component, when the run was booked. |
| **Warnings** | **List&lt;string&gt;** | Optional | What booking the run noticed but did not refuse, each starting with its code, for example a payment to the manager on the fee payable in a currency other than the fee&#39;s, which settles none of the payable an offset is set against (FeePaymentCurrencyIgnored), or a prepaid period in the year to the run&#39;s period end whose split between the fee payable and the receivable from the manager is out of date, because a payment to the manager was booked, amended or cancelled since it was derived (FeePrepaidSplitStale): its balances are provisional until the period is re-split. Absent when there is nothing to warn of. |
| **TotalsByCurrency** | [List&lt;ManagementFeeCurrencyTotals&gt;](ManagementFeeCurrencyTotals.md) | Optional | The totals per currency the partners are charged the fee in, on every run, whether they are charged in one currency or several. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ManagementFeeResult(
    fundId: new ResourceId(...),  // required
    periodStart: DateTimeOffset.Now,  // required — The start of the fee period, exclusive.
    periodEnd: DateTimeOffset.Now,  // required — The end of the fee period, inclusive.
    basis: "...",  // required — The capital base the fee is charged on. Available values: Auto, CommittedCapital, InvestedCapital. Auto charges on committed capital until the investment period ends and on invested capital after.
    lines: new List<ManagementFeeLine>(),  // required — The fee per partner.
    totals: new ManagementFeeTotals(...),  // optional
    bookedTransactionIds: ,  // required — The identifiers of the transactions booked, if any.
    fundTransactionIds: ,  // optional — The identifiers of the fee transactions the run holds in the fund&#39;s own books, one per partner and fee component, when the run was booked.
    warnings: ,  // optional — What booking the run noticed but did not refuse, each starting with its code, for example a payment to the manager on the fee payable in a currency other than the fee&#39;s, which settles none of the payable an offset is set against (FeePaymentCurrencyIgnored), or a prepaid period in the year to the run&#39;s period end whose split between the fee payable and the receivable from the manager is out of date, because a payment to the manager was booked, amended or cancelled since it was derived (FeePrepaidSplitStale): its balances are provisional until the period is re-split. Absent when there is nothing to warn of.
    totalsByCurrency: new List<ManagementFeeCurrencyTotals>()  // optional — The totals per currency the partners are charged the fee in, on every run, whether they are charged in one currency or several.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ManagementFeeResult>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ManagementFeeLine](ManagementFeeLine.md) — used in `Lines`
- [ManagementFeeTotals](ManagementFeeTotals.md)
- [ManagementFeeCurrencyTotals](ManagementFeeCurrencyTotals.md) — used in `TotalsByCurrency`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

