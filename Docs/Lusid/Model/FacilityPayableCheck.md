# Finbourne.Sdk.Lusid.Model.FacilityPayableCheck

A Facility's principal balance checked against the facility payable in the Fund's journal, at every date.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Status** | **string** | Required | The outcome. Available values: Agrees (the principal balance equals the payable at every date), Differs (they differ on at least one date, listed in differences, or payable lines name the Facility in another currency, listed in otherCurrencyLines), NotAvailable (the Fund&#39;s journal could not be read; see reason). |
| **PayableAccounts** | **List&lt;string&gt;** | Required | The general ledger accounts the Fund&#39;s posting rules mapped the Facility&#39;s principal lines to. |
| **Balance** | **decimal** | Required | The Facility&#39;s principal balance after its last movement, events in Booking status left out. |
| **Payable** | **decimal** | Required | The principal on the facility payable naming the Facility after its last line, the lines of events in Booking status left out. |
| **Differences** | [List&lt;FacilityPayableDifference&gt;](FacilityPayableDifference.md) | Required | Every date on which the principal balance and the payable differ, each as it stands at the end of that date. |
| **InFlightLines** | [List&lt;FacilityPayableLine&gt;](FacilityPayableLine.md) | Required | The payable lines of events still in Booking status, left out of the comparison as their movements are. |
| **UnexplainedLines** | [List&lt;FacilityPayableLine&gt;](FacilityPayableLine.md) | Required | Principal lines naming the Facility that no facility event or allocation event booked, such as hand-keyed principal. They are in the comparison, so they show as differences. |
| **UnattributedLines** | [List&lt;FacilityPayableLine&gt;](FacilityPayableLine.md) | Required | Principal lines of the Fund that name no Facility, so no Facility&#39;s balance carries them. Listed as breaks; they are not compared. |
| **Reason** | **string** | Optional | Why the check could not be made, when the status is NotAvailable; or, otherwise, that the Fund&#39;s journal could not be read to the asAt and was read only to the Facility&#39;s last movement, so a payable line after it is not seen. |
| **OtherCurrencyLines** | [List&lt;FacilityPayableLine&gt;](FacilityPayableLine.md) | Required | Principal lines naming the Facility in a currency other than the Facility&#39;s. A Facility is drawn and repaid in its own currency, so they are not converted or compared, and make the status Differs. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FacilityPayableCheck(
    status: "...",  // required — The outcome. Available values: Agrees (the principal balance equals the payable at every date), Differs (they differ on at least one date, listed in differences, or payable lines name the Facility in another currency, listed in otherCurrencyLines), NotAvailable (the Fund&#39;s journal could not be read; see reason).
    payableAccounts: ,  // required — The general ledger accounts the Fund&#39;s posting rules mapped the Facility&#39;s principal lines to.
    balance: 0.0d,  // required — The Facility&#39;s principal balance after its last movement, events in Booking status left out.
    payable: 0.0d,  // required — The principal on the facility payable naming the Facility after its last line, the lines of events in Booking status left out.
    differences: new List<FacilityPayableDifference>(),  // required — Every date on which the principal balance and the payable differ, each as it stands at the end of that date.
    inFlightLines: new List<FacilityPayableLine>(),  // required — The payable lines of events still in Booking status, left out of the comparison as their movements are.
    unexplainedLines: new List<FacilityPayableLine>(),  // required — Principal lines naming the Facility that no facility event or allocation event booked, such as hand-keyed principal. They are in the comparison, so they show as differences.
    unattributedLines: new List<FacilityPayableLine>(),  // required — Principal lines of the Fund that name no Facility, so no Facility&#39;s balance carries them. Listed as breaks; they are not compared.
    reason: "...",  // optional — Why the check could not be made, when the status is NotAvailable; or, otherwise, that the Fund&#39;s journal could not be read to the asAt and was read only to the Facility&#39;s last movement, so a payable line after it is not seen.
    otherCurrencyLines: new List<FacilityPayableLine>()  // required — Principal lines naming the Facility in a currency other than the Facility&#39;s. A Facility is drawn and repaid in its own currency, so they are not converted or compared, and make the status Differs.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FacilityPayableCheck>(json);
```

- [FacilityPayableDifference](FacilityPayableDifference.md) — used in `Differences`
- [FacilityPayableLine](FacilityPayableLine.md) — used in `InFlightLines`
- [FacilityPayableLine](FacilityPayableLine.md) — used in `UnexplainedLines`
- [FacilityPayableLine](FacilityPayableLine.md) — used in `UnattributedLines`
- [FacilityPayableLine](FacilityPayableLine.md) — used in `OtherCurrencyLines`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

