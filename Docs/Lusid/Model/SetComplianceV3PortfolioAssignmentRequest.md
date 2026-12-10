# Finbourne.Sdk.Lusid.Model.SetComplianceV3PortfolioAssignmentRequest

The V3 compliance rules to attach to a portfolio, replacing those attached to it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RuleIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SetComplianceV3PortfolioAssignmentRequest(
    ruleIds: new List<ResourceId>()  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SetComplianceV3PortfolioAssignmentRequest>(json);
```


## Related Models

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

