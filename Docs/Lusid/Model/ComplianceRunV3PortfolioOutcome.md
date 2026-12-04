# Finbourne.Sdk.Lusid.Model.ComplianceRunV3PortfolioOutcome

The outcome of a saved compliance run's result for one portfolio.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **Outcome** | **string** | Optional | Available values: Success, Warning, Failure, MissingData, Errored. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3PortfolioOutcome(
    portfolioId: new ResourceId(...),  // optional
    outcome: "..."  // optional — Available values: Success, Warning, Failure, MissingData, Errored.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3PortfolioOutcome>(json);
```


## Related Models

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

