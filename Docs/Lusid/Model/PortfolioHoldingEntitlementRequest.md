# Finbourne.Sdk.Lusid.Model.PortfolioHoldingEntitlementRequest

A holding entitlement to create or update, with the portfolio it belongs to.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **HoldingEntitlement** | [HoldingEntitlementRequest](HoldingEntitlementRequest.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PortfolioHoldingEntitlementRequest(
    portfolioId: new ResourceId(...),  // required
    holdingEntitlement: new HoldingEntitlementRequest(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PortfolioHoldingEntitlementRequest>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [HoldingEntitlementRequest](HoldingEntitlementRequest.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

