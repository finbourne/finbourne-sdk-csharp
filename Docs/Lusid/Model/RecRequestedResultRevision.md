# Finbourne.Sdk.Lusid.Model.RecRequestedResultRevision

A result flagged for re-review as part of a Request Revisions decision.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RecResultId** | **string** | Required | The id of the result to flag for re-review, as carried on the result itself, e.g. &#39;Holding-break-3&#39;. Resolved within the run this result set is for, or within instanceId when it is given. |
| **CommentText** | **string** | Optional | An optional per-result comment added to the result&#39;s user comments. |
| **InstanceId** | [RecInstanceId](RecInstanceId.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecRequestedResultRevision(
    recResultId: "...",  // required — The id of the result to flag for re-review, as carried on the result itself, e.g. &#39;Holding-break-3&#39;. Resolved within the run this result set is for, or within instanceId when it is given.
    commentText: "...",  // optional — An optional per-result comment added to the result&#39;s user comments.
    instanceId: new RecInstanceId(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecRequestedResultRevision>(json);
```

- [RecInstanceId](RecInstanceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

