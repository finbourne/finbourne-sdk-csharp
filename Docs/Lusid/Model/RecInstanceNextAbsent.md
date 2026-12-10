# Finbourne.Sdk.Lusid.Model.RecInstanceNextAbsent

The first later instance whose latest run did not produce an exception, and that run.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstanceId** | [RecInstanceId](RecInstanceId.md) | Required | *No description available.* |
| **RunNumber** | **int** | Required | The run of that instance that did not produce the exception. |
| **RunAsAt** | **DateTimeOffset** | Required | The asAt datetime of that run, which is when the engine found that the exception was not produced. Filterable. |
| **DatesReconciled** | [RecDatesReconciled](RecDatesReconciled.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecInstanceNextAbsent(
    instanceId: new RecInstanceId(...),  // required
    runNumber: 0,  // required — The run of that instance that did not produce the exception.
    runAsAt: DateTimeOffset.Now,  // required — The asAt datetime of that run, which is when the engine found that the exception was not produced. Filterable.
    datesReconciled: new RecDatesReconciled(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecInstanceNextAbsent>(json);
```


## Related Models

- [RecInstanceId](RecInstanceId.md)
- [RecDatesReconciled](RecDatesReconciled.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

