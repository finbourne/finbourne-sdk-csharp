# Finbourne.Sdk.Lusid.Model.ComplianceBreachV3RunResponse

One compliance run that saw a breach: the run, the instant it evaluated at, and the result it had for the breach's  rule, portfolio and group.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RunId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **EvaluatedAt** | **DateTimeOffset** | Optional | *No description available.* |
| **Result** | **string** | Optional | Available values: Success, Warning, Failure. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ComplianceBreachV3RunResponse(
    runId: new ResourceId(...),  // optional
    evaluatedAt: DateTimeOffset.Now,  // optional
    result: "..."  // optional — Available values: Success, Warning, Failure.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ComplianceBreachV3RunResponse>(json);
```


## Related Models

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

