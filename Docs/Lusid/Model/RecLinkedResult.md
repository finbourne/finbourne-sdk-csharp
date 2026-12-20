# Finbourne.Sdk.Lusid.Model.RecLinkedResult

A rec result of a different rec type whose items share an identifier with this result's items, the keys that  established the link, and the instance whose run established it. Links are symmetric: the linked result carries  one back with the same linkedInInstance.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | **string** | Required | The id of the linked result, as carried in that result&#39;s own id field, e.g. &#39;CashHolding-break-3&#39;. Unique within the linked result&#39;s own instance. |
| **RecType** | **string** | Required | The rec type of the linked result. Always differs from this result&#39;s rec type. Available values: Holding, CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, External, Instrument, LegalEntity, Portfolio, CustomEntity, Person. |
| **LinkedBy** | [RecLinkedBy](RecLinkedBy.md) | Required | *No description available.* |
| **Instance** | [RecLinkedResultInstance](RecLinkedResultInstance.md) | Required | *No description available.* |
| **LinkedInInstance** | [RecInstanceId](RecInstanceId.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecLinkedResult(
    id: "...",  // required — The id of the linked result, as carried in that result&#39;s own id field, e.g. &#39;CashHolding-break-3&#39;. Unique within the linked result&#39;s own instance.
    recType: "...",  // required — The rec type of the linked result. Always differs from this result&#39;s rec type. Available values: Holding, CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, External, Instrument, LegalEntity, Portfolio, CustomEntity, Person.
    linkedBy: new RecLinkedBy(...),  // required
    instance: new RecLinkedResultInstance(...),  // required
    linkedInInstance: new RecInstanceId(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecLinkedResult>(json);
```

- [RecLinkedBy](RecLinkedBy.md)
- [RecLinkedResultInstance](RecLinkedResultInstance.md)
- [RecInstanceId](RecInstanceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

