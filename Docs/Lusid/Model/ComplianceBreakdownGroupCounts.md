# Finbourne.Sdk.Lusid.Model.ComplianceBreakdownGroupCounts

The number of a rule's breakdown groups measured on a portfolio, by status.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Passed** | **int** | Required | *No description available.* |
| **Warning** | **int** | Required | *No description available.* |
| **Failed** | **int** | Required | *No description available.* |
| **MissingData** | **int** | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceBreakdownGroupCounts(
    passed: 0,  // required
    warning: 0,  // required
    failed: 0,  // required
    missingData: 0  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceBreakdownGroupCounts>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

