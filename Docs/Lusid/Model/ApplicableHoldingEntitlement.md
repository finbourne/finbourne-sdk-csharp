# Finbourne.Sdk.Lusid.Model.ApplicableHoldingEntitlement

What a holding entitlement booked in a portfolio, or why it booked nothing.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **HoldingEntitlementId** | **string** | Required | *No description available.* |
| **PortfolioId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **HoldingEntitlementPortfolioId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **HoldingId** | **long** | Required | *No description available.* |
| **InstrumentScope** | **string** | Required | *No description available.* |
| **LusidInstrumentId** | **string** | Required | *No description available.* |
| **ExDate** | **DateTimeOffset** | Required | *No description available.* |
| **Status** | **string** | Required | *No description available.* |
| **Transactions** | [List&lt;Transaction&gt;](Transaction.md) | Optional | *No description available.* |
| **Diagnostics** | [List&lt;TransactionDiagnostics&gt;](TransactionDiagnostics.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ApplicableHoldingEntitlement(
    holdingEntitlementId: "...",  // required
    portfolioId: new ResourceId(...),  // required
    holdingEntitlementPortfolioId: new ResourceId(...),  // required
    holdingId: 0L,  // required
    instrumentScope: "...",  // required
    lusidInstrumentId: "...",  // required
    exDate: DateTimeOffset.Now,  // required
    status: "...",  // required
    transactions: new List<Transaction>(),  // optional
    diagnostics: new List<TransactionDiagnostics>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ApplicableHoldingEntitlement>(json);
```

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [Transaction](Transaction.md)
- [TransactionDiagnostics](TransactionDiagnostics.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

