# Finbourne.Sdk.Horizon.Model.ReplayTransactionOutcome

What a DryRun preview found for one requested item. `Outcome` is Sent, Skipped or Failed, and `Reason` is set for Skipped and Failed.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioScope** | **string** | Required | *No description available.* |
| **PortfolioCode** | **string** | Required | *No description available.* |
| **TransactionId** | **string** | Required | *No description available.* |
| **Outcome** | **string** | Required | *No description available.* |
| **Reason** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new ReplayTransactionOutcome(
    portfolioScope: "...",  // required
    portfolioCode: "...",  // required
    transactionId: "...",  // required
    outcome: "...",  // required
    reason: "..."  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ReplayTransactionOutcome>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

