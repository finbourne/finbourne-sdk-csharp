# Finbourne.Sdk.Lusid.Model.ComplianceRunV3RuleBreakdown

What one V3 compliance rule did for one portfolio in one run: every group it made with its figures and limits, every  item in each group and what it contributed, and every item it left out and why.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RunId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **PortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **RuleId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **EffectiveAt** | **DateTimeOffset** | Optional | *No description available.* |
| **AsAt** | **DateTimeOffset** | Optional | *No description available.* |
| **Schedule** | **string** | Optional | Available values: PreTrade, PostTrade. |
| **InstigatedAt** | **DateTimeOffset** | Optional | *No description available.* |
| **CompletedAt** | **DateTimeOffset?** | Optional | *No description available.* |
| **Subject** | **string** | Optional | Available values: Holdings, Orders. |
| **Outcome** | **string** | Optional | Available values: Success, Warning, Failure, MissingData, Errored. |
| **Description** | **string** | Optional | *No description available.* |
| **Unit** | **string** | Optional | Available values: Absolute, Percentage. |
| **PortfolioDenominator** | **decimal?** | Optional | *No description available.* |
| **DenominatorProperty** | **string** | Optional | *No description available.* |
| **DenominatorDescription** | **string** | Optional | *No description available.* |
| **MissingData** | **List&lt;string&gt;** | Optional | *No description available.* |
| **AffectedOrders** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | *No description available.* |
| **ReportCurrency** | **string** | Optional | *No description available.* |
| **Groups** | [List&lt;ComplianceRunV3BreakdownGroup&gt;](ComplianceRunV3BreakdownGroup.md) | Optional | *No description available.* |
| **AdvancedFilterGroups** | [List&lt;ComplianceRunV3BreakdownAdvancedFilterGroup&gt;](ComplianceRunV3BreakdownAdvancedFilterGroup.md) | Optional | *No description available.* |
| **ExcludedItems** | [List&lt;ComplianceRunV3BreakdownExcludedItem&gt;](ComplianceRunV3BreakdownExcludedItem.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3RuleBreakdown(
    runId: new ResourceId(...),  // optional
    portfolioId: new ResourceId(...),  // optional
    ruleId: new ResourceId(...),  // optional
    effectiveAt: DateTimeOffset.Now,  // optional
    asAt: DateTimeOffset.Now,  // optional
    schedule: "...",  // optional — Available values: PreTrade, PostTrade.
    instigatedAt: DateTimeOffset.Now,  // optional
    completedAt: DateTimeOffset.Now,  // optional
    subject: "...",  // optional — Available values: Holdings, Orders.
    outcome: "...",  // optional — Available values: Success, Warning, Failure, MissingData, Errored.
    description: "...",  // optional
    unit: "...",  // optional — Available values: Absolute, Percentage.
    portfolioDenominator: 0.0d,  // optional
    denominatorProperty: "...",  // optional
    denominatorDescription: "...",  // optional
    missingData: ,  // optional
    affectedOrders: new List<ResourceId>(),  // optional
    reportCurrency: "...",  // optional
    groups: new List<ComplianceRunV3BreakdownGroup>(),  // optional
    advancedFilterGroups: new List<ComplianceRunV3BreakdownAdvancedFilterGroup>(),  // optional
    excludedItems: new List<ComplianceRunV3BreakdownExcludedItem>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3RuleBreakdown>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ComplianceRunV3BreakdownGroup](ComplianceRunV3BreakdownGroup.md)
- [ComplianceRunV3BreakdownAdvancedFilterGroup](ComplianceRunV3BreakdownAdvancedFilterGroup.md)
- [ComplianceRunV3BreakdownExcludedItem](ComplianceRunV3BreakdownExcludedItem.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

