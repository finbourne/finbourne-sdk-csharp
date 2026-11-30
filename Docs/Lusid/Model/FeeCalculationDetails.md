# Finbourne.Sdk.Lusid.Model.FeeCalculationDetails

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Holdings** | [List&lt;FeeHoldingContribution&gt;](FeeHoldingContribution.md) | Required | The holdings the calculation base selected, with what each contributed to it. Empty when nothing matched. |
| **Warnings** | **List&lt;string&gt;** | Required | Warnings raised while resolving the calculation base, such as a filter that matched no holdings or an instrument with no notional exposure, each of which resolved to zero rather than failing. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FeeCalculationDetails(
    holdings: new List<FeeHoldingContribution>(),  // required — The holdings the calculation base selected, with what each contributed to it. Empty when nothing matched.
    warnings:   // required — Warnings raised while resolving the calculation base, such as a filter that matched no holdings or an instrument with no notional exposure, each of which resolved to zero rather than failing.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FeeCalculationDetails>(json);
```


## Related Models

- [FeeHoldingContribution](FeeHoldingContribution.md) — used in `Holdings`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

