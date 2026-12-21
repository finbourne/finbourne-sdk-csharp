# Finbourne.Sdk.Lusid.Model.RecognisedLotAmortisation

The amortisation one tax lot recognised on a recognition date, on the units it held, in the holding currency and  in the portfolio currency at its cost rate, with the lot's acquisition date and the cost of those units.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **TaxLotId** | **string** | Optional | *No description available.* |
| **Units** | **decimal** | Optional | *No description available.* |
| **Amortisation** | [AmortisationComponents](AmortisationComponents.md) | Optional | *No description available.* |
| **AmortisationPortfolioCcy** | [AmortisationComponents](AmortisationComponents.md) | Optional | *No description available.* |
| **AcquisitionDate** | **DateTimeOffset** | Optional | *No description available.* |
| **Cost** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **CostPortfolioCcy** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecognisedLotAmortisation(
    taxLotId: "...",  // optional
    units: 0.0d,  // optional
    amortisation: new AmortisationComponents(...),  // optional
    amortisationPortfolioCcy: new AmortisationComponents(...),  // optional
    acquisitionDate: DateTimeOffset.Now,  // optional
    cost: new CurrencyAndAmount(...),  // optional
    costPortfolioCcy: new CurrencyAndAmount(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecognisedLotAmortisation>(json);
```

- [AmortisationComponents](AmortisationComponents.md)
- [AmortisationComponents](AmortisationComponents.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

