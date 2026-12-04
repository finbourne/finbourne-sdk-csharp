# Finbourne.Sdk.Lusid.Model.ProcessingGroupNavPoint

One NAV point of a Processing Group with the members due at it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **NavPoint** | **DateTimeOffset** | Optional | The instant of the NAV point (UTC). |
| **LocalDateTime** | **string** | Optional | The local date-time of the NAV point in the Processing Group&#39;s time zone (yyyy-MM-ddTHH:mm), or the UTC date-time for a group without times of day. |
| **NavProductionStage** | **string** | Optional | The NAV production stage the NAV point produces: Estimate, Candidate or Final. |
| **ValuationDate** | **string** | Optional | The valuation date of the NAV point: its local date in the Processing Group&#39;s time zone (yyyy-MM-dd). |
| **PreviousBusinessDate** | **string** | Optional | The business day before the valuation date (yyyy-MM-dd), by the holiday calendars of the schedule lines that give the NAV point (every line&#39;s for an extra NAV point or a member Add). Weekends are not business days. |
| **Members** | [List&lt;ProcessingGroupNavPointMember&gt;](ProcessingGroupNavPointMember.md) | Optional | The members due at the NAV point: the fund list resolved at the point, less the list exception filter, less funds whose inception date is after the point, less member Removes, plus member Adds. Only funds the caller can read are returned. Can be empty. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ProcessingGroupNavPoint(
    navPoint: DateTimeOffset.Now,  // optional — The instant of the NAV point (UTC).
    localDateTime: "...",  // optional — The local date-time of the NAV point in the Processing Group&#39;s time zone (yyyy-MM-ddTHH:mm), or the UTC date-time for a group without times of day.
    navProductionStage: "...",  // optional — The NAV production stage the NAV point produces: Estimate, Candidate or Final.
    valuationDate: "...",  // optional — The valuation date of the NAV point: its local date in the Processing Group&#39;s time zone (yyyy-MM-dd).
    previousBusinessDate: "...",  // optional — The business day before the valuation date (yyyy-MM-dd), by the holiday calendars of the schedule lines that give the NAV point (every line&#39;s for an extra NAV point or a member Add). Weekends are not business days.
    members: new List<ProcessingGroupNavPointMember>()  // optional — The members due at the NAV point: the fund list resolved at the point, less the list exception filter, less funds whose inception date is after the point, less member Removes, plus member Adds. Only funds the caller can read are returned. Can be empty.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ProcessingGroupNavPoint>(json);
```

- [ProcessingGroupNavPointMember](ProcessingGroupNavPointMember.md) — used in `Members`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

