# Finbourne.Sdk.Lusid.Model.FlexibleLoanPricerOptions

Model options for instruments of type flexibleDeposit and flexibleLoan when used on a standalone basis.
> **Inherits from:** [ModelOptions](ModelOptions.md)

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **SetCleanPVToZero** | **bool** | Required | If set to true the CleanPV will be set to zero in valuations and PV will effectively just be the Accrual. |
| **UsePriceQuoteForCleanPV** | **bool?** | Optional | If set to true the valuation reads the instrument&#39;s quote (no default price is assumed: a missing quote fails the valuation). A Price quote is the recommended route: CleanPV is Holding/Balance * priceQuote / quoteScaleFactor, and PV is the accrued interest plus CleanPV. A DirtyPrice quote is also accepted, for a holding that has no clean price: PV is Holding/Balance * priceQuote / quoteScaleFactor and CleanPV is that PV minus Valuation/Accrued. Valuation/Accrued is always the figure LUSID calculates (or a holding-level override) and is never taken from the quote. |
| **ExcludeIncomeFromPV** | **bool?** | Optional | Read by a TotalReturnSwap whose asset leg has a ResetSchedule and whose underlying pays interest or coupons. If set to true the swap&#39;s PV leaves out the underlying&#39;s interest and coupon payments and adds the interest accrued on them to the valuation date instead, so CleanPV is the price return and PV is CleanPV + Accrued. |
| **FundingLegAccruedOnly** | **bool?** | Optional | Read by a TotalReturnSwap. If set to true the funding leg&#39;s PV is the interest it has accrued to the valuation date, in place of the coupons it has still to earn, so the swap carries no funding interest not yet earned: PV is the asset leg&#39;s PV plus the funding accrued, and CleanPV is PV less Accrued. A coupon already earned but not yet paid and a notional exchange keep the value they have with the option off. Under a funding notional reset the accrued is the re-struck one; an end-of-day valuation on a reset day whose reset is not yet stored re-strikes on the spot in its place, so the figure moves once that reset is stored. Supported by the price-return pricer (asset leg with a ResetSchedule) and by BondLookupPricer and FlexibleLoanPricer; refused for a swap without a ResetSchedule under ConstantTimeValueOfMoney or Discounting. |
| **ApplyUnderlyingPriceScaleFactor** | **bool?** | Optional | Read by a TotalReturnSwap whose asset leg has a ResetSchedule and whose asset is a FlexibleLoan. If set to true every price the swap reads for the loan (the spot, the stored resets, the cash flows and the events) that has no scale factor of its own on the quote is divided by the loan&#39;s TradingConventions PriceScaleFactor, whatever the UseInstrumentScaleFactorAsDefault pricing option. The swap&#39;s InitialPrice is then in the scaled units. |
| **PriceAssetWithItsOwnModel** | **bool?** | Optional | Read by a TotalReturnSwap whose asset leg has a ResetSchedule and whose asset is a Bond, ComplexBond or InflationLinkedBond. If set to true the swap&#39;s spot is the asset&#39;s own clean price per 100 of face, exactly as a holding of the asset is valued under the same recipe: the asset is priced by BondLookupPricer under the recipe&#39;s model rule for it, from the quote that rule reads under the identifiers a holding of the asset is keyed by, with the quote&#39;s scale factor, the instrument&#39;s price scale factor where the recipe says so, and an InflationLinkedBond&#39;s index ratio at the valuation date. The swap&#39;s own quote of the asset is then not read. Where the recipe&#39;s rule for the asset has SpreadAnchoredRisk the spot is the anchored price, so Risk/Rates, Risk/Credit and Risk/Inflation carry the asset leg&#39;s risk, discounted to the reset payment, as well as the funding leg&#39;s. The PV method is unchanged: the spot is held flat to the reset. A recipe whose rule for the asset is not BondLookupPricer fails the valuation. Off by default. |
| **ModelOptionsType** | **string** | Required | Available values: Invalid, OpaqueModelOptions, EmptyModelOptions, IndexModelOptions, FxForwardModelOptions, FundingLegModelOptions, EquityModelOptions, CdsModelOptions, FlexibleLoanPricerOptions, HullWhiteModelOptions, BondLookupModelOptions, BondForwardModelOptions, SimpleModelOptions, StripBondModelOptions. Default: `ModelOptionsTypeEnum.FlexibleLoanPricerOptions` |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FlexibleLoanPricerOptions(
    setCleanPVToZero: true,  // required — If set to true the CleanPV will be set to zero in valuations and PV will effectively just be the Accrual.
    usePriceQuoteForCleanPV: true,  // optional — If set to true the valuation reads the instrument&#39;s quote (no default price is assumed: a missing quote fails the valuation). A Price quote is the recommended route: CleanPV is Holding/Balance * priceQuote / quoteScaleFactor, and PV is the accrued interest plus CleanPV. A DirtyPrice quote is also accepted, for a holding that has no clean price: PV is Holding/Balance * priceQuote / quoteScaleFactor and CleanPV is that PV minus Valuation/Accrued. Valuation/Accrued is always the figure LUSID calculates (or a holding-level override) and is never taken from the quote.
    excludeIncomeFromPV: true,  // optional — Read by a TotalReturnSwap whose asset leg has a ResetSchedule and whose underlying pays interest or coupons. If set to true the swap&#39;s PV leaves out the underlying&#39;s interest and coupon payments and adds the interest accrued on them to the valuation date instead, so CleanPV is the price return and PV is CleanPV + Accrued.
    fundingLegAccruedOnly: true,  // optional — Read by a TotalReturnSwap. If set to true the funding leg&#39;s PV is the interest it has accrued to the valuation date, in place of the coupons it has still to earn, so the swap carries no funding interest not yet earned: PV is the asset leg&#39;s PV plus the funding accrued, and CleanPV is PV less Accrued. A coupon already earned but not yet paid and a notional exchange keep the value they have with the option off. Under a funding notional reset the accrued is the re-struck one; an end-of-day valuation on a reset day whose reset is not yet stored re-strikes on the spot in its place, so the figure moves once that reset is stored. Supported by the price-return pricer (asset leg with a ResetSchedule) and by BondLookupPricer and FlexibleLoanPricer; refused for a swap without a ResetSchedule under ConstantTimeValueOfMoney or Discounting.
    applyUnderlyingPriceScaleFactor: true,  // optional — Read by a TotalReturnSwap whose asset leg has a ResetSchedule and whose asset is a FlexibleLoan. If set to true every price the swap reads for the loan (the spot, the stored resets, the cash flows and the events) that has no scale factor of its own on the quote is divided by the loan&#39;s TradingConventions PriceScaleFactor, whatever the UseInstrumentScaleFactorAsDefault pricing option. The swap&#39;s InitialPrice is then in the scaled units.
    priceAssetWithItsOwnModel: true,  // optional — Read by a TotalReturnSwap whose asset leg has a ResetSchedule and whose asset is a Bond, ComplexBond or InflationLinkedBond. If set to true the swap&#39;s spot is the asset&#39;s own clean price per 100 of face, exactly as a holding of the asset is valued under the same recipe: the asset is priced by BondLookupPricer under the recipe&#39;s model rule for it, from the quote that rule reads under the identifiers a holding of the asset is keyed by, with the quote&#39;s scale factor, the instrument&#39;s price scale factor where the recipe says so, and an InflationLinkedBond&#39;s index ratio at the valuation date. The swap&#39;s own quote of the asset is then not read. Where the recipe&#39;s rule for the asset has SpreadAnchoredRisk the spot is the anchored price, so Risk/Rates, Risk/Credit and Risk/Inflation carry the asset leg&#39;s risk, discounted to the reset payment, as well as the funding leg&#39;s. The PV method is unchanged: the spot is held flat to the reset. A recipe whose rule for the asset is not BondLookupPricer fails the valuation. Off by default.
    modelOptionsType: "..."  // required — Available values: Invalid, OpaqueModelOptions, EmptyModelOptions, IndexModelOptions, FxForwardModelOptions, FundingLegModelOptions, EquityModelOptions, CdsModelOptions, FlexibleLoanPricerOptions, HullWhiteModelOptions, BondLookupModelOptions, BondForwardModelOptions, SimpleModelOptions, StripBondModelOptions.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FlexibleLoanPricerOptions>(json);
```




[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

