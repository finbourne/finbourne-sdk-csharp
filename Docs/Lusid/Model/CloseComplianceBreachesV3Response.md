# Finbourne.Sdk.Lusid.Model.CloseComplianceBreachesV3Response

The outcome of closing several compliance breaches: those closed, including any already closed, and those that  could not be closed with the reason.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Values** | [List&lt;ComplianceBreachV3Response&gt;](ComplianceBreachV3Response.md) | Required | *No description available.* |
| **Failed** | [Dictionary&lt;string, ErrorDetail&gt;](ErrorDetail.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new CloseComplianceBreachesV3Response(
    values: new List<ComplianceBreachV3Response>(),  // required
    failed: new ErrorDetail(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CloseComplianceBreachesV3Response>(json);
```


## Related Models

- [ComplianceBreachV3Response](ComplianceBreachV3Response.md)
- [ErrorDetail](ErrorDetail.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

