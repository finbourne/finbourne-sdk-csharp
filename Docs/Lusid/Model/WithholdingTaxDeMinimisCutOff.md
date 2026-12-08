# Finbourne.Sdk.Lusid.Model.WithholdingTaxDeMinimisCutOff

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RelationalDatasetDefinitionId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **Portfolio** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **TaxMarket** | **string** | Optional | The tax market the cut-off applies to: the country of the instrument that paid the income, not the tax country of the holder. It is compared exactly and case-sensitively, and it is not trimmed. Omitted for a cut-off that applies to every tax market. |
| **InstrumentType** | **string** | Optional | The instrument type the cut-off applies to: your own class of the instrument that paid the income, the same value as in your withholding tax rate datasets. It is compared exactly and case-sensitively, and it is not trimmed. Omitted for a cut-off that applies to every instrument type. |
| **EffectiveAt** | **DateTimeOffset** | Required | The effective datetime from which the cut-off applies. |
| **CutOffAmount** | **decimal** | Required | The cut-off amount, in the cut-off&#39;s base currency. A withholding tax reclaim claim is de minimis when its outstanding amount, in the base currency of its portfolio at the trade-date rate, is at or below this amount. It must not be negative. At zero, no claim with an amount outstanding is de minimis. |
| **EffectiveAtEntered** | **string** | Required | The effectiveAt datetime as entered when the DataPoint was created. |
| **DataPointVersion** | [DataPointVersion](DataPointVersion.md) | Optional | *No description available.* |
| **BaseCurrency** | **string** | Required | The base currency of the portfolios the cut-off applies to, which is the currency of the cut-off amount. The cut-off applies only to a portfolio with this base currency, and its amount is never converted. It is compared exactly and case-sensitively. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxDeMinimisCutOff(
    relationalDatasetDefinitionId: new ResourceId(...),  // required
    portfolio: new ResourceId(...),  // optional
    taxMarket: "...",  // optional — The tax market the cut-off applies to: the country of the instrument that paid the income, not the tax country of the holder. It is compared exactly and case-sensitively, and it is not trimmed. Omitted for a cut-off that applies to every tax market.
    instrumentType: "...",  // optional — The instrument type the cut-off applies to: your own class of the instrument that paid the income, the same value as in your withholding tax rate datasets. It is compared exactly and case-sensitively, and it is not trimmed. Omitted for a cut-off that applies to every instrument type.
    effectiveAt: DateTimeOffset.Now,  // required — The effective datetime from which the cut-off applies.
    cutOffAmount: 0.0d,  // required — The cut-off amount, in the cut-off&#39;s base currency. A withholding tax reclaim claim is de minimis when its outstanding amount, in the base currency of its portfolio at the trade-date rate, is at or below this amount. It must not be negative. At zero, no claim with an amount outstanding is de minimis.
    effectiveAtEntered: "...",  // required — The effectiveAt datetime as entered when the DataPoint was created.
    dataPointVersion: new DataPointVersion(...),  // optional
    baseCurrency: "..."  // required — The base currency of the portfolios the cut-off applies to, which is the currency of the cut-off amount. The cut-off applies only to a portfolio with this base currency, and its amount is never converted. It is compared exactly and case-sensitively.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxDeMinimisCutOff>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [DataPointVersion](DataPointVersion.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

