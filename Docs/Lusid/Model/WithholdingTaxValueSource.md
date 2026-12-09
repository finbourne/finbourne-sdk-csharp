# Finbourne.Sdk.Lusid.Model.WithholdingTaxValueSource

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Dimension** | **string** | Required | The name of the matching dimension this declaration populates, as it appears in the dataset field schema. A declaration naming a dimension neither dataset has is rejected. The value read for the dimension named investmentCountry is also stamped on the transaction as its tax market, in the property Transaction/system/WhtTaxMarket, so give that dimension a source that reads the instrument&#39;s country. The name is case-sensitive: a dimension with any other name gives no tax market, and a name that differs from it only in case is rejected. The value read for the dimension named instrumentType is also stamped on the transaction as its instrument type, in the property Transaction/system/WhtInstrumentType, so give that dimension a source that reads your own class of the instrument. The name is case-sensitive: a dimension with any other name gives no instrument type, and a name that differs from it only in case is rejected. |
| **Source** | **string** | Optional | Optional. The LUSID field the engine reads the dimension&#39;s value from, addressed in the same syntax used to filter results: a property key in the form Properties[{domain}/{scope}/{code}], such as Properties[Instrument/WithholdingTax/AssetClass] or Properties[Transaction/WithholdingTax/Custodian]; or the name of a field on the entity itself, such as Transaction.TotalConsideration.Currency. Omit it to declare that the dimension is keyed on but not resolved, so only rows leaving that dimension blank match. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxValueSource(
    dimension: "...",  // required — The name of the matching dimension this declaration populates, as it appears in the dataset field schema. A declaration naming a dimension neither dataset has is rejected. The value read for the dimension named investmentCountry is also stamped on the transaction as its tax market, in the property Transaction/system/WhtTaxMarket, so give that dimension a source that reads the instrument&#39;s country. The name is case-sensitive: a dimension with any other name gives no tax market, and a name that differs from it only in case is rejected. The value read for the dimension named instrumentType is also stamped on the transaction as its instrument type, in the property Transaction/system/WhtInstrumentType, so give that dimension a source that reads your own class of the instrument. The name is case-sensitive: a dimension with any other name gives no instrument type, and a name that differs from it only in case is rejected.
    source: "..."  // optional — Optional. The LUSID field the engine reads the dimension&#39;s value from, addressed in the same syntax used to filter results: a property key in the form Properties[{domain}/{scope}/{code}], such as Properties[Instrument/WithholdingTax/AssetClass] or Properties[Transaction/WithholdingTax/Custodian]; or the name of a field on the entity itself, such as Transaction.TotalConsideration.Currency. Omit it to declare that the dimension is keyed on but not resolved, so only rows leaving that dimension blank match.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxValueSource>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

