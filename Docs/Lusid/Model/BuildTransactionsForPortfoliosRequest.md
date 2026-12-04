# Finbourne.Sdk.Lusid.Model.BuildTransactionsForPortfoliosRequest

The request used to build transactions across a set of transaction portfolios.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioIds** | [List&lt;PortfolioEntityId&gt;](PortfolioEntityId.md) | Required | The transaction portfolios to build transactions for. Each must be a single transaction portfolio, not a portfolio group. Repeated identifiers are built once. |
| **QueryParameters** | [TransactionQueryParameters](TransactionQueryParameters.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new BuildTransactionsForPortfoliosRequest(
    portfolioIds: new List<PortfolioEntityId>(),  // required — The transaction portfolios to build transactions for. Each must be a single transaction portfolio, not a portfolio group. Repeated identifiers are built once.
    queryParameters: new TransactionQueryParameters(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<BuildTransactionsForPortfoliosRequest>(json);
```


## Related Models

- [PortfolioEntityId](PortfolioEntityId.md) — used in `PortfolioIds`
- [TransactionQueryParameters](TransactionQueryParameters.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

