# Finbourne.Sdk.Lusid.Model.BuiltCurveInputDiagnostic

How well a built curve reproduces one of the instruments it was built from.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Input** | **string** | Optional | The input instrument, by type and maturity. |
| **Maturity** | **DateTimeOffset** | Optional | The maturity of the input instrument. |
| **Quote** | **decimal** | Optional | The quote given for the instrument. |
| **BuiltValue** | **decimal** | Optional | The value the built curve gives the instrument, on the same terms as the quote. |
| **Difference** | **decimal** | Optional | The built value less the quote. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new BuiltCurveInputDiagnostic(
    input: "...",  // optional — The input instrument, by type and maturity.
    maturity: DateTimeOffset.Now,  // optional — The maturity of the input instrument.
    quote: 0.0d,  // optional — The quote given for the instrument.
    builtValue: 0.0d,  // optional — The value the built curve gives the instrument, on the same terms as the quote.
    difference: 0.0d  // optional — The built value less the quote.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<BuiltCurveInputDiagnostic>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

