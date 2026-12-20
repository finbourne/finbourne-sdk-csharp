# Finbourne.Sdk.Horizon.Model.InstanceRunCounts

Run counts of one instance.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Total** | **int** | Required | The number of runs in the window: the sum of the status counts. |
| **StatusCounts** | [List&lt;InstanceRunStatusCount&gt;](InstanceRunStatusCount.md) | Required | The number of runs in each status that has at least one, most frequent first. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new InstanceRunCounts(
    total: 0,  // required — The number of runs in the window: the sum of the status counts.
    statusCounts: new List<InstanceRunStatusCount>()  // required — The number of runs in each status that has at least one, most frequent first.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<InstanceRunCounts>(json);
```

- [InstanceRunStatusCount](InstanceRunStatusCount.md) — used in `StatusCounts`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

