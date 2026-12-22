# Finbourne.Sdk.Lusid.Model.PortfolioHoldingWashSale

What a holding of a portfolio elected into the UsWashSales loss deferral regime carries for tax beside its  book figures: the disallowed losses sitting in its shares, its tax cost, and the date the holding period of  those shares runs from. The holding's own cost and purchase date are not changed. All amounts are in the  portfolio currency.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Adjustment** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **TaxCost** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **AdjustedUnits** | **decimal** | Optional | *No description available.* |
| **AdjustedHoldingStartDate** | **DateTimeOffset?** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PortfolioHoldingWashSale(
    adjustment: new CurrencyAndAmount(...),  // optional
    taxCost: new CurrencyAndAmount(...),  // optional
    adjustedUnits: 0.0d,  // optional
    adjustedHoldingStartDate: DateTimeOffset.Now  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PortfolioHoldingWashSale>(json);
```


## Related Models

- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

