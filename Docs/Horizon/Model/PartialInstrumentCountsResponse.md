# Finbourne.Sdk.Horizon.Model.PartialInstrumentCountsResponse

How many partial instruments a BlackRock Aladdin run detected, and how many of them the end-of-run resolution pass resolved, failed to resolve, or has still to process.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RunId** | **string** | Required | The run these counts belong to, as returned by the execute endpoint. |
| **Detected** | **int** | Required | Every partial instrument the run queued for resolution: the sum of the other three counts. |
| **Resolved** | **int** | Required | Partial instruments the resolution pass replaced with the full instrument. |
| **Failed** | **int** | Required | Partial instruments the resolution pass could not resolve. |
| **Pending** | **int** | Required | Partial instruments the resolution pass has not processed yet. |
| **ResolutionEnabled** | **bool** | Required | Whether the instance had partial instrument resolution switched on when the run started. When it was off, nothing is queued, so zero counts do not mean the file had no partial instruments. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new PartialInstrumentCountsResponse(
    runId: "...",  // required — The run these counts belong to, as returned by the execute endpoint.
    detected: 0,  // required — Every partial instrument the run queued for resolution: the sum of the other three counts.
    resolved: 0,  // required — Partial instruments the resolution pass replaced with the full instrument.
    failed: 0,  // required — Partial instruments the resolution pass could not resolve.
    pending: 0,  // required — Partial instruments the resolution pass has not processed yet.
    resolutionEnabled: true  // required — Whether the instance had partial instrument resolution switched on when the run started. When it was off, nothing is queued, so zero counts do not mean the file had no partial instruments.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PartialInstrumentCountsResponse>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

