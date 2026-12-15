# Finbourne.Sdk.Lusid.Model.BuiltCurveReadOptions

Conventions for the zero rate and forward rate read off a rates curve. They do not change the curve.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Compounding** | **string** | Optional | The compounding of the zero rate. Optional and, if omitted, Continuous.                Supported string (enumeration) values are: [Continuous, Annual, SemiAnnual]. |
| **ForwardPeriod** | **string** | Optional | The period of the forward rate, as a tenor, for example \&quot;6M\&quot;. Optional and, if omitted, 3M. |
| **DayCount** | **string** | Optional | The day count convention that turns dates into times for the zero rate and forward rate, for example  Act365F. Optional and, if omitted, the curve&#39;s own. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new BuiltCurveReadOptions(
    compounding: "...",  // optional — The compounding of the zero rate. Optional and, if omitted, Continuous.                Supported string (enumeration) values are: [Continuous, Annual, SemiAnnual].
    forwardPeriod: "...",  // optional — The period of the forward rate, as a tenor, for example \&quot;6M\&quot;. Optional and, if omitted, 3M.
    dayCount: "..."  // optional — The day count convention that turns dates into times for the zero rate and forward rate, for example  Act365F. Optional and, if omitted, the curve&#39;s own.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<BuiltCurveReadOptions>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

