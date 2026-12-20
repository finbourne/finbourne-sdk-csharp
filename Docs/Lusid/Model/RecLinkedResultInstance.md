# Finbourne.Sdk.Lusid.Model.RecLinkedResultInstance

The home instance of a linked result, with its asAtInstantiated.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstanceId** | [RecInstanceId](RecInstanceId.md) | Required | *No description available.* |
| **AsAtInstantiated** | **DateTimeOffset** | Required | The asAtInstantiated of the linked result&#39;s home instance, so the instance can be labelled without a lookup. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecLinkedResultInstance(
    instanceId: new RecInstanceId(...),  // required
    asAtInstantiated: DateTimeOffset.Now  // required — The asAtInstantiated of the linked result&#39;s home instance, so the instance can be labelled without a lookup.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecLinkedResultInstance>(json);
```


## Related Models

- [RecInstanceId](RecInstanceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

