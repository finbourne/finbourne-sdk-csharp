# Finbourne.Sdk.Lusid.Model.ValuationPointInstrumentEvent

An instrument event used by a Valuation Point, including its origin
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstrumentEvent** | [InstrumentEventHolder](InstrumentEventHolder.md) | Optional | *No description available.* |
| **ValuationPointOrigin** | **string** | Optional | Whether the event was in the Valuation Point when it was struck (Original), was added by a NAV activity adjustment (Added), or both (OriginalAndAdded). Available values: None, Original, Added, OriginalAndAdded. |
| **AddedOriginValuationPointCode** | **string** | Optional | The code of the Valuation Point whose NAV activity adjustment added the event. Only given for an added event. |
| **AddedOriginValuationPointVariantCode** | **string** | Optional | The variant of the Valuation Point whose NAV activity adjustment added the event. Only given for an added event, and not when that Valuation Point is Final. |
| **ValuationPointOriginSource** | **string** | Optional | The source of the NAV activity adjustment that added the event, which is the source to send when deleting that adjustment. Only given for an added event. Available values: Undefined, Manual, Auto. |
| **AsAt** | **DateTimeOffset** | Optional | For an added event, the asAt of the NAV activity adjustment that added it, which is the asAt to send when upserting or deleting that adjustment. For an original event, the asAt of the version of the event that the Valuation Point uses. |
| **SupportsNavActivityAdjustment** | **bool** | Optional | Whether a Valuation Point applies a NAV activity adjustment that names the event. It is false for an event the Fund&#39;s portfolios only inherit from a parent corporate action source: such an adjustment is accepted and the Valuation Point does not use it. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ValuationPointInstrumentEvent(
    instrumentEvent: new InstrumentEventHolder(...),  // optional
    valuationPointOrigin: "...",  // optional — Whether the event was in the Valuation Point when it was struck (Original), was added by a NAV activity adjustment (Added), or both (OriginalAndAdded). Available values: None, Original, Added, OriginalAndAdded.
    addedOriginValuationPointCode: "...",  // optional — The code of the Valuation Point whose NAV activity adjustment added the event. Only given for an added event.
    addedOriginValuationPointVariantCode: "...",  // optional — The variant of the Valuation Point whose NAV activity adjustment added the event. Only given for an added event, and not when that Valuation Point is Final.
    valuationPointOriginSource: "...",  // optional — The source of the NAV activity adjustment that added the event, which is the source to send when deleting that adjustment. Only given for an added event. Available values: Undefined, Manual, Auto.
    asAt: DateTimeOffset.Now,  // optional — For an added event, the asAt of the NAV activity adjustment that added it, which is the asAt to send when upserting or deleting that adjustment. For an original event, the asAt of the version of the event that the Valuation Point uses.
    supportsNavActivityAdjustment: true  // optional — Whether a Valuation Point applies a NAV activity adjustment that names the event. It is false for an event the Fund&#39;s portfolios only inherit from a parent corporate action source: such an adjustment is accepted and the Valuation Point does not use it.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ValuationPointInstrumentEvent>(json);
```


## Related Models

- [InstrumentEventHolder](InstrumentEventHolder.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

