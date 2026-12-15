# Finbourne.Sdk.Lusid.Model.RecResultAdoptedBy

The later instance that has taken over the review of an open exception, and its latest run that holds it.  List an instance's adopted results by review.adoptedBy.instanceId. Test for an adopter with exists or not exists.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstanceId** | [RecInstanceId](RecInstanceId.md) | Required | *No description available.* |
| **AsAtInstantiated** | **DateTimeOffset** | Required | The asAtInstantiated of the instance that adopted the result. Filterable and sortable. A null sorts last in either direction. |
| **RunNumber** | **int** | Required | The latest run of the adopting instance that holds the result. Filterable and sortable. A null sorts last in either direction. |
| **RunAsAt** | **DateTimeOffset** | Required | The asAt of that run. Filterable and sortable. A null sorts last in either direction. |
| **CarriedForwardDuration** | **string** | Required | runAsAt minus this result&#39;s own runAsAt, as an ISO 8601 duration. Added to streak.openStreak.age, it gives how long the exception has been outstanding. Filterable against ISO 8601 durations, such as gt P2D, and sortable. A null sorts last in either direction. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecResultAdoptedBy(
    instanceId: new RecInstanceId(...),  // required
    asAtInstantiated: DateTimeOffset.Now,  // required — The asAtInstantiated of the instance that adopted the result. Filterable and sortable. A null sorts last in either direction.
    runNumber: 0,  // required — The latest run of the adopting instance that holds the result. Filterable and sortable. A null sorts last in either direction.
    runAsAt: DateTimeOffset.Now,  // required — The asAt of that run. Filterable and sortable. A null sorts last in either direction.
    carriedForwardDuration: "..."  // required — runAsAt minus this result&#39;s own runAsAt, as an ISO 8601 duration. Added to streak.openStreak.age, it gives how long the exception has been outstanding. Filterable against ISO 8601 durations, such as gt P2D, and sortable. A null sorts last in either direction.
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

