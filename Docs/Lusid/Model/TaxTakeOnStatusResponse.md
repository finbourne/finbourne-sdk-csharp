# Finbourne.Sdk.Lusid.Model.TaxTakeOnStatusResponse

How far the chargeable gains take-on of a Fund or company has got, with the sign-off in force and the history of sign-offs and reopenings.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **FundId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **State** | **string** | Optional | How far the take-on has got: NotStarted when no take-on record is loaded on or before the take-on date, Loaded when records are loaded and a check fails, Reconciled when no check fails and at least one passes, SignedOff when it has been signed off and not reopened. Available values: NotStarted, Loaded, Reconciled, SignedOff. |
| **TakeOnDate** | **DateTimeOffset** | Optional | The take-on date the status is for: the date that was signed off when the take-on is signed off, otherwise the effectiveAt of the request. |
| **AsAt** | **DateTimeOffset** | Optional | The asAt the status was read at. |
| **IsCompany** | **bool** | Optional | True when the Fund is a company, so the checks cover each of its member funds within the return. |
| **Summary** | [TaxTakeOnCheckSummary](TaxTakeOnCheckSummary.md) | Optional | *No description available.* |
| **SignOff** | [TaxTakeOnSignOffDetails](TaxTakeOnSignOffDetails.md) | Optional | *No description available.* |
| **History** | [List&lt;TaxTakeOnHistoryEntry&gt;](TaxTakeOnHistoryEntry.md) | Optional | Every sign-off and reopening of the take-on, oldest first, followed by a LockWithoutSignOff entry when portfolios are locked while no sign-off is in force. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxTakeOnStatusResponse(
    fundId: new ResourceId(...),  // optional
    state: "...",  // optional — How far the take-on has got: NotStarted when no take-on record is loaded on or before the take-on date, Loaded when records are loaded and a check fails, Reconciled when no check fails and at least one passes, SignedOff when it has been signed off and not reopened. Available values: NotStarted, Loaded, Reconciled, SignedOff.
    takeOnDate: DateTimeOffset.Now,  // optional — The take-on date the status is for: the date that was signed off when the take-on is signed off, otherwise the effectiveAt of the request.
    asAt: DateTimeOffset.Now,  // optional — The asAt the status was read at.
    isCompany: true,  // optional — True when the Fund is a company, so the checks cover each of its member funds within the return.
    summary: new TaxTakeOnCheckSummary(...),  // optional
    signOff: new TaxTakeOnSignOffDetails(...),  // optional
    history: new List<TaxTakeOnHistoryEntry>()  // optional — Every sign-off and reopening of the take-on, oldest first, followed by a LockWithoutSignOff entry when portfolios are locked while no sign-off is in force.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxTakeOnStatusResponse>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [TaxTakeOnCheckSummary](TaxTakeOnCheckSummary.md)
- [TaxTakeOnSignOffDetails](TaxTakeOnSignOffDetails.md)
- [TaxTakeOnHistoryEntry](TaxTakeOnHistoryEntry.md) — used in `History`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

