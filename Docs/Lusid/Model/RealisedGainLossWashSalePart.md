# Finbourne.Sdk.Lusid.Model.RealisedGainLossWashSalePart

The shares of a realised-gain/loss leg that carried one wash sale adjustment and one holding period. A leg has  one part unless the tax lot it closed held shares that replaced an earlier loss beside shares that did not.  All amounts are in the portfolio currency.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Units** | **decimal** | Optional | *No description available.* |
| **Proceeds** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **BookCost** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **AdjustmentReleased** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **ReleasedWashSaleId** | **string** | Optional | *No description available.* |
| **TaxCost** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **DisallowedLoss** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **AllowedLoss** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **TaxGainLoss** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **AdjustedHoldingStartDate** | **DateTimeOffset** | Optional | *No description available.* |
| **Term** | **string** | Optional | Available values: Short, Long. |
| **Status** | **string** | Optional | Available values: Final, Provisional. |
| **Replacements** | [List&lt;RealisedGainLossWashSaleReplacement&gt;](RealisedGainLossWashSaleReplacement.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RealisedGainLossWashSalePart(
    units: 0.0d,  // optional
    proceeds: new CurrencyAndAmount(...),  // optional
    bookCost: new CurrencyAndAmount(...),  // optional
    adjustmentReleased: new CurrencyAndAmount(...),  // optional
    releasedWashSaleId: "...",  // optional
    taxCost: new CurrencyAndAmount(...),  // optional
    disallowedLoss: new CurrencyAndAmount(...),  // optional
    allowedLoss: new CurrencyAndAmount(...),  // optional
    taxGainLoss: new CurrencyAndAmount(...),  // optional
    adjustedHoldingStartDate: DateTimeOffset.Now,  // optional
    term: "...",  // optional — Available values: Short, Long.
    status: "...",  // optional — Available values: Final, Provisional.
    replacements: new List<RealisedGainLossWashSaleReplacement>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RealisedGainLossWashSalePart>(json);
```

- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [RealisedGainLossWashSaleReplacement](RealisedGainLossWashSaleReplacement.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

