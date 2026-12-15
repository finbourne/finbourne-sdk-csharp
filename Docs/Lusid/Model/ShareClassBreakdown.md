# Finbourne.Sdk.Lusid.Model.ShareClassBreakdown

The Valuation Point Data for a Share Class on a specified date.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **BackOut** | [Dictionary&lt;string, ShareClassAmount&gt;](ShareClassAmount.md) | Required | Bucket of detail for the Valuation Point where data points have been &#39;backed out&#39;. |
| **Dealing** | [ShareClassDealingBreakdown](ShareClassDealingBreakdown.md) | Required | *No description available.* |
| **PnL** | [ShareClassPnlBreakdown](ShareClassPnlBreakdown.md) | Required | *No description available.* |
| **Gav** | [ShareClassAmount](ShareClassAmount.md) | Required | *No description available.* |
| **Fees** | [Dictionary&lt;string, FeeAccrual&gt;](FeeAccrual.md) | Required | Bucket of detail for any &#39;Fees&#39; that have been charged in the selected period. |
| **Nav** | [ShareClassAmount](ShareClassAmount.md) | Required | *No description available.* |
| **Unitisation** | [UnitisationData](UnitisationData.md) | Optional | *No description available.* |
| **Miscellaneous** | [Dictionary&lt;string, ShareClassAmount&gt;](ShareClassAmount.md) | Optional | Not used directly by the LUSID engines but serves as a holding area for any custom derived data points that may be useful in, for example, fee calculations). |
| **ShareClassToFundFxRate** | **decimal** | Required | The fx rate from the Share Class currency to the fund currency at this valuation point. |
| **CapitalRatio** | **decimal** | Required | The proportion of the fund&#39;s non-class-specific P&amp;L apportioned to this share class. Sums to 1 across the fund&#39;s share classes. |
| **PreviousShareClassBreakdown** | [PreviousShareClassBreakdown](PreviousShareClassBreakdown.md) | Required | *No description available.* |
| **SeriesBreakdowns** | [List&lt;SeriesBreakdown&gt;](SeriesBreakdown.md) | Optional | The share class NAV split across the series within the share class, one entry per series. Empty for a share class without series. |
| **NavInMinorUnits** | **decimal?** | Optional | The share class NAV in the minor units of the fund&#39;s currency, for display and reporting. The figures of a fund&#39;s share classes are shared so that they add up to the fund NAV. Prices, the next valuation point&#39;s opening NAV and holding funds are worked out from the NAV, which is not rounded, and never from this figure. Absent on a valuation point stored before this figure was. |
| **Closure** | [ShareClassClosure](ShareClassClosure.md) | Optional | *No description available.* |
| **ApportionedClosureResidual** | [ShareClassAmount](ShareClassAmount.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ShareClassBreakdown(
    backOut: new ShareClassAmount(...),  // required — Bucket of detail for the Valuation Point where data points have been &#39;backed out&#39;.
    dealing: new ShareClassDealingBreakdown(...),  // required
    pnL: new ShareClassPnlBreakdown(...),  // required
    gav: new ShareClassAmount(...),  // required
    fees: new FeeAccrual(...),  // required — Bucket of detail for any &#39;Fees&#39; that have been charged in the selected period.
    nav: new ShareClassAmount(...),  // required
    unitisation: new UnitisationData(...),  // optional
    miscellaneous: new ShareClassAmount(...),  // optional — Not used directly by the LUSID engines but serves as a holding area for any custom derived data points that may be useful in, for example, fee calculations).
    shareClassToFundFxRate: 0.0d,  // required — The fx rate from the Share Class currency to the fund currency at this valuation point.
    capitalRatio: 0.0d,  // required — The proportion of the fund&#39;s non-class-specific P&amp;L apportioned to this share class. Sums to 1 across the fund&#39;s share classes.
    previousShareClassBreakdown: new PreviousShareClassBreakdown(...),  // required
    seriesBreakdowns: new List<SeriesBreakdown>(),  // optional — The share class NAV split across the series within the share class, one entry per series. Empty for a share class without series.
    navInMinorUnits: 0.0d,  // optional — The share class NAV in the minor units of the fund&#39;s currency, for display and reporting. The figures of a fund&#39;s share classes are shared so that they add up to the fund NAV. Prices, the next valuation point&#39;s opening NAV and holding funds are worked out from the NAV, which is not rounded, and never from this figure. Absent on a valuation point stored before this figure was.
    closure: new ShareClassClosure(...),  // optional
    apportionedClosureResidual: new ShareClassAmount(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ShareClassBreakdown>(json);
```


## Related Models

- [ShareClassAmount](ShareClassAmount.md) — used in `BackOut`
- [ShareClassDealingBreakdown](ShareClassDealingBreakdown.md)
- [ShareClassPnlBreakdown](ShareClassPnlBreakdown.md)
- [ShareClassAmount](ShareClassAmount.md)
- [FeeAccrual](FeeAccrual.md) — used in `Fees`
- [ShareClassAmount](ShareClassAmount.md)
- [UnitisationData](UnitisationData.md)
- [ShareClassAmount](ShareClassAmount.md) — used in `Miscellaneous`
- [PreviousShareClassBreakdown](PreviousShareClassBreakdown.md)
- [SeriesBreakdown](SeriesBreakdown.md) — used in `SeriesBreakdowns`
- [ShareClassClosure](ShareClassClosure.md)
- [ShareClassAmount](ShareClassAmount.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

