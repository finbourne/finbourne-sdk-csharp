# Finbourne.Sdk.Horizon.Model.ReplayTransactionsResponse

Response from a replay transactions operation. For DryRun, `PayloadOutput` carries the preview payload in the instance's configured output format (CSV or XML) and `Outcomes` holds one entry per requested item; for Committed both are empty.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **BatchReferenceId** | **string** | Required | *No description available.* |
| **Mode** | **string** | Required | *No description available.* |
| **TransactionCount** | **int** | Required | *No description available.* |
| **PayloadOutput** | **string** | Required | *No description available.* |
| **Message** | **string** | Required | *No description available.* |
| **Outcomes** | [List&lt;ReplayTransactionOutcome&gt;](ReplayTransactionOutcome.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new ReplayTransactionsResponse(
    batchReferenceId: "...",  // required
    mode: "...",  // required
    transactionCount: 0,  // required
    payloadOutput: "...",  // required
    message: "...",  // required
    outcomes: new List<ReplayTransactionOutcome>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ReplayTransactionsResponse>(json);
```

- [ReplayTransactionOutcome](ReplayTransactionOutcome.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

