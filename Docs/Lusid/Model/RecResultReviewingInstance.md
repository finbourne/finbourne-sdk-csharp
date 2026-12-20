# Finbourne.Sdk.Lusid.Model.RecResultReviewingInstance

The instance whose review a result is in, or was last in: the instance in review.adoptedBy when the result is adopted, otherwise the result's own instance.  Always populated. It does not change when that instance locks.  List everything in an instance's review, its own results and those it adopted, by review.reviewingInstance.instanceId.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstanceId** | [RecInstanceId](RecInstanceId.md) | Required | *No description available.* |
| **AsAtInstantiated** | **DateTimeOffset** | Required | The asAtInstantiated of that instance. Filterable and sortable. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecResultReviewingInstance(
    instanceId: new RecInstanceId(...),  // required
    asAtInstantiated: DateTimeOffset.Now  // required — The asAtInstantiated of that instance. Filterable and sortable.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecResultReviewingInstance>(json);
```


## Related Models

- [RecInstanceId](RecInstanceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

