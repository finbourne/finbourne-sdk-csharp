# Finbourne.Sdk.Lusid.Model.ProcessingGroupWorkflowLinkStatus

How the launcher on a Processing Group's workflow compares with the Processing Group.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **State** | **string** | Optional | The state of the launcher that starts the Processing Group&#39;s workflow: NotLinked, WorkflowMissing, LauncherMissing, LauncherOutOfStep or InStep. |
| **Message** | **string** | Optional | A short description of the state. |
| **Differences** | **List&lt;string&gt;** | Optional | The parts of the launcher that differ from the Processing Group when it is out of step, such as its times, time zone or run-as user. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ProcessingGroupWorkflowLinkStatus(
    state: "...",  // optional — The state of the launcher that starts the Processing Group&#39;s workflow: NotLinked, WorkflowMissing, LauncherMissing, LauncherOutOfStep or InStep.
    message: "...",  // optional — A short description of the state.
    differences:   // optional — The parts of the launcher that differ from the Processing Group when it is out of step, such as its times, time zone or run-as user.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ProcessingGroupWorkflowLinkStatus>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

