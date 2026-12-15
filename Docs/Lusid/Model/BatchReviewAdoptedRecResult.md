# Finbourne.Sdk.Lusid.Model.BatchReviewAdoptedRecResult

A result of an earlier instance that the batch item's instance has adopted, named by its id in its home instance.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RecResultId** | **string** | Required | The result&#39;s id within its home instance, e.g. &#39;Holding-break-3&#39;. |
| **InstanceId** | [RecInstanceId](RecInstanceId.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new BatchReviewAdoptedRecResult(
    recResultId: "...",  // required — The result&#39;s id within its home instance, e.g. &#39;Holding-break-3&#39;.
    instanceId: new RecInstanceId(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<BatchReviewAdoptedRecResult>(json);
```

- [RecInstanceId](RecInstanceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

