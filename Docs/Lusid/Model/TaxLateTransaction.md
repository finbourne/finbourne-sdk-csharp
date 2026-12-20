# Finbourne.Sdk.Lusid.Model.TaxLateTransaction

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Portfolio** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **TransactionId** | **string** | Required | The identifier of the transaction. |
| **ChangeType** | **string** | Required | What was done to the transaction. Available values: TransactionAdded, TransactionAmended, TransactionCancelled. |
| **InstrumentId** | **string** | Required | The LUSID unique identifier of the transaction&#39;s instrument. |
| **InstrumentName** | **string** | Optional | The name of the transaction&#39;s instrument. |
| **TransactionType** | **string** | Required | The type of the transaction. |
| **TradeDate** | **DateTimeOffset** | Required | The trade date of the transaction. |
| **SettlementDate** | **DateTimeOffset** | Required | The settlement date of the transaction. |
| **EnteredAt** | **DateTimeOffset?** | Optional | The asAt the change was made at. Absent where the records do not carry it. |
| **UserId** | **string** | Optional | The user who made the change. Absent where the records do not carry it. |
| **InPeriod** | **bool** | Required | Whether the trade date is inside the tax period. A transaction dated before the period is listed as well, because it changes what the period opens with. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxLateTransaction(
    portfolio: new ResourceId(...),  // required
    transactionId: "...",  // required — The identifier of the transaction.
    changeType: "...",  // required — What was done to the transaction. Available values: TransactionAdded, TransactionAmended, TransactionCancelled.
    instrumentId: "...",  // required — The LUSID unique identifier of the transaction&#39;s instrument.
    instrumentName: "...",  // optional — The name of the transaction&#39;s instrument.
    transactionType: "...",  // required — The type of the transaction.
    tradeDate: DateTimeOffset.Now,  // required — The trade date of the transaction.
    settlementDate: DateTimeOffset.Now,  // required — The settlement date of the transaction.
    enteredAt: DateTimeOffset.Now,  // optional — The asAt the change was made at. Absent where the records do not carry it.
    userId: "...",  // optional — The user who made the change. Absent where the records do not carry it.
    inPeriod: true  // required — Whether the trade date is inside the tax period. A transaction dated before the period is listed as well, because it changes what the period opens with.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxLateTransaction>(json);
```


## Related Models

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

