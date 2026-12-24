# Finbourne.Sdk.Lusid.Model.TargetTaxLot

Used to specify holdings target amounts at the tax-lot level
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Units** | **decimal** | Required | The number of units of the instrument in this tax-lot. |
| **Cost** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **PortfolioCost** | **decimal?** | Optional | The total cost of the tax-lot in the transaction portfolio&#39;s base currency. |
| **Price** | **decimal?** | Optional | The purchase price of each unit of the instrument held in this tax-lot. This forms part of the unique key required for multiple tax-lots. |
| **PurchaseDate** | **DateTimeOffset?** | Optional | The purchase date of this tax-lot. This forms part of the unique key required for multiple tax-lots. |
| **SettlementDate** | **DateTimeOffset?** | Optional | The settlement date of the tax-lot&#39;s opening transaction. |
| **NotionalCost** | **decimal?** | Optional | The notional cost of the tax-lot&#39;s opening transaction. |
| **VariationMargin** | **decimal?** | Optional | The variation margin of the tax-lot&#39;s opening transaction. |
| **VariationMarginPortfolioCcy** | **decimal?** | Optional | The variation margin in portfolio currency of the tax-lot&#39;s opening transaction. |
| **AmortisedCost** | **decimal?** | Optional | The amortised cost of the tax-lot in the settlement currency, for example a supplied amortised cost at migration. If supplied, this value seeds the tax-lot&#39;s amortised cost at the adjustment date and amortisation continues forward from it; if not supplied, the amortised cost defaults to the cost of the tax-lot. |
| **CurrentFace** | **decimal?** | Optional | The current face of the tax-lot, i.e. its outstanding notional after any reduction by the instrument&#39;s pool factor. If supplied, this value seeds the tax-lot&#39;s current face, so that later paydowns on an asset-backed instrument reduce the cost against it; if not supplied, a tax-lot that already has a current face keeps its pool factor as its units change. |
| **ChargeableGainsTakeOn** | [ChargeableGainsTakeOn](ChargeableGainsTakeOn.md) | Optional | *No description available.* |
| **VariationMarginAccrued** | **decimal?** | Optional | The accrued interest already settled through variation margin on the tax-lot, in the settlement currency. |
| **VariationMarginAccruedPortfolioCcy** | **decimal?** | Optional | The accrued interest already settled through variation margin on the tax-lot, in the portfolio currency. |
| **Balance** | **decimal?** | Optional | The balance of the tax-lot in the settlement currency. Only used for a position in a FlexibleDeposit or a standalone FlexibleLoan, where the balance of the tax-lot is set, or adjusted, to this value. If populated for any other instrument, the value is ignored. |
| **AccruedInterest** | **decimal?** | Optional | The accrued interest of the tax-lot at the start of the effective date, in the settlement currency. Only used for a position in a FlexibleDeposit or a standalone FlexibleLoan, where the accrued interest of the tax-lot is set, or adjusted, to this value. If populated for any other instrument, the value is ignored. |
| **SuppliedEffectiveYield** | **decimal?** | Optional | The effective yield of the tax-lot, as an annual rate compounded on the bond&#39;s coupon frequency, for example 0.05 for 5%. If supplied, the tax-lot&#39;s cost is amortised at this yield from the adjustment date forward, in place of the yield LUSID solves, and any balance the yield leaves is recognised on the date the amortisation runs to; if not supplied, a tax-lot that already has a supplied effective yield keeps it. A yield supplied before a call or put date the tax-lot is amortised to ends with that date, after which the cost is amortised at the yield LUSID solves unless a yield is supplied on or after that date; a yield supplied on or after that date, whether or not its value has changed, is used from the day after it is supplied towards the next call, put or maturity. A valuation on the date of an adjustment that carries a yield reports no amortisation diagnostics for the tax-lot, because the tax-lot is stated on that date; this shows on a call or put date where the yield is restated, on the date a corrected yield arrives and on a take-on date. |
| **WashSaleTakeOn** | [WashSaleTakeOn](WashSaleTakeOn.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TargetTaxLot(
    units: 0.0d,  // required — The number of units of the instrument in this tax-lot.
    cost: new CurrencyAndAmount(...),  // optional
    portfolioCost: 0.0d,  // optional — The total cost of the tax-lot in the transaction portfolio&#39;s base currency.
    price: 0.0d,  // optional — The purchase price of each unit of the instrument held in this tax-lot. This forms part of the unique key required for multiple tax-lots.
    purchaseDate: DateTimeOffset.Now,  // optional — The purchase date of this tax-lot. This forms part of the unique key required for multiple tax-lots.
    settlementDate: DateTimeOffset.Now,  // optional — The settlement date of the tax-lot&#39;s opening transaction.
    notionalCost: 0.0d,  // optional — The notional cost of the tax-lot&#39;s opening transaction.
    variationMargin: 0.0d,  // optional — The variation margin of the tax-lot&#39;s opening transaction.
    variationMarginPortfolioCcy: 0.0d,  // optional — The variation margin in portfolio currency of the tax-lot&#39;s opening transaction.
    amortisedCost: 0.0d,  // optional — The amortised cost of the tax-lot in the settlement currency, for example a supplied amortised cost at migration. If supplied, this value seeds the tax-lot&#39;s amortised cost at the adjustment date and amortisation continues forward from it; if not supplied, the amortised cost defaults to the cost of the tax-lot.
    currentFace: 0.0d,  // optional — The current face of the tax-lot, i.e. its outstanding notional after any reduction by the instrument&#39;s pool factor. If supplied, this value seeds the tax-lot&#39;s current face, so that later paydowns on an asset-backed instrument reduce the cost against it; if not supplied, a tax-lot that already has a current face keeps its pool factor as its units change.
    chargeableGainsTakeOn: new ChargeableGainsTakeOn(...),  // optional
    variationMarginAccrued: 0.0d,  // optional — The accrued interest already settled through variation margin on the tax-lot, in the settlement currency.
    variationMarginAccruedPortfolioCcy: 0.0d,  // optional — The accrued interest already settled through variation margin on the tax-lot, in the portfolio currency.
    balance: 0.0d,  // optional — The balance of the tax-lot in the settlement currency. Only used for a position in a FlexibleDeposit or a standalone FlexibleLoan, where the balance of the tax-lot is set, or adjusted, to this value. If populated for any other instrument, the value is ignored.
    accruedInterest: 0.0d,  // optional — The accrued interest of the tax-lot at the start of the effective date, in the settlement currency. Only used for a position in a FlexibleDeposit or a standalone FlexibleLoan, where the accrued interest of the tax-lot is set, or adjusted, to this value. If populated for any other instrument, the value is ignored.
    suppliedEffectiveYield: 0.0d,  // optional — The effective yield of the tax-lot, as an annual rate compounded on the bond&#39;s coupon frequency, for example 0.05 for 5%. If supplied, the tax-lot&#39;s cost is amortised at this yield from the adjustment date forward, in place of the yield LUSID solves, and any balance the yield leaves is recognised on the date the amortisation runs to; if not supplied, a tax-lot that already has a supplied effective yield keeps it. A yield supplied before a call or put date the tax-lot is amortised to ends with that date, after which the cost is amortised at the yield LUSID solves unless a yield is supplied on or after that date; a yield supplied on or after that date, whether or not its value has changed, is used from the day after it is supplied towards the next call, put or maturity. A valuation on the date of an adjustment that carries a yield reports no amortisation diagnostics for the tax-lot, because the tax-lot is stated on that date; this shows on a call or put date where the yield is restated, on the date a corrected yield arrives and on a take-on date.
    washSaleTakeOn: new WashSaleTakeOn(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TargetTaxLot>(json);
```

- [CurrencyAndAmount](CurrencyAndAmount.md)
- [ChargeableGainsTakeOn](ChargeableGainsTakeOn.md)
- [WashSaleTakeOn](WashSaleTakeOn.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

