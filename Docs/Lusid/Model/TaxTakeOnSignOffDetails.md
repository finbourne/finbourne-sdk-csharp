# Finbourne.Sdk.Lusid.Model.TaxTakeOnSignOffDetails

The sign-off of a chargeable gains take-on: who signed it off, when, and the reconciliation they signed.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **SignedOffBy** | **string** | Optional | The identifier of the user who signed the take-on off. |
| **SignedOffAt** | **DateTimeOffset** | Optional | The datetime the take-on was signed off. |
| **TakeOnDate** | **DateTimeOffset** | Optional | The take-on date that was signed off. While the sign-off is in force, no set holdings, adjust holdings or cancellation of either dated on or before it is accepted on a locked portfolio. |
| **ReconciliationAsAt** | **DateTimeOffset** | Optional | The asAt of the reconciliation that was signed off. |
| **Summary** | [TaxTakeOnCheckSummary](TaxTakeOnCheckSummary.md) | Optional | *No description available.* |
| **LockedFunds** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | The scope and code of each fund whose portfolios the sign-off locks: the fund itself and, for a company, each member fund within its return. Every portfolio of each fund is locked, the fund&#39;s own portfolios as well as those its tax figures are read from. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxTakeOnSignOffDetails(
    signedOffBy: "...",  // optional — The identifier of the user who signed the take-on off.
    signedOffAt: DateTimeOffset.Now,  // optional — The datetime the take-on was signed off.
    takeOnDate: DateTimeOffset.Now,  // optional — The take-on date that was signed off. While the sign-off is in force, no set holdings, adjust holdings or cancellation of either dated on or before it is accepted on a locked portfolio.
    reconciliationAsAt: DateTimeOffset.Now,  // optional — The asAt of the reconciliation that was signed off.
    summary: new TaxTakeOnCheckSummary(...),  // optional
    lockedFunds: new List<ResourceId>()  // optional — The scope and code of each fund whose portfolios the sign-off locks: the fund itself and, for a company, each member fund within its return. Every portfolio of each fund is locked, the fund&#39;s own portfolios as well as those its tax figures are read from.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxTakeOnSignOffDetails>(json);
```

- [TaxTakeOnCheckSummary](TaxTakeOnCheckSummary.md)
- [ResourceId](ResourceId.md) — used in `LockedFunds`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

