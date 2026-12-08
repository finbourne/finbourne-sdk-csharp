# Finbourne.Sdk.Lusid.Model.ReclosedClosedPeriod

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **ClosedPeriodId** | **string** | Optional | The unique Id of the Closed Period. The ClosedPeriodId, together with the Timeline Scope and Code, uniquely identifies a Closed Period |
| **Cause** | **string** | Optional | Why the Closed Period is versioned. The available values are: Reclosed, CloseAsAtsRaised, PredecessorReclosed. |
| **Before** | [ClosedPeriodCutOffs](ClosedPeriodCutOffs.md) | Optional | *No description available.* |
| **After** | [ClosedPeriodCutOffs](ClosedPeriodCutOffs.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ReclosedClosedPeriod(
    closedPeriodId: "...",  // optional — The unique Id of the Closed Period. The ClosedPeriodId, together with the Timeline Scope and Code, uniquely identifies a Closed Period
    cause: "...",  // optional — Why the Closed Period is versioned. The available values are: Reclosed, CloseAsAtsRaised, PredecessorReclosed.
    before: new ClosedPeriodCutOffs(...),  // optional
    after: new ClosedPeriodCutOffs(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ReclosedClosedPeriod>(json);
```

- [ClosedPeriodCutOffs](ClosedPeriodCutOffs.md)
- [ClosedPeriodCutOffs](ClosedPeriodCutOffs.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

