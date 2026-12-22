# Finbourne.Sdk.Lusid.Model.TaxChange

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | **string** | Required | An identifier unique within a read, built from the level and the item id. |
| **Level** | **string** | Required | The level of the tax records the item sits at. Available values: ReturnLine, Provision, PoolRecord, Holding, DisposalMatch, Classification, Acknowledgement. A Provision is that of one valuation point of the Tax NAV type and a Classification that of one instrument. An Acknowledgement is not a tax record: it is an acknowledgement of the late changes to a Final return, always Added, with the digest acknowledged and the reason as its fields and who acknowledged and when on its cause. |
| **ItemId** | **string** | Required | The identity of the item within its level, the same at both as-at times. Pass it as itemId, with the level, to compare the one item. A ReturnLine is LineA, LineD or LineLR; a Provision is navTypeCode:valuationPointCode; a Holding is portfolioScope/portfolioCode:instrument; a PoolRecord is a Holding&#39;s id followed by :role; a DisposalMatch is portfolioScope/portfolioCode:transactionId:instrument:matchRule; a Classification is the instrument; an Acknowledgement is its place among the period&#39;s acknowledgements, as six digits. |
| **ChangeType** | **string** | Required | How the item differs between the two as-at times. Available values: Added (known only at toAsAt), Removed (known only at fromAsAt), Changed. |
| **TaxPeriod** | [TaxAccountingPeriod](TaxAccountingPeriod.md) | Required | *No description available.* |
| **PeriodClosed** | **bool** | Required | Whether the period&#39;s tax return was Final at toAsAt. |
| **Portfolio** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **InstrumentId** | **string** | Optional | The LUSID unique identifier of the item&#39;s instrument. Absent for an item with no instrument. |
| **InstrumentName** | **string** | Optional | The name of the item&#39;s instrument at toAsAt. Absent for an item with no instrument. |
| **Description** | **string** | Required | A description of the item. |
| **Fields** | [List&lt;TaxChangeField&gt;](TaxChangeField.md) | Required | Every figure of the item at the two as-at times, whether or not it changed. |
| **Causes** | [List&lt;TaxChangeCause&gt;](TaxChangeCause.md) | Required | The changes written after fromAsAt and no later than toAsAt that explain the row. Empty where no cause can be attributed. More than one where several changes explain it. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxChange(
    id: "...",  // required — An identifier unique within a read, built from the level and the item id.
    level: "...",  // required — The level of the tax records the item sits at. Available values: ReturnLine, Provision, PoolRecord, Holding, DisposalMatch, Classification, Acknowledgement. A Provision is that of one valuation point of the Tax NAV type and a Classification that of one instrument. An Acknowledgement is not a tax record: it is an acknowledgement of the late changes to a Final return, always Added, with the digest acknowledged and the reason as its fields and who acknowledged and when on its cause.
    itemId: "...",  // required — The identity of the item within its level, the same at both as-at times. Pass it as itemId, with the level, to compare the one item. A ReturnLine is LineA, LineD or LineLR; a Provision is navTypeCode:valuationPointCode; a Holding is portfolioScope/portfolioCode:instrument; a PoolRecord is a Holding&#39;s id followed by :role; a DisposalMatch is portfolioScope/portfolioCode:transactionId:instrument:matchRule; a Classification is the instrument; an Acknowledgement is its place among the period&#39;s acknowledgements, as six digits.
    changeType: "...",  // required — How the item differs between the two as-at times. Available values: Added (known only at toAsAt), Removed (known only at fromAsAt), Changed.
    taxPeriod: new TaxAccountingPeriod(...),  // required
    periodClosed: true,  // required — Whether the period&#39;s tax return was Final at toAsAt.
    portfolio: new ResourceId(...),  // optional
    instrumentId: "...",  // optional — The LUSID unique identifier of the item&#39;s instrument. Absent for an item with no instrument.
    instrumentName: "...",  // optional — The name of the item&#39;s instrument at toAsAt. Absent for an item with no instrument.
    description: "...",  // required — A description of the item.
    fields: new List<TaxChangeField>(),  // required — Every figure of the item at the two as-at times, whether or not it changed.
    causes: new List<TaxChangeCause>()  // required — The changes written after fromAsAt and no later than toAsAt that explain the row. Empty where no cause can be attributed. More than one where several changes explain it.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxChange>(json);
```

- [TaxAccountingPeriod](TaxAccountingPeriod.md)
- [ResourceId](ResourceId.md)
- [TaxChangeField](TaxChangeField.md) — used in `Fields`
- [TaxChangeCause](TaxChangeCause.md) — used in `Causes`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

