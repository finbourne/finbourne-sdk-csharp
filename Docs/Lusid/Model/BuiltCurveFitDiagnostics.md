# Finbourne.Sdk.Lusid.Model.BuiltCurveFitDiagnostics

How well a curve fitted to bonds fits them.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Method** | **string** | Optional | The form of the fitted curve: PenalisedSpline or NelsonSiegelSvensson. |
| **SmoothingLevel** | **decimal** | Optional | The smoothing level the curve was fitted at. Zero for NelsonSiegelSvensson, which has none. |
| **RmsYieldError** | **decimal** | Optional | The root-mean-square of the yield residuals of the bonds in the fit, as a decimal: 0.0001 is one basis point.  A bond flagged as an outlier is not counted; its own residual is reported with the bond. |
| **MaxYieldError** | **decimal** | Optional | The largest yield residual of any bond in the fit, ignoring its sign, as a decimal.  A bond flagged as an outlier is not counted; its own residual is reported with the bond. |
| **Iterations** | **int** | Optional | The number of solver iterations the fit took. |
| **Roughness** | **decimal** | Optional | The roughness of the fitted forward rates: the integral of the square of their second derivative. |
| **OutlierCapReached** | **bool** | Optional | True when the curve was fitted with excludeOutliers and the flagging of outliers stopped at its cap of one  bond in five while another bond was still beyond the outlier threshold. That bond is in the fit. |
| **ConvergenceSpeed** | **decimal?** | Optional | The Smith-Wilson convergence speed used, when the curve is extrapolated by Smith-Wilson. |
| **Bonds** | [List&lt;BuiltCurveBondFit&gt;](BuiltCurveBondFit.md) | Optional | The fit of each bond, in the order of the constituents of the curve. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new BuiltCurveFitDiagnostics(
    method: "...",  // optional — The form of the fitted curve: PenalisedSpline or NelsonSiegelSvensson.
    smoothingLevel: 0.0d,  // optional — The smoothing level the curve was fitted at. Zero for NelsonSiegelSvensson, which has none.
    rmsYieldError: 0.0d,  // optional — The root-mean-square of the yield residuals of the bonds in the fit, as a decimal: 0.0001 is one basis point.  A bond flagged as an outlier is not counted; its own residual is reported with the bond.
    maxYieldError: 0.0d,  // optional — The largest yield residual of any bond in the fit, ignoring its sign, as a decimal.  A bond flagged as an outlier is not counted; its own residual is reported with the bond.
    iterations: 0,  // optional — The number of solver iterations the fit took.
    roughness: 0.0d,  // optional — The roughness of the fitted forward rates: the integral of the square of their second derivative.
    outlierCapReached: true,  // optional — True when the curve was fitted with excludeOutliers and the flagging of outliers stopped at its cap of one  bond in five while another bond was still beyond the outlier threshold. That bond is in the fit.
    convergenceSpeed: 0.0d,  // optional — The Smith-Wilson convergence speed used, when the curve is extrapolated by Smith-Wilson.
    bonds: new List<BuiltCurveBondFit>()  // optional — The fit of each bond, in the order of the constituents of the curve.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<BuiltCurveFitDiagnostics>(json);
```

- [BuiltCurveBondFit](BuiltCurveBondFit.md) — used in `Bonds`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

