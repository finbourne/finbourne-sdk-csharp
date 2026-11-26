# Finbourne.Sdk.Lusid.Model.FacilityReseedResult

The outcome of re-seeding a Facility's balance from the draws and repayments booked on it, or of a dry run of it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **FacilityCode** | **string** | Required | The code of the Facility re-seeded. |
| **Currency** | **string** | Required | The currency of the Facility, which every amount in the result is in. |
| **DryRun** | **bool** | Required | Whether this was a dry run, which writes nothing. |
| **Status** | **string** | Required | The outcome. Available values: Reseeded (the balance was written from the booked draws and repayments), Unchanged (the balance already matched them, so nothing was written), WouldReseed (a dry run that would write the balance), Unattributable (a dry run that found draws or repayments naming the Facility on allocation maps whose structureMemberId is not their member fund; a re-seed is refused with 409 FacilityFlowsUnattributable until the maps are fixed). |
| **DrawnBefore** | **decimal?** | Optional | What the stored balance had outstanding before the re-seed. Absent when the Facility had no balance. |
| **SeedVersionBefore** | **int?** | Optional | The seed rule the stored balance was seeded by before the re-seed; 0 for a balance stored before re-seeding existed, which the first draw or repayment on the Facility re-seeds. Absent when the Facility had no balance. |
| **Drawn** | **decimal** | Required | What the booked draws and repayments have outstanding, including events still in Booking status: the balance the Facility&#39;s limit is judged on. |
| **MovementCount** | **int** | Required | How many draws and repayments are booked on the Facility. |
| **BookingInProgress** | [List&lt;FacilityReseedFlow&gt;](FacilityReseedFlow.md) | Required | The draws and repayments of events still in Booking status. They count in the balance and the headroom, are left out of both sides of the payable check as in flight, and are reported with a FacilityBookingInProgress warning. |
| **UnattributableFlows** | [List&lt;FacilityReseedFlow&gt;](FacilityReseedFlow.md) | Required | The draws and repayments naming the Facility on allocation maps whose structureMemberId is not their member fund: not a fund, or not the fund the map&#39;s fund structure places it on. Only listed by a dry run; empty otherwise. |
| **AsAt** | **DateTimeOffset** | Required | The asAt the balance was written at, or the asAt a dry run or an unchanged re-seed read at. |
| **Warnings** | [List&lt;Warning&gt;](Warning.md) | Optional | Warnings about the re-seed: FacilityBookingInProgress, or FacilityPayableBreak when the payable check finds breaks. |
| **PayableCheck** | [FacilityPayableCheck](FacilityPayableCheck.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FacilityReseedResult(
    facilityCode: "...",  // required — The code of the Facility re-seeded.
    currency: "...",  // required — The currency of the Facility, which every amount in the result is in.
    dryRun: true,  // required — Whether this was a dry run, which writes nothing.
    status: "...",  // required — The outcome. Available values: Reseeded (the balance was written from the booked draws and repayments), Unchanged (the balance already matched them, so nothing was written), WouldReseed (a dry run that would write the balance), Unattributable (a dry run that found draws or repayments naming the Facility on allocation maps whose structureMemberId is not their member fund; a re-seed is refused with 409 FacilityFlowsUnattributable until the maps are fixed).
    drawnBefore: 0.0d,  // optional — What the stored balance had outstanding before the re-seed. Absent when the Facility had no balance.
    seedVersionBefore: 0,  // optional — The seed rule the stored balance was seeded by before the re-seed; 0 for a balance stored before re-seeding existed, which the first draw or repayment on the Facility re-seeds. Absent when the Facility had no balance.
    drawn: 0.0d,  // required — What the booked draws and repayments have outstanding, including events still in Booking status: the balance the Facility&#39;s limit is judged on.
    movementCount: 0,  // required — How many draws and repayments are booked on the Facility.
    bookingInProgress: new List<FacilityReseedFlow>(),  // required — The draws and repayments of events still in Booking status. They count in the balance and the headroom, are left out of both sides of the payable check as in flight, and are reported with a FacilityBookingInProgress warning.
    unattributableFlows: new List<FacilityReseedFlow>(),  // required — The draws and repayments naming the Facility on allocation maps whose structureMemberId is not their member fund: not a fund, or not the fund the map&#39;s fund structure places it on. Only listed by a dry run; empty otherwise.
    asAt: DateTimeOffset.Now,  // required — The asAt the balance was written at, or the asAt a dry run or an unchanged re-seed read at.
    warnings: new List<Warning>(),  // optional — Warnings about the re-seed: FacilityBookingInProgress, or FacilityPayableBreak when the payable check finds breaks.
    payableCheck: new FacilityPayableCheck(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FacilityReseedResult>(json);
```

- [FacilityReseedFlow](FacilityReseedFlow.md) — used in `BookingInProgress`
- [FacilityReseedFlow](FacilityReseedFlow.md) — used in `UnattributableFlows`
- [Warning](Warning.md) — used in `Warnings`
- [FacilityPayableCheck](FacilityPayableCheck.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

