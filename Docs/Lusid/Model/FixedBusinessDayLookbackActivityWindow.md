# Finbourne.Sdk.Lusid.Model.FixedBusinessDayLookbackActivityWindow

The activity window whose since bound on each side is a set number of business days before that side's  effectiveAt, counted in a time zone against optional holiday calendars, with each side configured on its own.  Stateless, so it is accepted under every effectiveAtProgression.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Left** | [RecBusinessDayLookbackSide](RecBusinessDayLookbackSide.md) | Required | *No description available.* |
| **Right** | [RecBusinessDayLookbackSide](RecBusinessDayLookbackSide.md) | Required | *No description available.* |
| **WindowType** | **string** | Required | Polymorphic discriminator. Supported types: Contiguous, FixedPeriodLookback, FixedBusinessDayLookback. Contiguous requires effectiveAtProgression Series; the lookback types are accepted under any progression. Available values: Contiguous, FixedPeriodLookback, FixedBusinessDayLookback, Explicit, ClosedPeriod, ContiguousAsAt. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FixedBusinessDayLookbackActivityWindow(
    left: new RecBusinessDayLookbackSide(...),  // required
    right: new RecBusinessDayLookbackSide(...),  // required
    windowType: "..."  // required — Polymorphic discriminator. Supported types: Contiguous, FixedPeriodLookback, FixedBusinessDayLookback. Contiguous requires effectiveAtProgression Series; the lookback types are accepted under any progression. Available values: Contiguous, FixedPeriodLookback, FixedBusinessDayLookback, Explicit, ClosedPeriod, ContiguousAsAt.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FixedBusinessDayLookbackActivityWindow>(json);
```


## Related Models

- [RecBusinessDayLookbackSide](RecBusinessDayLookbackSide.md)
- [RecBusinessDayLookbackSide](RecBusinessDayLookbackSide.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

