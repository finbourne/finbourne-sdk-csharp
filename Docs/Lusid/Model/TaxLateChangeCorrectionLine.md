# Finbourne.Sdk.Lusid.Model.TaxLateChangeCorrectionLine

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **TransactionId** | **string** | Required | The identifier of the transaction, or other source, the lines were posted for. |
| **JournalEntryAction** | **string** | Required | Whether the lines reverse what the ledger held or post it again. Available values: Reversal, TrueUp. |
| **AccountingDate** | **DateTimeOffset** | Required | The earliest date the lines are accounted for on. |
| **ActivityDate** | **DateTimeOffset** | Required | The earliest date of the activity the lines correct. |
| **InstrumentId** | **string** | Optional | The LUSID unique identifier of the lines&#39; instrument: the security&#39;s, where the lines are on a security and on the cash it settles in. |
| **EconomicBucket** | **string** | Required | The economic bucket of the lines. |
| **BaseAmount** | **decimal** | Required | The sum of the lines in the base currency of the Fund, signed as the ledger signs them: a debit is positive. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxLateChangeCorrectionLine(
    transactionId: "...",  // required — The identifier of the transaction, or other source, the lines were posted for.
    journalEntryAction: "...",  // required — Whether the lines reverse what the ledger held or post it again. Available values: Reversal, TrueUp.
    accountingDate: DateTimeOffset.Now,  // required — The earliest date the lines are accounted for on.
    activityDate: DateTimeOffset.Now,  // required — The earliest date of the activity the lines correct.
    instrumentId: "...",  // optional — The LUSID unique identifier of the lines&#39; instrument: the security&#39;s, where the lines are on a security and on the cash it settles in.
    economicBucket: "...",  // required — The economic bucket of the lines.
    baseAmount: 0.0d  // required — The sum of the lines in the base currency of the Fund, signed as the ledger signs them: a debit is positive.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxLateChangeCorrectionLine>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

