# Finbourne.Sdk.Lusid.Model.AmortisationTakeOnTrueUp

The true-up a reference amortised cost for a tax lot, such as another system's at take-on, makes on its date:  LUSID's amortised cost for the lot less the reference.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **TaxLotId** | **string** | Optional | *No description available.* |
| **TakeOnDate** | **DateTimeOffset** | Optional | *No description available.* |
| **Units** | **decimal** | Optional | *No description available.* |
| **AmortisedCost** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **ReferenceAmortisedCost** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **TrueUp** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **TrueUpPortfolioCcy** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AmortisationTakeOnTrueUp(
    taxLotId: "...",  // optional
    takeOnDate: DateTimeOffset.Now,  // optional
    units: 0.0d,  // optional
    amortisedCost: new CurrencyAndAmount(...),  // optional
    referenceAmortisedCost: new CurrencyAndAmount(...),  // optional
    trueUp: new CurrencyAndAmount(...),  // optional
    trueUpPortfolioCcy: new CurrencyAndAmount(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AmortisationTakeOnTrueUp>(json);
```

- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

