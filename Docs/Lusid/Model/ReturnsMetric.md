# Finbourne.Sdk.Lusid.Model.ReturnsMetric

Base class for a metric requested from the aggregated-returns (TWR) endpoint, measured over each period of  the grid (the grid granularity is set on the request via Period, not per metric). Polymorphic by type;  each supported type has a corresponding inherited class carrying the inputs only that metric takes.

## oneOf Type

`ReturnsMetric` can be one of the following types:

* [IndicativeAmountMetric](./IndicativeAmountMetric.md)
* [ReturnMetric](./ReturnMetric.md)
* [VolatilityMetric](./VolatilityMetric.md)

## Usage

### Creating from a compatible type

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var inner = new IndicativeAmountMetric(...);
var instance = new ReturnsMetric(inner);
```

### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ReturnsMetric>(json);
```

## Related Models

- [IndicativeAmountMetric](./IndicativeAmountMetric.md)
- [ReturnMetric](./ReturnMetric.md)
- [VolatilityMetric](./VolatilityMetric.md)

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

