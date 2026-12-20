# Finbourne.Sdk.Horizon.Model.InstanceRunSummary

The runs of one integration instance in the window.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **IntegrationType** | **string** | Required | The integration type of the instance. |
| **InstanceId** | **string** | Required | The identifier of the instance. |
| **RunSummary** | [InstanceRunCounts](InstanceRunCounts.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new InstanceRunSummary(
    integrationType: "...",  // required — The integration type of the instance.
    instanceId: "...",  // required — The identifier of the instance.
    runSummary: new InstanceRunCounts(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<InstanceRunSummary>(json);
```

- [InstanceRunCounts](InstanceRunCounts.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

