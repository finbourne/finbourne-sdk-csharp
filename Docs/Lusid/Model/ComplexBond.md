# Finbourne.Sdk.Lusid.Model.ComplexBond

LUSID representation of a Complex Bond.  Including Floating, Fixed-to-float, Sinkable, Callable, Puttable, and Mortgage Backed Securities.
> **Inherits from:** [LusidInstrument](LusidInstrument.md)

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Identifiers** | **Dictionary&lt;string, string&gt;** | Optional | External market codes and identifiers for the bond, e.g. ISIN. |
| **CalculationType** | **string** | Optional | The calculation type applied to the bond coupon amount. This is required for bonds that have a particular type of computing the period coupon, such as simple compounding,  irregular coupons etc.  The default CalculationType is &#x60;Standard&#x60;, which returns a coupon amount equal to Principal * Coupon Rate / Coupon Frequency. Coupon Frequency is 12M / Payment Frequency.  Payment Frequency can be 1M, 3M, 6M, 12M etc. So Coupon Frequency can be 12, 4, 2, 1 respectively.  A &#x60;Standard&#x60; coupon stays Principal * Coupon Rate / Coupon Frequency on every regular (non-stub) period whatever the day count convention, while the accrued interest follows the day count.  So on an Act360 or Act365 bond the accrued interest on the day before a payment can be more or less than the coupon.  Use &#x60;DayCountCoupon&#x60; when each coupon is Principal * Coupon Rate * YearFraction(accrual start date, accrual end date), so that it equals the interest accrued over the period.  On an asset-backed bond &#x60;Standard&#x60; pays Principal * Coupon Rate * YearFraction(accrual start date, accrual end date) on the outstanding face. Use &#x60;StandardRateOverFrequency&#x60; for an asset-backed bond that pays Principal * Coupon Rate / Coupon Frequency on the outstanding face on every regular period; its accrued interest builds evenly to the coupon over the days of each regular period, so it equals the coupon at the period end, and its stubs are as under &#x60;Standard&#x60;. A bond that is not asset-backed pays and accrues exactly as under &#x60;Standard&#x60;.    Supported string (enumeration) values are: [Standard, DayCountCoupon, NoCalculationFloater, BrazilFixedCoupon, StandardWithCappedAccruedInterest, StandardRateOverFrequency]. |
| **Schedules** | [List&lt;Schedule&gt;](Schedule.md) | Optional | schedules. |
| **OriginalIssuePrice** | **decimal?** | Optional | The price the complex bond was issued at. This is to be entered as a percentage of par, for example a value of 98.5 would represent 98.5%. |
| **ParPerUnit** | **decimal?** | Optional | Optional value used to scale accrued interest and coupon amounts only (not CleanPV), in addition to  currentNotional and units. If you do not set this field, the value is 1 and no amount changes.  A model that calculates the price from the cash flows, for example Discounting, includes the scaled coupons   in the PV and thus in the CleanPV. The CleanPV exclusion applies to a quoted price. |
| **IssueDate** | **DateTimeOffset?** | Optional | The date the bond was issued to the market. This may be after the StartDate (dated date) from which interest accrues, for example for agency mortgage-backed securities. The payment schedule is unchanged, but no coupon entitlement (ex-dividend) date can fall before this date: a buyer settling on the issue date is entitled to the first coupon, and accrued interest includes completed-but-unpaid coupons until their entitlement passes. |
| **Underlying** | [LusidInstrument](LusidInstrument.md) | Optional | *No description available.* |
| **RoundingConventions** | [List&lt;RoundingConvention&gt;](RoundingConvention.md) | Optional | Rounding conventions for analytics, if any. |
| **AssetBacked** | **bool?** | Optional | If this flag is set to true, then the outstanding notional and principal repayments will be calculated based  on pool factors in the quote store. Usually AssetBacked bonds also require a RollConvention setting of   within the FlowConventions any given rates schedule (to ensure payment dates always happen on the same day  of the month) and US Agency MBSs with Pay Delay features also require their rates schedules to include an  ExDividendConfiguration to drive the lag between interest accrual and payment. |
| **AssetPoolIdentifier** | **string** | Optional | Identifier used to retrieve pool factor information about this bond from the quote store. This is typically  the bond&#39;s ISIN, but can also be ClientInternal. Please ensure you align the MarketDataKeyRule with the  correct Quote (Quote.ClientInternal.* or Quote.Isin.*) |
| **PoolFactorFrequency** | **string** | Optional | Optional. How often the pool factor is applied on an asset-backed bond, as a whole number of months written  like \&quot;1M\&quot;, when that is more often than the bond pays. Each coupon period is cut into sub-periods of this  length. The principal, write-off and deferral flows follow the pool factor of each sub-period, and the coupon  is paid on the average pool factor of the sub-periods weighted by their year fractions. Leave it empty to  apply the pool factor once for each coupon period, as before. Only a fixed rate asset-backed bond with  explicit flow conventions accepts it. Valuation off the holding current face (MbsValuationUsingHoldingCurrentFace) is not supported with it yet. |
| **TradingConventions** | [TradingConventions](TradingConventions.md) | Optional | *No description available.* |
| **TimeZoneConventions** | [TimeZoneConventions](TimeZoneConventions.md) | Optional | *No description available.* |
| **InstrumentType** | **string** | Required | Available values: QuotedSecurity, InterestRateSwap, FxForward, Future, ExoticInstrument, FxOption, CreditDefaultSwap, InterestRateSwaption, Bond, EquityOption, FixedLeg, FloatingLeg, BespokeCashFlowsLeg, Unknown, TermDeposit, ContractForDifference, EquitySwap, CashPerpetual, CapFloor, CashSettled, CdsIndex, Basket, FundingLeg, FxSwap, ForwardRateAgreement, SimpleInstrument, Repo, Equity, ExchangeTradedOption, ReferenceInstrument, ComplexBond, InflationLinkedBond, InflationSwap, SimpleCashFlowLoan, TotalReturnSwap, InflationLeg, FundShareClass, FlexibleLoan, UnsettledCash, Cash, MasteredInstrument, LoanFacility, FlexibleDeposit, FlexibleRepo, ToBeAnnounced, VolatilitySwap, ToBeAnnouncedOption, CommodityForward, BondOption, CdsOption, CommodityCalendarSwap, BondForward, PreferredShare, CapitalInterest, WholeLoanFacility, StripBond. Default: `InstrumentTypeEnum.ComplexBond` |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplexBond(
    identifiers: ,  // optional — External market codes and identifiers for the bond, e.g. ISIN.
    calculationType: "...",  // optional — The calculation type applied to the bond coupon amount. This is required for bonds that have a particular type of computing the period coupon, such as simple compounding,  irregular coupons etc.  The default CalculationType is &#x60;Standard&#x60;, which returns a coupon amount equal to Principal * Coupon Rate / Coupon Frequency. Coupon Frequency is 12M / Payment Frequency.  Payment Frequency can be 1M, 3M, 6M, 12M etc. So Coupon Frequency can be 12, 4, 2, 1 respectively.  A &#x60;Standard&#x60; coupon stays Principal * Coupon Rate / Coupon Frequency on every regular (non-stub) period whatever the day count convention, while the accrued interest follows the day count.  So on an Act360 or Act365 bond the accrued interest on the day before a payment can be more or less than the coupon.  Use &#x60;DayCountCoupon&#x60; when each coupon is Principal * Coupon Rate * YearFraction(accrual start date, accrual end date), so that it equals the interest accrued over the period.  On an asset-backed bond &#x60;Standard&#x60; pays Principal * Coupon Rate * YearFraction(accrual start date, accrual end date) on the outstanding face. Use &#x60;StandardRateOverFrequency&#x60; for an asset-backed bond that pays Principal * Coupon Rate / Coupon Frequency on the outstanding face on every regular period; its accrued interest builds evenly to the coupon over the days of each regular period, so it equals the coupon at the period end, and its stubs are as under &#x60;Standard&#x60;. A bond that is not asset-backed pays and accrues exactly as under &#x60;Standard&#x60;.    Supported string (enumeration) values are: [Standard, DayCountCoupon, NoCalculationFloater, BrazilFixedCoupon, StandardWithCappedAccruedInterest, StandardRateOverFrequency].
    schedules: new List<Schedule>(),  // optional — schedules.
    originalIssuePrice: 0.0d,  // optional — The price the complex bond was issued at. This is to be entered as a percentage of par, for example a value of 98.5 would represent 98.5%.
    parPerUnit: 0.0d,  // optional — Optional value used to scale accrued interest and coupon amounts only (not CleanPV), in addition to  currentNotional and units. If you do not set this field, the value is 1 and no amount changes.  A model that calculates the price from the cash flows, for example Discounting, includes the scaled coupons   in the PV and thus in the CleanPV. The CleanPV exclusion applies to a quoted price.
    issueDate: DateTimeOffset.Now,  // optional — The date the bond was issued to the market. This may be after the StartDate (dated date) from which interest accrues, for example for agency mortgage-backed securities. The payment schedule is unchanged, but no coupon entitlement (ex-dividend) date can fall before this date: a buyer settling on the issue date is entitled to the first coupon, and accrued interest includes completed-but-unpaid coupons until their entitlement passes.
    underlying: new LusidInstrument(...),  // optional
    roundingConventions: new List<RoundingConvention>(),  // optional — Rounding conventions for analytics, if any.
    assetBacked: true,  // optional — If this flag is set to true, then the outstanding notional and principal repayments will be calculated based  on pool factors in the quote store. Usually AssetBacked bonds also require a RollConvention setting of   within the FlowConventions any given rates schedule (to ensure payment dates always happen on the same day  of the month) and US Agency MBSs with Pay Delay features also require their rates schedules to include an  ExDividendConfiguration to drive the lag between interest accrual and payment.
    assetPoolIdentifier: "...",  // optional — Identifier used to retrieve pool factor information about this bond from the quote store. This is typically  the bond&#39;s ISIN, but can also be ClientInternal. Please ensure you align the MarketDataKeyRule with the  correct Quote (Quote.ClientInternal.* or Quote.Isin.*)
    poolFactorFrequency: "...",  // optional — Optional. How often the pool factor is applied on an asset-backed bond, as a whole number of months written  like \&quot;1M\&quot;, when that is more often than the bond pays. Each coupon period is cut into sub-periods of this  length. The principal, write-off and deferral flows follow the pool factor of each sub-period, and the coupon  is paid on the average pool factor of the sub-periods weighted by their year fractions. Leave it empty to  apply the pool factor once for each coupon period, as before. Only a fixed rate asset-backed bond with  explicit flow conventions accepts it. Valuation off the holding current face (MbsValuationUsingHoldingCurrentFace) is not supported with it yet.
    tradingConventions: new TradingConventions(...),  // optional
    timeZoneConventions: new TimeZoneConventions(...),  // optional
    instrumentType: "..."  // required — Available values: QuotedSecurity, InterestRateSwap, FxForward, Future, ExoticInstrument, FxOption, CreditDefaultSwap, InterestRateSwaption, Bond, EquityOption, FixedLeg, FloatingLeg, BespokeCashFlowsLeg, Unknown, TermDeposit, ContractForDifference, EquitySwap, CashPerpetual, CapFloor, CashSettled, CdsIndex, Basket, FundingLeg, FxSwap, ForwardRateAgreement, SimpleInstrument, Repo, Equity, ExchangeTradedOption, ReferenceInstrument, ComplexBond, InflationLinkedBond, InflationSwap, SimpleCashFlowLoan, TotalReturnSwap, InflationLeg, FundShareClass, FlexibleLoan, UnsettledCash, Cash, MasteredInstrument, LoanFacility, FlexibleDeposit, FlexibleRepo, ToBeAnnounced, VolatilitySwap, ToBeAnnouncedOption, CommodityForward, BondOption, CdsOption, CommodityCalendarSwap, BondForward, PreferredShare, CapitalInterest, WholeLoanFacility, StripBond.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplexBond>(json);
```


- [Schedule](Schedule.md) — used in `Schedules`
- [LusidInstrument](LusidInstrument.md)
- [RoundingConvention](RoundingConvention.md) — used in `RoundingConventions`
- [TradingConventions](TradingConventions.md)
- [TimeZoneConventions](TimeZoneConventions.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

