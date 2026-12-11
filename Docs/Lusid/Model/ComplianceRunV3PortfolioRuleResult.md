# Finbourne.Sdk.Lusid.Model.ComplianceRunV3PortfolioRuleResult

One rule's result within a saved portfolio result.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RuleId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **ErrorReason** | **string** | Optional | *No description available.* |
| **SuccessfulGroupCount** | **int** | Optional | *No description available.* |
| **Description** | **string** | Optional | *No description available.* |
| **GroupResults** | [List&lt;ComplianceRunV3PortfolioGroupResult&gt;](ComplianceRunV3PortfolioGroupResult.md) | Optional | *No description available.* |
| **AttachedDirectly** | **bool** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3PortfolioRuleResult(
    ruleId: new ResourceId(...),  // optional
    errorReason: "...",  // optional
    successfulGroupCount: 0,  // optional
    description: "...",  // optional
    groupResults: new List<ComplianceRunV3PortfolioGroupResult>(),  // optional
    attachedDirectly: true  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3PortfolioRuleResult>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ComplianceRunV3PortfolioGroupResult](ComplianceRunV3PortfolioGroupResult.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

