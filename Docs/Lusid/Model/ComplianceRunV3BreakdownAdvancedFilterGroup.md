# Finbourne.Sdk.Lusid.Model.ComplianceRunV3BreakdownAdvancedFilterGroup

One group of a V3 compliance rule's advanced filter, its figure, and whether its items were kept.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Group** | **Dictionary&lt;string, string&gt;** | Optional | *No description available.* |
| **Value** | **decimal?** | Optional | *No description available.* |
| **Limits** | [List&lt;ComplianceRunV3BreakdownLimit&gt;](ComplianceRunV3BreakdownLimit.md) | Optional | *No description available.* |
| **Kept** | **bool** | Optional | *No description available.* |
| **Description** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3BreakdownAdvancedFilterGroup(
    group: ,  // optional
    value: 0.0d,  // optional
    limits: new List<ComplianceRunV3BreakdownLimit>(),  // optional
    kept: true,  // optional
    description: "..."  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3BreakdownAdvancedFilterGroup>(json);
```

- [ComplianceRunV3BreakdownLimit](ComplianceRunV3BreakdownLimit.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

