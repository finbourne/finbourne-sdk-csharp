# Finbourne.Sdk.Lusid.Model.TaxTakeOnHistoryEntry

One entry in the history of a chargeable gains take-on: a sign-off, a reopening, or a sign-off withdrawn as it was made.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Action** | **string** | Optional | SignOff, Reopen, Void for a sign-off that was withdrawn as it was made because the take-on records changed underneath it, or LockWithoutSignOff. A LockWithoutSignOff entry is always the last one and is not a recorded step: it reports that portfolios are locked while no sign-off is in force, as a sign-off or a reopening that failed part way leaves them. Sign the take-on off again to complete it, or reopen it to release them. |
| **By** | **string** | Optional | The identifier of the user who took the action. Absent on a LockWithoutSignOff entry. |
| **At** | **DateTimeOffset** | Optional | The datetime the action was taken. On a LockWithoutSignOff entry, the asAt the status was read at. |
| **TakeOnDate** | **DateTimeOffset** | Optional | The take-on date the action applied to. On a LockWithoutSignOff entry, the date the portfolios are locked up to. |
| **ReconciliationAsAt** | **DateTimeOffset?** | Optional | The asAt of the reconciliation that was signed off. Absent on a reopening. |
| **Reason** | **string** | Optional | The reason given for a reopening. On a LockWithoutSignOff entry, the portfolios that are locked and what to do. Absent on a sign-off. |
| **Summary** | [TaxTakeOnCheckSummary](TaxTakeOnCheckSummary.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxTakeOnHistoryEntry(
    action: "...",  // optional — SignOff, Reopen, Void for a sign-off that was withdrawn as it was made because the take-on records changed underneath it, or LockWithoutSignOff. A LockWithoutSignOff entry is always the last one and is not a recorded step: it reports that portfolios are locked while no sign-off is in force, as a sign-off or a reopening that failed part way leaves them. Sign the take-on off again to complete it, or reopen it to release them.
    by: "...",  // optional — The identifier of the user who took the action. Absent on a LockWithoutSignOff entry.
    at: DateTimeOffset.Now,  // optional — The datetime the action was taken. On a LockWithoutSignOff entry, the asAt the status was read at.
    takeOnDate: DateTimeOffset.Now,  // optional — The take-on date the action applied to. On a LockWithoutSignOff entry, the date the portfolios are locked up to.
    reconciliationAsAt: DateTimeOffset.Now,  // optional — The asAt of the reconciliation that was signed off. Absent on a reopening.
    reason: "...",  // optional — The reason given for a reopening. On a LockWithoutSignOff entry, the portfolios that are locked and what to do. Absent on a sign-off.
    summary: new TaxTakeOnCheckSummary(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxTakeOnHistoryEntry>(json);
```

- [TaxTakeOnCheckSummary](TaxTakeOnCheckSummary.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

