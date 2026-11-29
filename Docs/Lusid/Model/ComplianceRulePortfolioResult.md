# Finbourne.Sdk.Lusid.Model.ComplianceRulePortfolioResult

A rule's result for one portfolio it was assigned to.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Portfolio** | [ComplianceRuleResultPortfolioDetail](ComplianceRuleResultPortfolioDetail.md) | Required | *No description available.* |
| **Status** | **string** | Required | *No description available.* |
| **GroupCounts** | [ComplianceBreakdownGroupCounts](ComplianceBreakdownGroupCounts.md) | Required | *No description available.* |
| **GroupIds** | **List&lt;int&gt;** | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRulePortfolioResult(
    portfolio: new ComplianceRuleResultPortfolioDetail(...),  // required
    status: "...",  // required
    groupCounts: new ComplianceBreakdownGroupCounts(...),  // required
    groupIds:   // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRulePortfolioResult>(json);
```


## Related Models

- [ComplianceRuleResultPortfolioDetail](ComplianceRuleResultPortfolioDetail.md)
- [ComplianceBreakdownGroupCounts](ComplianceBreakdownGroupCounts.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

