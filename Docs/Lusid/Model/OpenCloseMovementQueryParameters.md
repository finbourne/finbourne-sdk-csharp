# Finbourne.Sdk.Lusid.Model.OpenCloseMovementQueryParameters

The parameters of an open, close and movement report over a valuation point window.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Start** | [DateOrDiaryEntry](DateOrDiaryEntry.md) | Optional | *No description available.* |
| **End** | [DateOrDiaryEntry](DateOrDiaryEntry.md) | Required | *No description available.* |
| **Variant** | **string** | Optional | Optional variant code. Only required when it is necessary to choose between scenarios with multiple estimates. |
| **SubHoldingKeysToKeep** | **List&lt;string&gt;** | Optional | The sub-holding keys to report separately, in the format {domain}/{scope}/{code}. Holdings of an instrument are consolidated to one row per holding type and currency across every other sub-holding key; with none kept every instrument is one row. |
| **InstrumentPropertyKeys** | **List&lt;string&gt;** | Optional | Property keys from the &#39;Instrument&#39; domain to decorate onto each row, in the format {domain}/{scope}/{code} e.g. &#39;Instrument/system/Name&#39;. |
| **OpeningMetrics** | **List&lt;string&gt;** | Optional | Valuation address keys to report at the opening of the window, e.g. &#39;Holding/Units&#39;, &#39;Quotes/Price&#39; or &#39;Valuation/PV&#39;. When holdings are consolidated a metric that scales with quantity is summed; any other is reported only when it is the same on every consolidated holding, and is otherwise null with a diagnostic in the row&#39;s errors. |
| **ClosingMetrics** | **List&lt;string&gt;** | Optional | Valuation address keys to report at the closing of the window, aggregated as the opening metrics are. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new OpenCloseMovementQueryParameters(
    start: new DateOrDiaryEntry(...),  // optional
    end: new DateOrDiaryEntry(...),  // required
    variant: "...",  // optional — Optional variant code. Only required when it is necessary to choose between scenarios with multiple estimates.
    subHoldingKeysToKeep: ,  // optional — The sub-holding keys to report separately, in the format {domain}/{scope}/{code}. Holdings of an instrument are consolidated to one row per holding type and currency across every other sub-holding key; with none kept every instrument is one row.
    instrumentPropertyKeys: ,  // optional — Property keys from the &#39;Instrument&#39; domain to decorate onto each row, in the format {domain}/{scope}/{code} e.g. &#39;Instrument/system/Name&#39;.
    openingMetrics: ,  // optional — Valuation address keys to report at the opening of the window, e.g. &#39;Holding/Units&#39;, &#39;Quotes/Price&#39; or &#39;Valuation/PV&#39;. When holdings are consolidated a metric that scales with quantity is summed; any other is reported only when it is the same on every consolidated holding, and is otherwise null with a diagnostic in the row&#39;s errors.
    closingMetrics:   // optional — Valuation address keys to report at the closing of the window, aggregated as the opening metrics are.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<OpenCloseMovementQueryParameters>(json);
```


## Related Models

- [DateOrDiaryEntry](DateOrDiaryEntry.md)
- [DateOrDiaryEntry](DateOrDiaryEntry.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

