# Finbourne.Sdk.Horizon.Model.InstanceRunSummaryListResponse

Run counts by status for each integration instance that ran in the window.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **WindowHours** | **int** | Required | The length of the window, in hours, ending now. |
| **Values** | [List&lt;InstanceRunSummary&gt;](InstanceRunSummary.md) | Required | One entry per instance with at least one run in the window. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new InstanceRunSummaryListResponse(
    windowHours: 0,  // required — The length of the window, in hours, ending now.
    values: new List<InstanceRunSummary>()  // required — One entry per instance with at least one run in the window.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<InstanceRunSummaryListResponse>(json);
```

- [InstanceRunSummary](InstanceRunSummary.md) — used in `Values`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

