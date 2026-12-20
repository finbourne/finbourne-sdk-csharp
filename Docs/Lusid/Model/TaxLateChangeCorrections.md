# Finbourne.Sdk.Lusid.Model.TaxLateChangeCorrections

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **From** | **DateTimeOffset** | Required | The start of the tax period, which the ledger was read from. |
| **To** | **DateTimeOffset** | Required | The datetime the ledger was read to: the time of the request. |
| **ReversalTotal** | **decimal** | Required | The capital gain or loss the reversal lines take out of the ledger: the sum of the reversal lines in the realised and unrealised gain and loss buckets, with a gain positive. |
| **TrueUpTotal** | **decimal** | Required | The capital gain or loss the true-up lines put into the ledger, with a gain positive. |
| **NetTotal** | **decimal** | Required | The sum of reversalTotal and trueUpTotal. |
| **LineCount** | **int** | Required | The number of correction rows, however many are listed. |
| **Lines** | [List&lt;TaxLateChangeCorrectionLine&gt;](TaxLateChangeCorrectionLine.md) | Required | The correction lines summed to one row for each transaction, action and economic bucket, ordered by those. At most 500 are listed. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxLateChangeCorrections(
    from: DateTimeOffset.Now,  // required — The start of the tax period, which the ledger was read from.
    to: DateTimeOffset.Now,  // required — The datetime the ledger was read to: the time of the request.
    reversalTotal: 0.0d,  // required — The capital gain or loss the reversal lines take out of the ledger: the sum of the reversal lines in the realised and unrealised gain and loss buckets, with a gain positive.
    trueUpTotal: 0.0d,  // required — The capital gain or loss the true-up lines put into the ledger, with a gain positive.
    netTotal: 0.0d,  // required — The sum of reversalTotal and trueUpTotal.
    lineCount: 0,  // required — The number of correction rows, however many are listed.
    lines: new List<TaxLateChangeCorrectionLine>()  // required — The correction lines summed to one row for each transaction, action and economic bucket, ordered by those. At most 500 are listed.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxLateChangeCorrections>(json);
```

- [TaxLateChangeCorrectionLine](TaxLateChangeCorrectionLine.md) — used in `Lines`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

