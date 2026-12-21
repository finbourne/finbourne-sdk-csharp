# Finbourne.Sdk.Lusid.Model.AmortisationComponents

An amount of amortisation and the components it falls under: premium, original issue discount, market discount and  acquisition premium. The components add up to the total.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Total** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **Premium** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **OriginalIssueDiscount** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **MarketDiscount** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |
| **AcquisitionPremium** | [CurrencyAndAmount](CurrencyAndAmount.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AmortisationComponents(
    total: new CurrencyAndAmount(...),  // optional
    premium: new CurrencyAndAmount(...),  // optional
    originalIssueDiscount: new CurrencyAndAmount(...),  // optional
    marketDiscount: new CurrencyAndAmount(...),  // optional
    acquisitionPremium: new CurrencyAndAmount(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AmortisationComponents>(json);
```


## Related Models

- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

