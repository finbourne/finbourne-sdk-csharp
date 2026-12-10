# Finbourne.Sdk.Lusid.Model.ComplianceV3ResolvedPortfolioRule

A V3 compliance rule that applies to a portfolio, and how it came to apply.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Rule** | [ComplianceRuleV3Response](ComplianceRuleV3Response.md) | Optional | *No description available.* |
| **Source** | **string** | Optional | Available values: Direct. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceV3ResolvedPortfolioRule(
    rule: new ComplianceRuleV3Response(...),  // optional
    source: "..."  // optional — Available values: Direct.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceV3ResolvedPortfolioRule>(json);
```


## Related Models

- [ComplianceRuleV3Response](ComplianceRuleV3Response.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

