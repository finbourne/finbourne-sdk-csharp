# Finbourne.Sdk.Lusid.Model.SpreadCurveData

A curve of spreads by tenor, to be added to a discount or projection curve.  A spread curve is not used on its own. A market data rule in a recipe that selects a rates curve names  the spread curve to add to it (see `spreadCurve` on MarketDataKeyRule and MarketDataSpecificRule),  and valuation and risk are then computed on the sum.  Between tenors the spread is interpolated linearly. Before the first tenor and after the last it is held flat.
> **Inherits from:** [ComplexMarketData](ComplexMarketData.md)

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **BaseDate** | **DateTimeOffset** | Required | The date the spread curve was stored for. It does not move the spreads: a spread by tenor is a rolling  figure, so when the curve is added to a base curve its tenors are measured from that curve&#39;s build  date, whatever this date is. The same tenors and spreads stored with an earlier base date give the  same result. How old a spread curve may be and still be used is set by the quote interval of the  market data rule that names it, as for other market data. |
| **DomCcy** | **string** | Required | The currency of the curves the spread applies to. |
| **Tenors** | **List&lt;string&gt;** | Required | The tenors at which spreads are given, in ascending order with no duplicates.  For more information on tenors, see [Specifying tenors in LUSID](https://support.lusid.com/docs/specifying-tenors-in-lusid) |
| **Spreads** | **List&lt;decimal&gt;** | Required | The spread at each tenor, as a decimal: 0.01 is 100 basis points. One for each tenor. |
| **SpreadType** | **string** | Required | The rate the spreads are added to.  ZeroRate: the zero rate at each tenor (the yield on a single cash flow at that maturity). Requires &#x60;compounding&#x60;.  ParRate: the par rate at each tenor (the coupon a bond of that maturity needs to price at 100 on the base curve).  Discount factors are rebuilt from the adjusted par rates. Requires &#x60;couponFrequency&#x60; and &#x60;dayCount&#x60;.  ForwardRate: the forward rate for a stated period starting at each tenor. Discount factors are rebuilt by  compounding the adjusted forward rates. Requires &#x60;forwardPeriod&#x60; and &#x60;dayCount&#x60;.                Supported string (enumeration) values are: [ZeroRate, ParRate, ForwardRate]. |
| **Compounding** | **string** | Optional | For a ZeroRate spread: the compounding of the zero rate the spread is added to.                Supported string (enumeration) values are: [Continuous, Annual, SemiAnnual]. |
| **CouponFrequency** | **string** | Optional | For a ParRate spread: the coupon period of the par bonds, as a tenor that divides a year into equal  periods, for example 6M or 1Y. |
| **DayCount** | **string** | Optional | The day count convention that turns dates into times for this curve, for example Act365F.  Required for ParRate and ForwardRate spreads. A ZeroRate spread without one uses Act365F. |
| **ForwardPeriod** | **string** | Optional | For a ForwardRate spread: the period of the forward rates the spread is added to, as a tenor of whole  months or years, for example 3M. |
| **Lineage** | **string** | Optional | Description of the complex market data&#39;s lineage e.g. &#39;FundAccountant_GreenQuality&#39;. |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **MarketDataType** | **string** | Required | Available values: DiscountFactorCurveData, EquityVolSurfaceData, FxVolSurfaceData, IrVolCubeData, OpaqueMarketData, YieldCurveData, FxForwardCurveData, FxForwardPipsCurveData, FxForwardTenorCurveData, FxForwardTenorPipsCurveData, FxForwardCurveByQuoteReference, CreditSpreadCurveData, EquityCurveByPricesData, ConstantVolatilitySurface, InflationCurveData, SpreadCurveData, BondCurveData. Default: `MarketDataTypeEnum.SpreadCurveData` |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SpreadCurveData(
    baseDate: DateTimeOffset.Now,  // required — The date the spread curve was stored for. It does not move the spreads: a spread by tenor is a rolling  figure, so when the curve is added to a base curve its tenors are measured from that curve&#39;s build  date, whatever this date is. The same tenors and spreads stored with an earlier base date give the  same result. How old a spread curve may be and still be used is set by the quote interval of the  market data rule that names it, as for other market data.
    domCcy: "...",  // required — The currency of the curves the spread applies to.
    tenors: ,  // required — The tenors at which spreads are given, in ascending order with no duplicates.  For more information on tenors, see [Specifying tenors in LUSID](https://support.lusid.com/docs/specifying-tenors-in-lusid)
    spreads: ,  // required — The spread at each tenor, as a decimal: 0.01 is 100 basis points. One for each tenor.
    spreadType: "...",  // required — The rate the spreads are added to.  ZeroRate: the zero rate at each tenor (the yield on a single cash flow at that maturity). Requires &#x60;compounding&#x60;.  ParRate: the par rate at each tenor (the coupon a bond of that maturity needs to price at 100 on the base curve).  Discount factors are rebuilt from the adjusted par rates. Requires &#x60;couponFrequency&#x60; and &#x60;dayCount&#x60;.  ForwardRate: the forward rate for a stated period starting at each tenor. Discount factors are rebuilt by  compounding the adjusted forward rates. Requires &#x60;forwardPeriod&#x60; and &#x60;dayCount&#x60;.                Supported string (enumeration) values are: [ZeroRate, ParRate, ForwardRate].
    compounding: "...",  // optional — For a ZeroRate spread: the compounding of the zero rate the spread is added to.                Supported string (enumeration) values are: [Continuous, Annual, SemiAnnual].
    couponFrequency: "...",  // optional — For a ParRate spread: the coupon period of the par bonds, as a tenor that divides a year into equal  periods, for example 6M or 1Y.
    dayCount: "...",  // optional — The day count convention that turns dates into times for this curve, for example Act365F.  Required for ParRate and ForwardRate spreads. A ZeroRate spread without one uses Act365F.
    forwardPeriod: "...",  // optional — For a ForwardRate spread: the period of the forward rates the spread is added to, as a tenor of whole  months or years, for example 3M.
    lineage: "...",  // optional — Description of the complex market data&#39;s lineage e.g. &#39;FundAccountant_GreenQuality&#39;.
    varVersion: new ModelVersion(...),  // optional
    marketDataType: "..."  // required — Available values: DiscountFactorCurveData, EquityVolSurfaceData, FxVolSurfaceData, IrVolCubeData, OpaqueMarketData, YieldCurveData, FxForwardCurveData, FxForwardPipsCurveData, FxForwardTenorCurveData, FxForwardTenorPipsCurveData, FxForwardCurveByQuoteReference, CreditSpreadCurveData, EquityCurveByPricesData, ConstantVolatilitySurface, InflationCurveData, SpreadCurveData, BondCurveData.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SpreadCurveData>(json);
```


- [ModelVersion](ModelVersion.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

