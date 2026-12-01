# Finbourne.Sdk.Lusid.Model.TransactionTypeCalculation

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Type** | **string** | Required | The type of calculation to perform |
| **Side** | **string** | Optional | The side to which the calculation is applied. For a PriceComponents calculation, the optional gross side: the residual is that side&#39;s amount less the total of the price components. Omit it when the type has no residual, such as a distribution. |
| **Formula** | **string** | Optional | The formula used to derive the total consideration amount when it is not provided on the transaction |
| **TransactionFeeId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **TransactionFeeCapitalisation** | [TransactionFeeCapitalisation](TransactionFeeCapitalisation.md) | Optional | *No description available.* |
| **Units** | **string** | Optional | The units the per-unit price component rates are multiplied by. Only valid on PriceComponents calculations. Available values: Transaction (the transaction&#39;s units, the default) or UnitsInIssue (the share class&#39;s units in issue at the valuation point). Available values: Transaction, UnitsInIssue. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TransactionTypeCalculation(
    type: "...",  // required — The type of calculation to perform
    side: "...",  // optional — The side to which the calculation is applied. For a PriceComponents calculation, the optional gross side: the residual is that side&#39;s amount less the total of the price components. Omit it when the type has no residual, such as a distribution.
    formula: "...",  // optional — The formula used to derive the total consideration amount when it is not provided on the transaction
    transactionFeeId: new ResourceId(...),  // optional
    transactionFeeCapitalisation: new TransactionFeeCapitalisation(...),  // optional
    units: "..."  // optional — The units the per-unit price component rates are multiplied by. Only valid on PriceComponents calculations. Available values: Transaction (the transaction&#39;s units, the default) or UnitsInIssue (the share class&#39;s units in issue at the valuation point). Available values: Transaction, UnitsInIssue.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TransactionTypeCalculation>(json);
```

- [ResourceId](ResourceId.md)
- [TransactionFeeCapitalisation](TransactionFeeCapitalisation.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

