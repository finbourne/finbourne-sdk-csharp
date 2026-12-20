# Finbourne.Sdk.Lusid.Model.TaxTakeOnCheckRecordRow

One record behind a side of a take-on reconciliation check.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Side** | **string** | Optional | Expected for a record of the take-on as loaded, Actual for a LUSID record. |
| **RecordType** | **string** | Optional | The kind of record: LoadedTaxLot, LoadedAddition, Transaction, TaxLot, Addition or Holding. |
| **RecordId** | **string** | Optional | The identifier of the record: a loaded lot or addition, a transaction id or a tax lot id. |
| **FundId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **PortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **InstrumentId** | **string** | Optional | The LUSID unique identifier of the instrument. Absent on a fund-level row. |
| **PoolRole** | **string** | Optional | The chargeable gains role of the pool record: Section104Pool, Holding1982 or Holding1965. Absent on a holding-level row. |
| **Date** | **DateTimeOffset?** | Optional | The date of the record: the purchase date of a lot, the date of an addition or the date of a transaction. |
| **Units** | **decimal?** | Optional | The units of the record, where it carries units. |
| **Amount** | **decimal?** | Optional | The amount of the record in the figure the check compares, where it carries one. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxTakeOnCheckRecordRow(
    side: "...",  // optional — Expected for a record of the take-on as loaded, Actual for a LUSID record.
    recordType: "...",  // optional — The kind of record: LoadedTaxLot, LoadedAddition, Transaction, TaxLot, Addition or Holding.
    recordId: "...",  // optional — The identifier of the record: a loaded lot or addition, a transaction id or a tax lot id.
    fundId: new ResourceId(...),  // optional
    portfolioId: new ResourceId(...),  // optional
    instrumentId: "...",  // optional — The LUSID unique identifier of the instrument. Absent on a fund-level row.
    poolRole: "...",  // optional — The chargeable gains role of the pool record: Section104Pool, Holding1982 or Holding1965. Absent on a holding-level row.
    date: DateTimeOffset.Now,  // optional — The date of the record: the purchase date of a lot, the date of an addition or the date of a transaction.
    units: 0.0d,  // optional — The units of the record, where it carries units.
    amount: 0.0d  // optional — The amount of the record in the figure the check compares, where it carries one.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxTakeOnCheckRecordRow>(json);
```

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

