# Finbourne.Sdk.Workflow.Model.CreateTaskCommentRequest

Contains information for adding a Comment to a Task
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Text** | **string** | Required | The text of the Comment |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Workflow.Model;

var instance = new CreateTaskCommentRequest(
    text: "..."  // required — The text of the Comment
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CreateTaskCommentRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

