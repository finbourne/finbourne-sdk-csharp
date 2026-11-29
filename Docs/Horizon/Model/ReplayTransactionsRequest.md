# Finbourne.Sdk.Horizon.Model.ReplayTransactionsRequest

Request to replay one or more transactions through a TPF instance. The instance ID is specified in the route path.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Transactions** | [List&lt;ReplayTransactionItem&gt;](ReplayTransactionItem.md) | Required | The transactions to replay, each named by its portfolio. |
| **Mode** | **string** | Required | Replay mode - DryRun (preview only) or Committed (real send). A DryRun previews at most 50 transactions. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new ReplayTransactionsRequest(
    transactions: new List<ReplayTransactionItem>(),  // required — The transactions to replay, each named by its portfolio.
    mode: "..."  // required — Replay mode - DryRun (preview only) or Committed (real send). A DryRun previews at most 50 transactions.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ReplayTransactionsRequest>(json);
```


## Related Models

- [ReplayTransactionItem](ReplayTransactionItem.md) — used in `Transactions`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

