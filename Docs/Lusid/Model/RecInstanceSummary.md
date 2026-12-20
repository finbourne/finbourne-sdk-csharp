# Finbourne.Sdk.Lusid.Model.RecInstanceSummary

A lightweight view of the rec instance, nested on each result set. It carries the instance-level  status, which is how a result set surfaces the instance's running/locked state to the dashboard.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | [RecInstanceId](RecInstanceId.md) | Required | *No description available.* |
| **RecDefinitionId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **RecDefinitionDisplayName** | **string** | Required | The display name of the rec definition the rec was instantiated for, as it stood as-at instantiation. Not re-synchronised if the definition is later renamed. |
| **AsAtInstantiated** | **DateTimeOffset** | Required | The asAt datetime at which the instance was first created. |
| **Status** | **string** | Required | The instance-level lifecycle rollup. Available values: Running, Failures, ReviewAndApproval, AllApproved, Locked. |
| **AsAtLocked** | **DateTimeOffset?** | Optional | The wall-clock time the lock action was performed. Null when the instance has not been locked. |
| **CurrentUserCapabilities** | [Dictionary&lt;string, RecCapability&gt;](RecCapability.md) | Required | The lifecycle transitions that the calling user can try on the instance, keyed by name: reRun, lock and unlock. Every key is always present. Evaluated for the calling user at the asAt of the response, so it cannot be filtered or sorted on. The transition endpoint checks the gates again. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecInstanceSummary(
    id: new RecInstanceId(...),  // required
    recDefinitionId: new ResourceId(...),  // required
    recDefinitionDisplayName: "...",  // required — The display name of the rec definition the rec was instantiated for, as it stood as-at instantiation. Not re-synchronised if the definition is later renamed.
    asAtInstantiated: DateTimeOffset.Now,  // required — The asAt datetime at which the instance was first created.
    status: "...",  // required — The instance-level lifecycle rollup. Available values: Running, Failures, ReviewAndApproval, AllApproved, Locked.
    asAtLocked: DateTimeOffset.Now,  // optional — The wall-clock time the lock action was performed. Null when the instance has not been locked.
    currentUserCapabilities: new RecCapability(...)  // required — The lifecycle transitions that the calling user can try on the instance, keyed by name: reRun, lock and unlock. Every key is always present. Evaluated for the calling user at the asAt of the response, so it cannot be filtered or sorted on. The transition endpoint checks the gates again.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecInstanceSummary>(json);
```


## Related Models

- [RecInstanceId](RecInstanceId.md)
- [ResourceId](ResourceId.md)
- [RecCapability](RecCapability.md) — used in `CurrentUserCapabilities`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

