# Finbourne.Sdk.Horizon.Model.InstanceRunStatusCount

How many runs have one status.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Status** | **string** | Required | The run status: Queued, Started, Completed, Errored or Interrupted. |
| **Count** | **int** | Required | The number of runs with that status. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new InstanceRunStatusCount(
    status: "...",  // required — The run status: Queued, Started, Completed, Errored or Interrupted.
    count: 0  // required — The number of runs with that status.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<InstanceRunStatusCount>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

