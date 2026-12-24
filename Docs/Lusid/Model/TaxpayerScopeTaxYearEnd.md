# Finbourne.Sdk.Lusid.Model.TaxpayerScopeTaxYearEnd

The last day of a taxpayer's tax year, as a month and a day of that month.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Month** | **int** | Required | The month of the last day of the tax year, from 1 to 12. |
| **Day** | **int** | Required | The day of the month of the last day of the tax year. It must be a day the month has in every year, so 29 February is not accepted. 28 February means the last day of February, so a tax year that ends in February ends on 29 February in a leap year. A 52-53 week tax year cannot be stored. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxpayerScopeTaxYearEnd(
    month: 0,  // required — The month of the last day of the tax year, from 1 to 12.
    day: 0  // required — The day of the month of the last day of the tax year. It must be a day the month has in every year, so 29 February is not accepted. 28 February means the last day of February, so a tax year that ends in February ends on 29 February in a leap year. A 52-53 week tax year cannot be stored.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxpayerScopeTaxYearEnd>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

