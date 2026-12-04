# Finbourne.Sdk.Lusid.Model.RunComplianceV3Request

A request to run one or more V3 compliance rules against one or more individual portfolios, valuing  holdings with the supplied recipe. Each portfolio is evaluated on its own. The pre-trade variant  additionally includes each portfolio's live order flow.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RuleIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Required | *No description available.* |
| **PortfolioIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Required | *No description available.* |
| **RecipeId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **EvaluationEffectiveAt** | **DateTimeOffset?** | Optional | *No description available.* |
| **EvaluationAsAt** | **DateTimeOffset?** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RunComplianceV3Request(
    ruleIds: new List<ResourceId>(),  // required
    portfolioIds: new List<ResourceId>(),  // required
    recipeId: new ResourceId(...),  // required
    evaluationEffectiveAt: DateTimeOffset.Now,  // optional
    evaluationAsAt: DateTimeOffset.Now  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RunComplianceV3Request>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

