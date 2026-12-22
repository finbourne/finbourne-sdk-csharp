# Finbourne.Sdk.Lusid.Model.RealisedGainLossWashSaleReplacement

The shares of one acquisition that replaced shares sold at a loss under the US wash sale rule, and the loss  moved into them.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **WashSaleId** | **string** | Optional | *No description available.* |
| **TransactionId** | **string** | Optional | *No description available.* |
| **TaxLotId** | **string** | Optional | *No description available.* |
| **AcquisitionDate** | **DateTimeOffset** | Optional | *No description available.* |
| **DaysFromDisposal** | **int** | Optional | *No description available.* |
| **Units** | **decimal** | Optional | *No description available.* |
| **DisallowedLoss** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **AdjustedHoldingStartDate** | **DateTimeOffset** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RealisedGainLossWashSaleReplacement(
    washSaleId: "...",  // optional
    transactionId: "...",  // optional
    taxLotId: "...",  // optional
    acquisitionDate: DateTimeOffset.Now,  // optional
    daysFromDisposal: 0,  // optional
    units: 0.0d,  // optional
    disallowedLoss: new CurrencyAndAmount(...),  // optional
    adjustedHoldingStartDate: DateTimeOffset.Now  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RealisedGainLossWashSaleReplacement>(json);
```

- [CurrencyAndAmount](CurrencyAndAmount.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

