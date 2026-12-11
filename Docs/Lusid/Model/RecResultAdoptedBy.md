# Finbourne.Sdk.Lusid.Model.RecResultAdoptedBy

The later instance that has taken over the review of an open exception, and its latest run that holds it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstanceId** | [RecInstanceId](RecInstanceId.md) | Required | *No description available.* |
| **AsAtInstantiated** | **DateTimeOffset** | Required | The asAtInstantiated of the instance that adopted the result. |
| **RunNumber** | **int** | Required | The latest run of the adopting instance that holds the result. |
| **RunAsAt** | **DateTimeOffset** | Required | The asAt of that run. |
| **CarriedForwardDuration** | **string** | Required | runAsAt minus this result&#39;s own runAsAt, as an ISO 8601 duration. Added to streak.openStreak.age, it gives how long the exception has been outstanding. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecResultAdoptedBy(
    instanceId: new RecInstanceId(...),  // required
    asAtInstantiated: DateTimeOffset.Now,  // required — The asAtInstantiated of the instance that adopted the result.
    runNumber: 0,  // required — The latest run of the adopting instance that holds the result.
    runAsAt: DateTimeOffset.Now,  // required — The asAt of that run.
    carriedForwardDuration: "..."  // required — runAsAt minus this result&#39;s own runAsAt, as an ISO 8601 duration. Added to streak.openStreak.age, it gives how long the exception has been outstanding.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecResultAdoptedBy>(json);
```


## Related Models

- [RecInstanceId](RecInstanceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

