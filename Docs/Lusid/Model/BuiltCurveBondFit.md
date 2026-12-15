# Finbourne.Sdk.Lusid.Model.BuiltCurveBondFit

How well a curve fitted to bonds prices one of them.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Index** | **int** | Optional | The position of the bond among the constituents of the curve, from zero. |
| **Input** | **string** | Optional | The bond, by its position and its identifiers. |
| **Maturity** | **DateTimeOffset** | Optional | The date of the last cash flow of the bond. |
| **PriceResidual** | **decimal** | Optional | The dirty price the curve was fitted to less the dirty price the fitted curve gives the bond, per 100 of face value. |
| **YieldResidual** | **decimal** | Optional | The yield at the price the curve was fitted to less the yield at the price the fitted curve gives the bond,  continuously compounded, as a decimal: 0.0001 is one basis point. |
| **InsideBand** | **bool** | Optional | Whether the fitted curve prices the bond inside its band. |
| **Outlier** | **bool** | Optional | Whether the bond was flagged as an outlier and left out of the fit. |
| **Weight** | **decimal** | Optional | The weight the bond carried in the fit: 1, or 0 for a bond flagged as an outlier. |
| **OutlierDistance** | **decimal?** | Optional | When the curve was fitted with excludeOutliers: how far the yield of the bond is from the curve  fitted without it, in band-widths of the bond. A bond further away than the outlier threshold of the curve is flagged as an outlier.  For a bond with no band, or one narrower than a basis point, the unit is the standard deviation the  distance would have by chance, given the scatter of the bonds about the curve. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new BuiltCurveBondFit(
    index: 0,  // optional — The position of the bond among the constituents of the curve, from zero.
    input: "...",  // optional — The bond, by its position and its identifiers.
    maturity: DateTimeOffset.Now,  // optional — The date of the last cash flow of the bond.
    priceResidual: 0.0d,  // optional — The dirty price the curve was fitted to less the dirty price the fitted curve gives the bond, per 100 of face value.
    yieldResidual: 0.0d,  // optional — The yield at the price the curve was fitted to less the yield at the price the fitted curve gives the bond,  continuously compounded, as a decimal: 0.0001 is one basis point.
    insideBand: true,  // optional — Whether the fitted curve prices the bond inside its band.
    outlier: true,  // optional — Whether the bond was flagged as an outlier and left out of the fit.
    weight: 0.0d,  // optional — The weight the bond carried in the fit: 1, or 0 for a bond flagged as an outlier.
    outlierDistance: 0.0d  // optional — When the curve was fitted with excludeOutliers: how far the yield of the bond is from the curve  fitted without it, in band-widths of the bond. A bond further away than the outlier threshold of the curve is flagged as an outlier.  For a bond with no band, or one narrower than a basis point, the unit is the standard deviation the  distance would have by chance, given the scatter of the bonds about the curve.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<BuiltCurveBondFit>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

