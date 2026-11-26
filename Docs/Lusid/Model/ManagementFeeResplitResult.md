# Finbourne.Sdk.Lusid.Model.ManagementFeeResplitResult

What a re-split of a partnership fund's prepaid management fee periods found and wrote.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **FundId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **Periods** | [List&lt;ManagementFeePrepaidSplit&gt;](ManagementFeePrepaidSplit.md) | Required | Every partner line&#39;s prepaid period the re-split read, in date order. |
| **WrittenTransactionIds** | **List&lt;string&gt;** | Required | The fee transactions the re-split wrote in the fund&#39;s own books, new or replaced. Empty on a dry run, and when no split changed. |
| **CancelledTransactionIds** | **List&lt;string&gt;** | Required | The fee transactions the re-split cancelled in the fund&#39;s own books. Empty on a dry run, and when no split changed. |
| **Warnings** | **List&lt;string&gt;** | Optional | What the re-split noticed but did not refuse, each starting with its code: on a dry run each out of date split (FeePrepaidSplitStale), and a payment to the manager in a currency other than the fee&#39;s (FeePaymentCurrencyIgnored). Absent when there is nothing to warn of. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ManagementFeeResplitResult(
    fundId: new ResourceId(...),  // required
    periods: new List<ManagementFeePrepaidSplit>(),  // required — Every partner line&#39;s prepaid period the re-split read, in date order.
    writtenTransactionIds: ,  // required — The fee transactions the re-split wrote in the fund&#39;s own books, new or replaced. Empty on a dry run, and when no split changed.
    cancelledTransactionIds: ,  // required — The fee transactions the re-split cancelled in the fund&#39;s own books. Empty on a dry run, and when no split changed.
    warnings:   // optional — What the re-split noticed but did not refuse, each starting with its code: on a dry run each out of date split (FeePrepaidSplitStale), and a payment to the manager in a currency other than the fee&#39;s (FeePaymentCurrencyIgnored). Absent when there is nothing to warn of.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ManagementFeeResplitResult>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ManagementFeePrepaidSplit](ManagementFeePrepaidSplit.md) — used in `Periods`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

