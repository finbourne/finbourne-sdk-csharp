# Finbourne.Sdk.Workflow.Model.TaskComment

A Comment on a Task. Adding a Comment does not change the state of the Task it is on
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | **Guid** | Required | The unique identifier of the Comment |
| **TaskId** | **Guid** | Required | The Id of the Task the Comment is on |
| **Text** | **string** | Required | The text of the Comment |
| **VarVersion** | [VersionInfo](VersionInfo.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Workflow.Model;

var instance = new TaskComment(
    id: "...",  // required — The unique identifier of the Comment
    taskId: "...",  // required — The Id of the Task the Comment is on
    text: "...",  // required — The text of the Comment
    varVersion: new VersionInfo(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaskComment>(json);
```

- [VersionInfo](VersionInfo.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

