# Finbourne.Sdk.Lusid.Model.ComplianceRunV3BreakdownLimit

One threshold on one side of a V3 compliance rule's check, and whether a value is within it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Level** | **string** | Optional | Available values: HardFailure, SoftFailure, HardWarning, SoftWarning. |
| **Side** | **string** | Optional | Available values: Upper, Lower. |
| **Value** | **decimal?** | Optional | *No description available.* |
| **Inclusive** | **bool** | Optional | *No description available.* |
| **Source** | **string** | Optional | *No description available.* |
| **WithinLimit** | **bool?** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceRunV3BreakdownLimit(
    level: "...",  // optional — Available values: HardFailure, SoftFailure, HardWarning, SoftWarning.
    side: "...",  // optional — Available values: Upper, Lower.
    value: 0.0d,  // optional
    inclusive: true,  // optional
    source: "...",  // optional
    withinLimit: true  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceRunV3BreakdownLimit>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

