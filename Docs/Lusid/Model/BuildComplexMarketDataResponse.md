# Finbourne.Sdk.Lusid.Model.BuildComplexMarketDataResponse

A curve as built, read at its own nodes and at any further points asked for, with diagnostics on how well  the build reproduces its inputs. The values are those a valuation uses.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **CurveType** | **string** | Optional | The type of the built curve. |
| **CurveFamily** | **string** | Optional | The family the curve belongs to, which decides the values returned at each point.  Rates: DiscountFactor, ZeroRate, ForwardRate.  Inflation: IndexLevel, ZeroCouponInflationRate, AnnualForwardInflationRate.  FxForward: ForwardFxRate, ForwardPoints.  Credit: SurvivalProbability, HazardRate.  Equity: ForwardPrice.                Available values are: [Rates, Inflation, FxForward, Credit, Equity]. |
| **BaseDate** | **DateTimeOffset** | Optional | The base date of the curve. Tenors are measured from it. |
| **Interpolation** | **string** | Optional | The interpolation in force between the curve&#39;s nodes. |
| **FrontExtrapolation** | **string** | Optional | The extrapolation in force before the curve&#39;s first node. |
| **BackExtrapolation** | **string** | Optional | The extrapolation in force after the curve&#39;s last node. |
| **Points** | [List&lt;BuiltCurvePoint&gt;](BuiltCurvePoint.md) | Optional | The curve&#39;s own nodes in date order, followed by the points asked for in the order they were asked for. |
| **InputDiagnostics** | [List&lt;BuiltCurveInputDiagnostic&gt;](BuiltCurveInputDiagnostic.md) | Optional | For a curve built from instruments: for each input instrument, the quote given and the value the built  curve gives it. Empty for a curve stored as values. |
| **DiagnosticsNote** | **string** | Optional | Says why there are no input diagnostics, when there are none. |
| **FitDiagnostics** | [BuiltCurveFitDiagnostics](BuiltCurveFitDiagnostics.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new BuildComplexMarketDataResponse(
    curveType: "...",  // optional — The type of the built curve.
    curveFamily: "...",  // optional — The family the curve belongs to, which decides the values returned at each point.  Rates: DiscountFactor, ZeroRate, ForwardRate.  Inflation: IndexLevel, ZeroCouponInflationRate, AnnualForwardInflationRate.  FxForward: ForwardFxRate, ForwardPoints.  Credit: SurvivalProbability, HazardRate.  Equity: ForwardPrice.                Available values are: [Rates, Inflation, FxForward, Credit, Equity].
    baseDate: DateTimeOffset.Now,  // optional — The base date of the curve. Tenors are measured from it.
    interpolation: "...",  // optional — The interpolation in force between the curve&#39;s nodes.
    frontExtrapolation: "...",  // optional — The extrapolation in force before the curve&#39;s first node.
    backExtrapolation: "...",  // optional — The extrapolation in force after the curve&#39;s last node.
    points: new List<BuiltCurvePoint>(),  // optional — The curve&#39;s own nodes in date order, followed by the points asked for in the order they were asked for.
    inputDiagnostics: new List<BuiltCurveInputDiagnostic>(),  // optional — For a curve built from instruments: for each input instrument, the quote given and the value the built  curve gives it. Empty for a curve stored as values.
    diagnosticsNote: "...",  // optional — Says why there are no input diagnostics, when there are none.
    fitDiagnostics: new BuiltCurveFitDiagnostics(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<BuildComplexMarketDataResponse>(json);
```

- [BuiltCurvePoint](BuiltCurvePoint.md) — used in `Points`
- [BuiltCurveInputDiagnostic](BuiltCurveInputDiagnostic.md) — used in `InputDiagnostics`
- [BuiltCurveFitDiagnostics](BuiltCurveFitDiagnostics.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

