# Finbourne.Sdk.Lusid.Model.TaxLateChangeImpact

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **TaxPeriod** | [TaxAccountingPeriod](TaxAccountingPeriod.md) | Required | *No description available.* |
| **ReturnStatus** | **string** | Required | The status of the period&#39;s tax return at asAt. A return has late changes only once it is Final. Available values: Draft, Prepared, Reviewed, SignedOff, Final. |
| **FinalAsAt** | **DateTimeOffset?** | Optional | The asAt the return went Final, which the tax records are compared from. Absent when the return is not Final, in which case nothing is compared. |
| **AsAt** | **DateTimeOffset** | Required | The asAt the tax records as they stand were read at. |
| **HasLateChanges** | **bool** | Required | Whether any item of the tax records changed, or any transaction or instrument event that can reach them was written, since the return went Final. |
| **ImpactDigest** | **string** | Optional | Identifies the late changes found: two reads that find the same changed items and the same late transactions give the same digest, whatever asAt each was made at. Absent when the return is not Final. |
| **Acknowledged** | **bool** | Required | Whether the late changes this digest identifies have been acknowledged: true when the latest acknowledgement recorded by asAt is of this digest. It goes back to false when the period&#39;s records change again. |
| **Figures** | [List&lt;TaxLateChangeFigure&gt;](TaxLateChangeFigure.md) | Required | The headline figures of the return as it was finalised and as it stands. Empty when the return is not Final. |
| **ChangedItemCounts** | [List&lt;TaxLateChangeItemCount&gt;](TaxLateChangeItemCount.md) | Required | The number of changed items at each level of the tax records. Empty when the return is not Final. |
| **ProvisionsCompared** | **bool** | Required | Whether the provisions are among the items compared. False where the provisions of more than 12 valuation points would have to be computed again, in which case the other levels are still compared. |
| **LateTransactions** | [List&lt;TaxLateTransaction&gt;](TaxLateTransaction.md) | Required | The transactions of the Fund&#39;s own portfolios, dated on or before the end of the tax period, that were added, amended or cancelled since the return went Final, ordered by portfolio and transaction id. At most 500 are listed. |
| **LateTransactionCount** | **int** | Required | The number of late transactions, however many are listed. |
| **InstrumentEvents** | [List&lt;TaxChangeCause&gt;](TaxChangeCause.md) | Required | The instrument events on instruments the Fund holds or has traded that were created, amended or cancelled since the return went Final. |
| **Corrections** | [TaxLateChangeCorrections](TaxLateChangeCorrections.md) | Required | *No description available.* |
| **Acknowledgements** | [List&lt;TaxLateChangeAcknowledgement&gt;](TaxLateChangeAcknowledgement.md) | Required | The acknowledgements recorded against the return&#39;s late changes by asAt, oldest first. Each is of the late changes as they stood when it was made, which its impactDigest identifies. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxLateChangeImpact(
    taxPeriod: new TaxAccountingPeriod(...),  // required
    returnStatus: "...",  // required — The status of the period&#39;s tax return at asAt. A return has late changes only once it is Final. Available values: Draft, Prepared, Reviewed, SignedOff, Final.
    finalAsAt: DateTimeOffset.Now,  // optional — The asAt the return went Final, which the tax records are compared from. Absent when the return is not Final, in which case nothing is compared.
    asAt: DateTimeOffset.Now,  // required — The asAt the tax records as they stand were read at.
    hasLateChanges: true,  // required — Whether any item of the tax records changed, or any transaction or instrument event that can reach them was written, since the return went Final.
    impactDigest: "...",  // optional — Identifies the late changes found: two reads that find the same changed items and the same late transactions give the same digest, whatever asAt each was made at. Absent when the return is not Final.
    acknowledged: true,  // required — Whether the late changes this digest identifies have been acknowledged: true when the latest acknowledgement recorded by asAt is of this digest. It goes back to false when the period&#39;s records change again.
    figures: new List<TaxLateChangeFigure>(),  // required — The headline figures of the return as it was finalised and as it stands. Empty when the return is not Final.
    changedItemCounts: new List<TaxLateChangeItemCount>(),  // required — The number of changed items at each level of the tax records. Empty when the return is not Final.
    provisionsCompared: true,  // required — Whether the provisions are among the items compared. False where the provisions of more than 12 valuation points would have to be computed again, in which case the other levels are still compared.
    lateTransactions: new List<TaxLateTransaction>(),  // required — The transactions of the Fund&#39;s own portfolios, dated on or before the end of the tax period, that were added, amended or cancelled since the return went Final, ordered by portfolio and transaction id. At most 500 are listed.
    lateTransactionCount: 0,  // required — The number of late transactions, however many are listed.
    instrumentEvents: new List<TaxChangeCause>(),  // required — The instrument events on instruments the Fund holds or has traded that were created, amended or cancelled since the return went Final.
    corrections: new TaxLateChangeCorrections(...),  // required
    acknowledgements: new List<TaxLateChangeAcknowledgement>()  // required — The acknowledgements recorded against the return&#39;s late changes by asAt, oldest first. Each is of the late changes as they stood when it was made, which its impactDigest identifies.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxLateChangeImpact>(json);
```


## Related Models

- [TaxAccountingPeriod](TaxAccountingPeriod.md)
- [TaxLateChangeFigure](TaxLateChangeFigure.md) — used in `Figures`
- [TaxLateChangeItemCount](TaxLateChangeItemCount.md) — used in `ChangedItemCounts`
- [TaxLateTransaction](TaxLateTransaction.md) — used in `LateTransactions`
- [TaxChangeCause](TaxChangeCause.md) — used in `InstrumentEvents`
- [TaxLateChangeCorrections](TaxLateChangeCorrections.md)
- [TaxLateChangeAcknowledgement](TaxLateChangeAcknowledgement.md) — used in `Acknowledgements`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

