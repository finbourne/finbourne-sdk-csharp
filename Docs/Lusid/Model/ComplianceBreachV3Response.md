# Finbourne.Sdk.Lusid.Model.ComplianceBreachV3Response

A post-trade compliance breach as returned by the API: one episode of a V3 compliance rule breaching for one  portfolio and one group of the rule's grouping, from the instant it was first raised, with every run that has seen it, oldest first.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **RuleId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **PortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **Group** | **string** | Optional | *No description available.* |
| **Type** | **string** | Optional | Available values: Warning, Failure. |
| **BreachedLimitLevels** | **List&lt;string&gt;** | Optional | *No description available.* |
| **Status** | **string** | Optional | Available values: Open, Resolved, Closed. |
| **EffectiveAt** | **DateTimeOffset** | Optional | *No description available.* |
| **AsAt** | **DateTimeOffset** | Optional | *No description available.* |
| **Runs** | [List&lt;ComplianceBreachV3RunResponse&gt;](ComplianceBreachV3RunResponse.md) | Optional | *No description available.* |
| **ClosedAt** | **DateTimeOffset?** | Optional | *No description available.* |
| **CloseReason** | **string** | Optional | *No description available.* |
| **Description** | **string** | Optional | *No description available.* |
| **WorkflowTaskDefinitionId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **WorkflowTaskId** | **string** | Optional | *No description available.* |
| **Properties** | [Dictionary&lt;string, PerpetualProperty&gt;](PerpetualProperty.md) | Optional | *No description available.* |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceBreachV3Response(
    id: new ResourceId(...),  // optional
    ruleId: new ResourceId(...),  // optional
    portfolioId: new ResourceId(...),  // optional
    group: "...",  // optional
    type: "...",  // optional — Available values: Warning, Failure.
    breachedLimitLevels: ,  // optional
    status: "...",  // optional — Available values: Open, Resolved, Closed.
    effectiveAt: DateTimeOffset.Now,  // optional
    asAt: DateTimeOffset.Now,  // optional
    runs: new List<ComplianceBreachV3RunResponse>(),  // optional
    closedAt: DateTimeOffset.Now,  // optional
    closeReason: "...",  // optional
    description: "...",  // optional
    workflowTaskDefinitionId: new ResourceId(...),  // optional
    workflowTaskId: "...",  // optional
    properties: new PerpetualProperty(...),  // optional
    varVersion: new ModelVersion(...),  // optional
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceBreachV3Response>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ComplianceBreachV3RunResponse](ComplianceBreachV3RunResponse.md)
- [ResourceId](ResourceId.md)
- [PerpetualProperty](PerpetualProperty.md)
- [ModelVersion](ModelVersion.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

