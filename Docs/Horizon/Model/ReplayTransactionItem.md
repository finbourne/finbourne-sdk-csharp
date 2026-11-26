# Finbourne.Sdk.Horizon.Model.ReplayTransactionItem

One transaction to replay, named by the portfolio it belongs to.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioScope** | **string** | Required | Scope of the portfolio the transaction belongs to. |
| **PortfolioCode** | **string** | Required | Code of the portfolio the transaction belongs to. |
| **TransactionId** | **string** | Required | The LUSID transaction ID. |
| **SendAsNew** | **bool?** | Optional | Publish the transaction as New even when it is identical to the last row sent. Omitted means false. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new ReplayTransactionItem(
    portfolioScope: "...",  // required — Scope of the portfolio the transaction belongs to.
    portfolioCode: "...",  // required — Code of the portfolio the transaction belongs to.
    transactionId: "...",  // required — The LUSID transaction ID.
    sendAsNew: true  // optional — Publish the transaction as New even when it is identical to the last row sent. Omitted means false.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ReplayTransactionItem>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

