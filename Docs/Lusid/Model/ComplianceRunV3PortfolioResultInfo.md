# Finbourne.Sdk.Lusid.Model.ComplianceRunV3PortfolioResultInfo

A saved V3 compliance run's result for one portfolio: the portfolio's outcome and the result of each rule  evaluated. It carries the run's type, schedule and evaluation datetimes so results can be searched without the run.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **RunId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **PortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **RunType** | **string** | Optional | Available values: Standard, Test. |
| **Schedule** | **string** | Optional | Available values: PreTrade, PostTrade. |
| **EvaluationEffectiveAt** | **DateTimeOffset** | Optional | *No description available.* |
| **EvaluationAsAt** | **DateTimeOffset** | Optional | *No description available.* |
| **InstigatedAt** | **DateTimeOffset** | Optional | *No description available.* |
| **Outcome** | **string** | Optional | Available values: Success, Warning, Failure, MissingData, Errored. |
| **ErrorReason** | **string** | Optional | *No description available.* |
| **RuleResults** | [List&lt;ComplianceRunV3PortfolioRuleResult&gt;](ComplianceRunV3PortfolioRuleResult.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3PortfolioResultInfo(
    id: new ResourceId(...),  // optional
    runId: new ResourceId(...),  // optional
    portfolioId: new ResourceId(...),  // optional
    runType: "...",  // optional — Available values: Standard, Test.
    schedule: "...",  // optional — Available values: PreTrade, PostTrade.
    evaluationEffectiveAt: DateTimeOffset.Now,  // optional
    evaluationAsAt: DateTimeOffset.Now,  // optional
    instigatedAt: DateTimeOffset.Now,  // optional
    outcome: "...",  // optional — Available values: Success, Warning, Failure, MissingData, Errored.
    errorReason: "...",  // optional
    ruleResults: new List<ComplianceRunV3PortfolioRuleResult>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3PortfolioResultInfo>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ComplianceRunV3PortfolioRuleResult](ComplianceRunV3PortfolioRuleResult.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

