# Finbourne.Sdk.Lusid.Model.TaxTakeOnLoadedRecord

One record of a chargeable gains take-on as it was loaded: a tax lot, or an addition to a 1982 holding.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RecordId** | **string** | Optional | The identifier of the loaded record, unique within a response. |
| **RecordType** | **string** | Optional | LoadedTaxLot for a tax lot of the take-on, LoadedAddition for an addition to a 1982 holding. |
| **FundId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **PortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **InstrumentId** | **string** | Optional | The LUSID unique identifier of the instrument. Absent on a fund-level row. |
| **PoolRole** | **string** | Optional | The chargeable gains role of the pool record: Section104Pool, Holding1982 or Holding1965. Absent on a holding-level row. |
| **LoadedEffectiveAt** | **DateTimeOffset** | Optional | The effective datetime the record was loaded at. |
| **LoadedAsAt** | **DateTimeOffset** | Optional | The asAt the record was loaded at. |
| **Date** | **DateTimeOffset?** | Optional | The purchase date of a loaded lot, or the date of an addition. |
| **Units** | **decimal?** | Optional | The units of a loaded lot. Absent on an addition. |
| **Cost** | **decimal?** | Optional | The cost of a loaded lot in the portfolio&#39;s base currency, or the cost of an addition. |
| **Indexation** | **decimal?** | Optional | The indexation allowance loaded with the record. Absent when none was loaded. |
| **IndexedTo** | **DateTimeOffset?** | Optional | The date the loaded indexation runs to. Absent when none was loaded. |
| **OriginalCost** | **decimal?** | Optional | The original cost of a 1982 or 1965 holding. Absent when none was loaded. |
| **MarketValue1982** | **decimal?** | Optional | The 31 March 1982 market value of a 1982 or 1965 holding. Absent when none was loaded. |
| **RebasingElection** | **bool?** | Optional | Whether a rebasing election was loaded with the record. Absent when none was loaded. |
| **PaidCost** | **decimal?** | Optional | The cost paid for an addition, where it differs from its cost. Absent when none was loaded. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxTakeOnLoadedRecord(
    recordId: "...",  // optional — The identifier of the loaded record, unique within a response.
    recordType: "...",  // optional — LoadedTaxLot for a tax lot of the take-on, LoadedAddition for an addition to a 1982 holding.
    fundId: new ResourceId(...),  // optional
    portfolioId: new ResourceId(...),  // optional
    instrumentId: "...",  // optional — The LUSID unique identifier of the instrument. Absent on a fund-level row.
    poolRole: "...",  // optional — The chargeable gains role of the pool record: Section104Pool, Holding1982 or Holding1965. Absent on a holding-level row.
    loadedEffectiveAt: DateTimeOffset.Now,  // optional — The effective datetime the record was loaded at.
    loadedAsAt: DateTimeOffset.Now,  // optional — The asAt the record was loaded at.
    date: DateTimeOffset.Now,  // optional — The purchase date of a loaded lot, or the date of an addition.
    units: 0.0d,  // optional — The units of a loaded lot. Absent on an addition.
    cost: 0.0d,  // optional — The cost of a loaded lot in the portfolio&#39;s base currency, or the cost of an addition.
    indexation: 0.0d,  // optional — The indexation allowance loaded with the record. Absent when none was loaded.
    indexedTo: DateTimeOffset.Now,  // optional — The date the loaded indexation runs to. Absent when none was loaded.
    originalCost: 0.0d,  // optional — The original cost of a 1982 or 1965 holding. Absent when none was loaded.
    marketValue1982: 0.0d,  // optional — The 31 March 1982 market value of a 1982 or 1965 holding. Absent when none was loaded.
    rebasingElection: true,  // optional — Whether a rebasing election was loaded with the record. Absent when none was loaded.
    paidCost: 0.0d  // optional — The cost paid for an addition, where it differs from its cost. Absent when none was loaded.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxTakeOnLoadedRecord>(json);
```

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

