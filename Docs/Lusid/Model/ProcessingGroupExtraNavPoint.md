# Finbourne.Sdk.Lusid.Model.ProcessingGroupExtraNavPoint

A one-off NAV point of a Processing Group, in addition to its schedule lines.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **LocalDateTime** | **string** | Required | The local date-time of the NAV point, as yyyy-MM-ddTHH:mm in the group&#39;s time zone on a group with  TimesOfDay, or the date (yyyy-MM-dd, run at UTC midnight) on a group without. |
| **NavProductionStage** | **string** | Optional | The NAV production stage the point produces: Estimate, Candidate or Final. Defaults to Estimate. Available values: Estimate, Candidate, Final. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ProcessingGroupExtraNavPoint(
    localDateTime: "...",  // required — The local date-time of the NAV point, as yyyy-MM-ddTHH:mm in the group&#39;s time zone on a group with  TimesOfDay, or the date (yyyy-MM-dd, run at UTC midnight) on a group without.
    navProductionStage: "..."  // optional — The NAV production stage the point produces: Estimate, Candidate or Final. Defaults to Estimate. Available values: Estimate, Candidate, Final.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ProcessingGroupExtraNavPoint>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

