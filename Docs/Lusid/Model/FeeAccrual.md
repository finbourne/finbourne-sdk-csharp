# Finbourne.Sdk.Lusid.Model.FeeAccrual

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **EffectiveAt** | **DateTimeOffset** | Required | The effective date for which the fee accrual has been calculated. |
| **Code** | **string** | Required | The code of the fee for which the accrual has been calculated. |
| **Name** | **string** | Required | The name of the fee for which the accrual has been calculated. |
| **CalculationBase** | **decimal** | Optional | The basis the annual accrual derives from: the result of evaluating the fee&#39;s calculation base expression, or the configured annual amount for a fixed-amount fee. |
| **Amount** | **decimal** | Optional | The result of applying the fee to the calculation base, and scaled down to a day. |
| **PreviousAccrual** | **decimal** | Optional | The previous valuation point&#39;s total accrual. |
| **PreviousTotalAccrual** | **decimal** | Optional | The previous valuation point&#39;s total accrual. |
| **TotalAccrual** | **decimal** | Optional | The sum of the PreviousAccrual and Amount. |
| **CapPeriodAccrual** | **decimal** | Optional | The amount accrued so far in the current fee year (from the fee&#39;s AnchorDate), in the fund currency, against which an annual FeeCap is assessed. |
| **FeeCapApplied** | **bool** | Optional | Whether the FeeCap reduced the amount accrued at this valuation point. |
| **FeeFloorApplied** | **bool** | Optional | Whether the FeeFloor raised the amount accrued at this valuation point. |
| **IsPayableDate** | **bool** | Optional | Whether the valuation point&#39;s window, from the day after the previous valuation point to this one, holds one of the fee&#39;s payable dates, set by its PayableFrequency and AnchorDate and rolled by its BusinessDayConvention. |
| **PayableDate** | **DateTimeOffset?** | Optional | The latest payable date of the fee in the valuation point&#39;s window, after business day adjustment. Null when the window holds no payable date. |
| **PayableAmount** | **decimal** | Optional | The accrued balance that became payable at this valuation point: the previous valuation point&#39;s AccruedBalance plus the accrual through the end of the PayableDate, less what the fund&#39;s own transactions tagged with the fee&#39;s code in a Transaction/&lt;fund scope&gt;/FeeCode property deemed payable on or before it. Several payable dates in one window give one combined payable. Never negative: zero when the window holds no payable date, or when the balance due is not positive, as when tagged transactions already deemed more than was due. A share class&#39;s PayableAmount is its share of the fund&#39;s, apportioned by each class&#39;s balance due before deems, so the classes&#39; add up to the fund&#39;s. |
| **AccruedBalance** | **decimal** | Optional | The amount accrued and not yet payable. It resets on a payable date, unlike TotalAccrual, and the total consideration of each of the fund&#39;s transactions in the valuation point&#39;s window tagged with the fee&#39;s code in a Transaction/&lt;fund scope&gt;/FeeCode property comes off it. A negative balance, from deeming more than was due, nets off later accruals before anything is payable again, as a prepaid fee does. |
| **PreviousAccruedBalance** | **decimal** | Optional | The previous valuation point&#39;s AccruedBalance. |
| **CalculationDetails** | [FeeCalculationDetails](FeeCalculationDetails.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FeeAccrual(
    effectiveAt: DateTimeOffset.Now,  // required — The effective date for which the fee accrual has been calculated.
    code: "...",  // required — The code of the fee for which the accrual has been calculated.
    name: "...",  // required — The name of the fee for which the accrual has been calculated.
    calculationBase: 0.0d,  // optional — The basis the annual accrual derives from: the result of evaluating the fee&#39;s calculation base expression, or the configured annual amount for a fixed-amount fee.
    amount: 0.0d,  // optional — The result of applying the fee to the calculation base, and scaled down to a day.
    previousAccrual: 0.0d,  // optional — The previous valuation point&#39;s total accrual.
    previousTotalAccrual: 0.0d,  // optional — The previous valuation point&#39;s total accrual.
    totalAccrual: 0.0d,  // optional — The sum of the PreviousAccrual and Amount.
    capPeriodAccrual: 0.0d,  // optional — The amount accrued so far in the current fee year (from the fee&#39;s AnchorDate), in the fund currency, against which an annual FeeCap is assessed.
    feeCapApplied: true,  // optional — Whether the FeeCap reduced the amount accrued at this valuation point.
    feeFloorApplied: true,  // optional — Whether the FeeFloor raised the amount accrued at this valuation point.
    isPayableDate: true,  // optional — Whether the valuation point&#39;s window, from the day after the previous valuation point to this one, holds one of the fee&#39;s payable dates, set by its PayableFrequency and AnchorDate and rolled by its BusinessDayConvention.
    payableDate: DateTimeOffset.Now,  // optional — The latest payable date of the fee in the valuation point&#39;s window, after business day adjustment. Null when the window holds no payable date.
    payableAmount: 0.0d,  // optional — The accrued balance that became payable at this valuation point: the previous valuation point&#39;s AccruedBalance plus the accrual through the end of the PayableDate, less what the fund&#39;s own transactions tagged with the fee&#39;s code in a Transaction/&lt;fund scope&gt;/FeeCode property deemed payable on or before it. Several payable dates in one window give one combined payable. Never negative: zero when the window holds no payable date, or when the balance due is not positive, as when tagged transactions already deemed more than was due. A share class&#39;s PayableAmount is its share of the fund&#39;s, apportioned by each class&#39;s balance due before deems, so the classes&#39; add up to the fund&#39;s.
    accruedBalance: 0.0d,  // optional — The amount accrued and not yet payable. It resets on a payable date, unlike TotalAccrual, and the total consideration of each of the fund&#39;s transactions in the valuation point&#39;s window tagged with the fee&#39;s code in a Transaction/&lt;fund scope&gt;/FeeCode property comes off it. A negative balance, from deeming more than was due, nets off later accruals before anything is payable again, as a prepaid fee does.
    previousAccruedBalance: 0.0d,  // optional — The previous valuation point&#39;s AccruedBalance.
    calculationDetails: new FeeCalculationDetails(...),  // optional
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FeeAccrual>(json);
```

- [FeeCalculationDetails](FeeCalculationDetails.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

