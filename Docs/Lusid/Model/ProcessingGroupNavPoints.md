# Finbourne.Sdk.Lusid.Model.ProcessingGroupNavPoints

The NAV points of a Processing Group in a window, each with the members due at it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **ProcessingGroupId** | **string** | Optional | The internal identifier of the Processing Group, which does not change while the group exists and is not reused by a group deleted and created again with the same scope and code. Runs and history are keyed on it. |
| **Values** | [List&lt;ProcessingGroupNavPoint&gt;](ProcessingGroupNavPoint.md) | Optional | The NAV points in the window, in order, each with the members due at it. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ProcessingGroupNavPoints(
    processingGroupId: "...",  // optional — The internal identifier of the Processing Group, which does not change while the group exists and is not reused by a group deleted and created again with the same scope and code. Runs and history are keyed on it.
    values: new List<ProcessingGroupNavPoint>()  // optional — The NAV points in the window, in order, each with the members due at it.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ProcessingGroupNavPoints>(json);
```

- [ProcessingGroupNavPoint](ProcessingGroupNavPoint.md) — used in `Values`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

