# Finbourne.Sdk.Lusid.Model.ClosedPeriodVersion

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **VersionAsAt** | **DateTimeOffset** | Optional | The asAt at which this version was published. Querying with this asAt reads the Timeline as this version left it. |
| **Causes** | **List&lt;string&gt;** | Optional | Why this version was written. The available values are: Created, Reclosed, CloseAsAtsRaised, PredecessorReclosed, RecloseReverted, PredecessorReverted, PostCloseActivitiesChanged, Renamed, Confirmed, Unconfirmed, StatusChanged, PropertiesChanged, CloseAsAtsChanged, DeemedDisposalsChanged. All but Renamed, Confirmed, Unconfirmed, StatusChanged and PropertiesChanged change what the Closed Period contains. CloseAsAtsChanged is a change of cut-offs whose cause is not known. |
| **CutOffs** | [ClosedPeriodCutOffs](ClosedPeriodCutOffs.md) | Optional | *No description available.* |
| **Status** | **string** | Optional | The status of the Closed Period. |
| **BranchStatus** | **string** | Optional | The branch status of the closed period, e.g. Confirmed/Unconfirmed. |
| **DisplayName** | **string** | Optional | The name of the Closed Period. |
| **RootClosedPeriodId** | **string** | Optional | For a version written by a re-close, the Id of the Closed Period that was re-closed. |
| **Reason** | **string** | Optional | For a version written by a re-close, the reason given for it. |
| **UserId** | **string** | Optional | The Id of the user who made the change. |
| **RequestId** | **string** | Optional | The Id of the request that made the change. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ClosedPeriodVersion(
    versionAsAt: DateTimeOffset.Now,  // optional — The asAt at which this version was published. Querying with this asAt reads the Timeline as this version left it.
    causes: ,  // optional — Why this version was written. The available values are: Created, Reclosed, CloseAsAtsRaised, PredecessorReclosed, RecloseReverted, PredecessorReverted, PostCloseActivitiesChanged, Renamed, Confirmed, Unconfirmed, StatusChanged, PropertiesChanged, CloseAsAtsChanged, DeemedDisposalsChanged. All but Renamed, Confirmed, Unconfirmed, StatusChanged and PropertiesChanged change what the Closed Period contains. CloseAsAtsChanged is a change of cut-offs whose cause is not known.
    cutOffs: new ClosedPeriodCutOffs(...),  // optional
    status: "...",  // optional — The status of the Closed Period.
    branchStatus: "...",  // optional — The branch status of the closed period, e.g. Confirmed/Unconfirmed.
    displayName: "...",  // optional — The name of the Closed Period.
    rootClosedPeriodId: "...",  // optional — For a version written by a re-close, the Id of the Closed Period that was re-closed.
    reason: "...",  // optional — For a version written by a re-close, the reason given for it.
    userId: "...",  // optional — The Id of the user who made the change.
    requestId: "..."  // optional — The Id of the request that made the change.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ClosedPeriodVersion>(json);
```

- [ClosedPeriodCutOffs](ClosedPeriodCutOffs.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

