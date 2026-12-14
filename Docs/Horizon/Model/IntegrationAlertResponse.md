# Finbourne.Sdk.Horizon.Model.IntegrationAlertResponse

An alert raised by a monitoring rule on an integration instance, with the actions taken on it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | **long** | Required | *No description available.* |
| **InstanceId** | **string** | Required | *No description available.* |
| **InstanceName** | **string** | Required | *No description available.* |
| **IntegrationType** | **string** | Required | *No description available.* |
| **RuleType** | **string** | Required | *No description available.* |
| **Severity** | **string** | Required | *No description available.* |
| **SeverityLevel** | **int** | Required | *No description available.* |
| **State** | **string** | Required | *No description available.* |
| **AlertKey** | **string** | Required | *No description available.* |
| **RunId** | **string** | Optional | *No description available.* |
| **FirstDetectedAt** | **DateTimeOffset** | Required | *No description available.* |
| **LastDetectedAt** | **DateTimeOffset** | Required | *No description available.* |
| **Details** | **Dictionary&lt;string, string&gt;** | Required | *No description available.* |
| **ResolvedAt** | **DateTimeOffset?** | Optional | *No description available.* |
| **ResolutionReason** | **string** | Optional | *No description available.* |
| **Acknowledgement** | [AlertActionResponse](AlertActionResponse.md) | Optional | *No description available.* |
| **Snooze** | [AlertSnoozeResponse](AlertSnoozeResponse.md) | Optional | *No description available.* |
| **Dismissal** | [AlertActionResponse](AlertActionResponse.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new IntegrationAlertResponse(
    id: 0L,  // required
    instanceId: "...",  // required
    instanceName: "...",  // required
    integrationType: "...",  // required
    ruleType: "...",  // required
    severity: "...",  // required
    severityLevel: 0,  // required
    state: "...",  // required
    alertKey: "...",  // required
    runId: "...",  // optional
    firstDetectedAt: DateTimeOffset.Now,  // required
    lastDetectedAt: DateTimeOffset.Now,  // required
    details: ,  // required
    resolvedAt: DateTimeOffset.Now,  // optional
    resolutionReason: "...",  // optional
    acknowledgement: new AlertActionResponse(...),  // optional
    snooze: new AlertSnoozeResponse(...),  // optional
    dismissal: new AlertActionResponse(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<IntegrationAlertResponse>(json);
```

- [AlertActionResponse](AlertActionResponse.md)
- [AlertSnoozeResponse](AlertSnoozeResponse.md)
- [AlertActionResponse](AlertActionResponse.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

