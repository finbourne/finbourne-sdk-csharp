# Finbourne.Sdk.Lusid.Model.ComplianceV3PortfolioAssignmentResponse

The V3 compliance rules attached to a portfolio.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **RuleIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | *No description available.* |
| **AsAt** | **DateTimeOffset** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceV3PortfolioAssignmentResponse(
    portfolioId: new ResourceId(...),  // optional
    ruleIds: new List<ResourceId>(),  // optional
    asAt: DateTimeOffset.Now  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceV3PortfolioAssignmentResponse>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

