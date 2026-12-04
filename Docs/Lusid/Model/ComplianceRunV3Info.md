# Finbourne.Sdk.Lusid.Model.ComplianceRunV3Info

A saved V3 compliance run: what it was asked to evaluate, where it is in its lifecycle, and the outcome of each  portfolio whose result has been saved.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **RunType** | **string** | Optional | Available values: Standard, Test. |
| **Schedule** | **string** | Optional | Available values: PreTrade, PostTrade. |
| **PortfolioIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | *No description available.* |
| **RuleIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | *No description available.* |
| **RuleGroupIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | *No description available.* |
| **EvaluationEffectiveAt** | **DateTimeOffset** | Optional | *No description available.* |
| **EvaluationAsAt** | **DateTimeOffset** | Optional | *No description available.* |
| **DefaultRecipeId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **InstigatedAt** | **DateTimeOffset** | Optional | *No description available.* |
| **InstigatedBy** | **string** | Optional | *No description available.* |
| **CompletedAt** | **DateTimeOffset?** | Optional | *No description available.* |
| **Status** | **string** | Optional | Available values: Pending, Running, Completed, Errored, Incomplete. |
| **StatusReason** | **string** | Optional | *No description available.* |
| **PortfolioOutcomes** | [List&lt;ComplianceRunV3PortfolioOutcome&gt;](ComplianceRunV3PortfolioOutcome.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3Info(
    id: new ResourceId(...),  // optional
    runType: "...",  // optional — Available values: Standard, Test.
    schedule: "...",  // optional — Available values: PreTrade, PostTrade.
    portfolioIds: new List<ResourceId>(),  // optional
    ruleIds: new List<ResourceId>(),  // optional
    ruleGroupIds: new List<ResourceId>(),  // optional
    evaluationEffectiveAt: DateTimeOffset.Now,  // optional
    evaluationAsAt: DateTimeOffset.Now,  // optional
    defaultRecipeId: new ResourceId(...),  // optional
    instigatedAt: DateTimeOffset.Now,  // optional
    instigatedBy: "...",  // optional
    completedAt: DateTimeOffset.Now,  // optional
    status: "...",  // optional — Available values: Pending, Running, Completed, Errored, Incomplete.
    statusReason: "...",  // optional
    portfolioOutcomes: new List<ComplianceRunV3PortfolioOutcome>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3Info>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ComplianceRunV3PortfolioOutcome](ComplianceRunV3PortfolioOutcome.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

