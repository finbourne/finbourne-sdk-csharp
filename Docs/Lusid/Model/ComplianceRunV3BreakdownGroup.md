# Finbourne.Sdk.Lusid.Model.ComplianceRunV3BreakdownGroup

One group of a V3 compliance rule breakdown, its figures, its limits and its items.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **GroupKey** | **string** | Optional | *No description available.* |
| **Group** | **Dictionary&lt;string, string&gt;** | Optional | *No description available.* |
| **Outcome** | **string** | Optional | Available values: Success, Warning, Failure, MissingData, Errored. |
| **Description** | **string** | Optional | *No description available.* |
| **Value** | **decimal?** | Optional | *No description available.* |
| **Numerator** | **decimal?** | Optional | *No description available.* |
| **Denominator** | **decimal?** | Optional | *No description available.* |
| **Limits** | [List&lt;ComplianceRunV3BreakdownLimit&gt;](ComplianceRunV3BreakdownLimit.md) | Optional | *No description available.* |
| **MissingData** | **List&lt;string&gt;** | Optional | *No description available.* |
| **Items** | [List&lt;ComplianceRunV3BreakdownItem&gt;](ComplianceRunV3BreakdownItem.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3BreakdownGroup(
    groupKey: "...",  // optional
    group: ,  // optional
    outcome: "...",  // optional — Available values: Success, Warning, Failure, MissingData, Errored.
    description: "...",  // optional
    value: 0.0d,  // optional
    numerator: 0.0d,  // optional
    denominator: 0.0d,  // optional
    limits: new List<ComplianceRunV3BreakdownLimit>(),  // optional
    missingData: ,  // optional
    items: new List<ComplianceRunV3BreakdownItem>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3BreakdownGroup>(json);
```

- [ComplianceRunV3BreakdownLimit](ComplianceRunV3BreakdownLimit.md)
- [ComplianceRunV3BreakdownItem](ComplianceRunV3BreakdownItem.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

