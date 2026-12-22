# Finbourne.Sdk.Lusid.Model.TaxChangeCause

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Type** | **string** | Required | The kind of change. Available values: TransactionAdded, TransactionAmended, TransactionCancelled, InstrumentEvent, Price, Classification, Override, ConfigurationVersion, Acknowledgement. Price and ConfigurationVersion are never produced, and further values may be added. |
| **Id** | **string** | Required | The identifier of the change: the transaction id for a transaction cause, the instrument event id for an InstrumentEvent, instrument:property for a Classification or an Override, and the row&#39;s itemId for an Acknowledgement. |
| **Description** | **string** | Required | A description of the change. The reason given, for an Acknowledgement. |
| **Portfolio** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **UserId** | **string** | Optional | The user who made the change. Absent where the records do not carry it. |
| **AsAt** | **DateTimeOffset?** | Optional | The asAt the change was made at. Absent where the records do not carry it. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxChangeCause(
    type: "...",  // required — The kind of change. Available values: TransactionAdded, TransactionAmended, TransactionCancelled, InstrumentEvent, Price, Classification, Override, ConfigurationVersion, Acknowledgement. Price and ConfigurationVersion are never produced, and further values may be added.
    id: "...",  // required — The identifier of the change: the transaction id for a transaction cause, the instrument event id for an InstrumentEvent, instrument:property for a Classification or an Override, and the row&#39;s itemId for an Acknowledgement.
    description: "...",  // required — A description of the change. The reason given, for an Acknowledgement.
    portfolio: new ResourceId(...),  // optional
    userId: "...",  // optional — The user who made the change. Absent where the records do not carry it.
    asAt: DateTimeOffset.Now  // optional — The asAt the change was made at. Absent where the records do not carry it.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxChangeCause>(json);
```

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

