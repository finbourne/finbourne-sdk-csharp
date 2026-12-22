# Finbourne.Sdk.Lusid.Model.RealisedGainLossWashSale

The US wash sale figures the engine worked for a realised-gain/loss leg of a portfolio elected into the  UsWashSales loss deferral regime: the loss disallowed and the loss that stands, the tax cost and the tax gain  or loss, whether the figures can still change, and the parts of the leg with their holding period and the  shares that replaced them. The leg's own cost and realised figures are the book figures and are not changed.  All amounts are in the portfolio currency.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **DisallowedLoss** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **AllowedLoss** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **AdjustmentReleased** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **TaxCost** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **TaxGainLoss** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **Status** | **string** | Optional | Available values: Final, Provisional. |
| **Parts** | [List&lt;RealisedGainLossWashSalePart&gt;](RealisedGainLossWashSalePart.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RealisedGainLossWashSale(
    disallowedLoss: new CurrencyAndAmount(...),  // optional
    allowedLoss: new CurrencyAndAmount(...),  // optional
    adjustmentReleased: new CurrencyAndAmount(...),  // optional
    taxCost: new CurrencyAndAmount(...),  // optional
    taxGainLoss: new CurrencyAndAmount(...),  // optional
    status: "...",  // optional — Available values: Final, Provisional.
    parts: new List<RealisedGainLossWashSalePart>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RealisedGainLossWashSale>(json);
```


## Related Models

- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [RealisedGainLossWashSalePart](RealisedGainLossWashSalePart.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

