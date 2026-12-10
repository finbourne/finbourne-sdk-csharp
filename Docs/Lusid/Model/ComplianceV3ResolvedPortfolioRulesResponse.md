# Finbourne.Sdk.Lusid.Model.ComplianceV3ResolvedPortfolioRulesResponse

The V3 compliance rules that apply to a portfolio, each with its definition and how it came to apply.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **AsAt** | **DateTimeOffset** | Optional | *No description available.* |
| **Rules** | [List&lt;ComplianceV3ResolvedPortfolioRule&gt;](ComplianceV3ResolvedPortfolioRule.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceV3ResolvedPortfolioRulesResponse(
    portfolioId: new ResourceId(...),  // optional
    asAt: DateTimeOffset.Now,  // optional
    rules: new List<ComplianceV3ResolvedPortfolioRule>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceV3ResolvedPortfolioRulesResponse>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ComplianceV3ResolvedPortfolioRule](ComplianceV3ResolvedPortfolioRule.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

