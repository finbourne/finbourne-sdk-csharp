# Finbourne.Sdk.Lusid.Model.ComplianceRunV3PortfolioGroupResult

One group of a rule that did not succeed within a saved portfolio result.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **GroupKey** | **string** | Optional | *No description available.* |
| **Outcome** | **string** | Optional | Available values: Success, Warning, Failure, MissingData, Errored. |
| **Description** | **string** | Optional | *No description available.* |
| **OrderIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | *No description available.* |
| **MissingData** | [List&lt;ComplianceRunV3MissingDataItem&gt;](ComplianceRunV3MissingDataItem.md) | Optional | *No description available.* |
| **MissingDataCount** | **int** | Optional | *No description available.* |
| **BreachedLimitLevels** | **List&lt;string&gt;** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3PortfolioGroupResult(
    groupKey: "...",  // optional
    outcome: "...",  // optional — Available values: Success, Warning, Failure, MissingData, Errored.
    description: "...",  // optional
    orderIds: new List<ResourceId>(),  // optional
    missingData: new List<ComplianceRunV3MissingDataItem>(),  // optional
    missingDataCount: 0,  // optional
    breachedLimitLevels:   // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3PortfolioGroupResult>(json);
```

- [ResourceId](ResourceId.md)
- [ComplianceRunV3MissingDataItem](ComplianceRunV3MissingDataItem.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

