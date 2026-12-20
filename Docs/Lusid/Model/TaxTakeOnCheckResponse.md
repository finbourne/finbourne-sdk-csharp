# Finbourne.Sdk.Lusid.Model.TaxTakeOnCheckResponse

One check of a take-on reconciliation with the records behind each of its sides.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **CheckId** | **string** | Optional | The identifier of the check, stable across reads of the same take-on. Pass it to GetTaxTakeOnReconciliationCheck to see the records behind the row. |
| **CheckCode** | **string** | Optional | The kind of check: HoldingPosition, NominalRollForward, PoolUnits, PoolRecordUnits, PoolRecordCost, PoolRecordIndexedCost, PoolRecordIndexedTo, Holding1982OriginalCost, Holding1982MarketValue, AdditionCost or AdditionIndexation. BroughtForwardVintage, BroughtForwardLosses and LoanRelationshipCarryingValue are reserved for checks against the prior return and are not produced yet. |
| **Level** | **string** | Optional | What the row compares: Holding, Pool, PoolRecord or Addition. Fund is reserved for a figure of the fund as a whole and is not produced yet. |
| **FundId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **PortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **InstrumentId** | **string** | Optional | The LUSID unique identifier of the instrument. Absent on a fund-level row. |
| **PoolRole** | **string** | Optional | The chargeable gains role of the pool record: Section104Pool, Holding1982 or Holding1965. Absent on a holding-level row. |
| **RecordId** | **string** | Optional | The identifier of the record within the holding, for example the date of a 1982 holding addition. Absent when the row covers the whole holding or pool record. |
| **ComparedAt** | **DateTimeOffset** | Optional | The effective datetime the two sides are compared at: the datetime the take-on was loaded at, or the take-on date for a check that rolls the loaded position forward. |
| **Expected** | **decimal?** | Optional | The figure from the take-on as loaded. A cost or an indexed cost is the sum of the loaded lots with each lot rounded to the base currency of its portfolio as the take-on booked it. Absent on a check that compares dates. |
| **Actual** | **decimal?** | Optional | The figure LUSID holds. Absent on a check that compares dates. |
| **Difference** | **decimal?** | Optional | Actual less expected. Absent on a check that compares dates. |
| **Tolerance** | **decimal** | Optional | The largest absolute difference that still passes: zero for units, 0.005 for amounts so that they agree to the penny. |
| **ExpectedDate** | **DateTimeOffset?** | Optional | The date from the take-on as loaded, on a check that compares dates. |
| **ActualDate** | **DateTimeOffset?** | Optional | The date LUSID holds, on a check that compares dates. |
| **Status** | **string** | Optional | Pass, Fail or NotApplicable. |
| **Message** | **string** | Optional | A description of what was compared and, on a failing check, of the break. |
| **ExpectedRecords** | [List&lt;TaxTakeOnCheckRecordRow&gt;](TaxTakeOnCheckRecordRow.md) | Optional | The records of the take-on as loaded that make up the expected figure. |
| **ActualRecords** | [List&lt;TaxTakeOnCheckRecordRow&gt;](TaxTakeOnCheckRecordRow.md) | Optional | The LUSID records that make up the actual figure. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxTakeOnCheckResponse(
    checkId: "...",  // optional — The identifier of the check, stable across reads of the same take-on. Pass it to GetTaxTakeOnReconciliationCheck to see the records behind the row.
    checkCode: "...",  // optional — The kind of check: HoldingPosition, NominalRollForward, PoolUnits, PoolRecordUnits, PoolRecordCost, PoolRecordIndexedCost, PoolRecordIndexedTo, Holding1982OriginalCost, Holding1982MarketValue, AdditionCost or AdditionIndexation. BroughtForwardVintage, BroughtForwardLosses and LoanRelationshipCarryingValue are reserved for checks against the prior return and are not produced yet.
    level: "...",  // optional — What the row compares: Holding, Pool, PoolRecord or Addition. Fund is reserved for a figure of the fund as a whole and is not produced yet.
    fundId: new ResourceId(...),  // optional
    portfolioId: new ResourceId(...),  // optional
    instrumentId: "...",  // optional — The LUSID unique identifier of the instrument. Absent on a fund-level row.
    poolRole: "...",  // optional — The chargeable gains role of the pool record: Section104Pool, Holding1982 or Holding1965. Absent on a holding-level row.
    recordId: "...",  // optional — The identifier of the record within the holding, for example the date of a 1982 holding addition. Absent when the row covers the whole holding or pool record.
    comparedAt: DateTimeOffset.Now,  // optional — The effective datetime the two sides are compared at: the datetime the take-on was loaded at, or the take-on date for a check that rolls the loaded position forward.
    expected: 0.0d,  // optional — The figure from the take-on as loaded. A cost or an indexed cost is the sum of the loaded lots with each lot rounded to the base currency of its portfolio as the take-on booked it. Absent on a check that compares dates.
    actual: 0.0d,  // optional — The figure LUSID holds. Absent on a check that compares dates.
    difference: 0.0d,  // optional — Actual less expected. Absent on a check that compares dates.
    tolerance: 0.0d,  // optional — The largest absolute difference that still passes: zero for units, 0.005 for amounts so that they agree to the penny.
    expectedDate: DateTimeOffset.Now,  // optional — The date from the take-on as loaded, on a check that compares dates.
    actualDate: DateTimeOffset.Now,  // optional — The date LUSID holds, on a check that compares dates.
    status: "...",  // optional — Pass, Fail or NotApplicable.
    message: "...",  // optional — A description of what was compared and, on a failing check, of the break.
    expectedRecords: new List<TaxTakeOnCheckRecordRow>(),  // optional — The records of the take-on as loaded that make up the expected figure.
    actualRecords: new List<TaxTakeOnCheckRecordRow>()  // optional — The LUSID records that make up the actual figure.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxTakeOnCheckResponse>(json);
```

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [TaxTakeOnCheckRecordRow](TaxTakeOnCheckRecordRow.md) — used in `ExpectedRecords`
- [TaxTakeOnCheckRecordRow](TaxTakeOnCheckRecordRow.md) — used in `ActualRecords`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

