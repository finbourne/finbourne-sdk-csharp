# Finbourne.Sdk.Lusid.Model.ProcessingGroupSchedule

A schedule line of a Processing Group: a date range plus tenor / roll / business-day conventions and holiday  calendars that generate the dates, or an explicit override set of dates, run at the line's times of day.  Modelled on the valuation schedule shape, without the bitemporal timeline fields.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **EffectiveFrom** | [DateTimeOrCutLabel](DateTimeOrCutLabel.md) | Optional | The start of the date range over which the schedule is generated. |
| **EffectiveAt** | [DateTimeOrCutLabel](DateTimeOrCutLabel.md) | Optional | The end of the date range over which the schedule is generated. Optional: without it the line is open-ended  and runs until it is given an end. |
| **Tenor** | **string** | Optional | Tenor, e.g. \&quot;1D\&quot;, \&quot;1M\&quot;, used to generate the date schedule between EffectiveFrom and EffectiveAt. |
| **RollConvention** | **string** | Optional | When Tenor is \&quot;1M\&quot; or longer, the rule used to generate the date schedule, e.g. \&quot;EndOfMonth\&quot; or \&quot;1\&quot;. |
| **HolidayCalendars** | **List&lt;string&gt;** | Optional | The holiday calendar(s), by name, in the scope of the Processing Group, used when determining business days  for the schedule. Combined with HolidayCalendarIds. |
| **ScheduleDates** | **List&lt;string&gt;** | Optional | If given, the exact set of dates on which to execute. Overrides the generated schedule. On a line with  TimesOfDay a date-only entry runs at each time of day, and an entry with a time runs at that local time. |
| **BusinessDayConvention** | **string** | Optional | When Tenor is not \&quot;1D\&quot;, the convention (e.g. \&quot;MF\&quot;) used to roll dates that land on non-business days. |
| **VarTimeZone** | **string** | Optional | The IANA approved time zone (tzdb id, e.g. \&quot;Europe/London\&quot;) of the schedule, when given as the Processing  Group&#39;s single schedule: it is then the group&#39;s time zone. On a schedule line leave it empty and give the  time zone on the group. Optional. |
| **BusinessDayOffset** | **int?** | Optional | If given, the number of good business days (per the holiday calendars) added to each generated  date. Can be negative. For example, the 10th business day of each month is a \&quot;1M\&quot; tenor with an  \&quot;EndOfMonth\&quot; roll convention and a business day offset of 10. Not applied to explicit ScheduleDates, which run as given. |
| **DateExceptions** | **List&lt;string&gt;** | Optional | The date exceptions of the schedule, when given as the Processing Group&#39;s single schedule: they are then the  group&#39;s DateExceptions. On a schedule line leave them empty and give them on the group. |
| **TimesOfDay** | **List&lt;string&gt;** | Optional | The local times of day, as HH:mm in the TimeZone, at which the line runs on each of its dates, e.g.  [\&quot;13:00\&quot;, \&quot;15:00\&quot;]. Either every schedule line of a group has times of day or none does. |
| **NavProductionStage** | **string** | Optional | The NAV production stage the line&#39;s NAV points produce: Estimate, Candidate or Final. Defaults to Estimate.  Where two lines give the same NAV point, the more advanced stage applies. Available values: Estimate, Candidate, Final. |
| **HolidayCalendarIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | The holiday calendar(s), by scope and code, used when determining business days for the schedule. A  calendar from any scope can be given. Combined with HolidayCalendars. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ProcessingGroupSchedule(
    effectiveFrom: new DateTimeOrCutLabel(...),  // optional — The start of the date range over which the schedule is generated.
    effectiveAt: new DateTimeOrCutLabel(...),  // optional — The end of the date range over which the schedule is generated. Optional: without it the line is open-ended  and runs until it is given an end.
    tenor: "...",  // optional — Tenor, e.g. \&quot;1D\&quot;, \&quot;1M\&quot;, used to generate the date schedule between EffectiveFrom and EffectiveAt.
    rollConvention: "...",  // optional — When Tenor is \&quot;1M\&quot; or longer, the rule used to generate the date schedule, e.g. \&quot;EndOfMonth\&quot; or \&quot;1\&quot;.
    holidayCalendars: ,  // optional — The holiday calendar(s), by name, in the scope of the Processing Group, used when determining business days  for the schedule. Combined with HolidayCalendarIds.
    scheduleDates: ,  // optional — If given, the exact set of dates on which to execute. Overrides the generated schedule. On a line with  TimesOfDay a date-only entry runs at each time of day, and an entry with a time runs at that local time.
    businessDayConvention: "...",  // optional — When Tenor is not \&quot;1D\&quot;, the convention (e.g. \&quot;MF\&quot;) used to roll dates that land on non-business days.
    varTimeZone: "...",  // optional — The IANA approved time zone (tzdb id, e.g. \&quot;Europe/London\&quot;) of the schedule, when given as the Processing  Group&#39;s single schedule: it is then the group&#39;s time zone. On a schedule line leave it empty and give the  time zone on the group. Optional.
    businessDayOffset: 0,  // optional — If given, the number of good business days (per the holiday calendars) added to each generated  date. Can be negative. For example, the 10th business day of each month is a \&quot;1M\&quot; tenor with an  \&quot;EndOfMonth\&quot; roll convention and a business day offset of 10. Not applied to explicit ScheduleDates, which run as given.
    dateExceptions: ,  // optional — The date exceptions of the schedule, when given as the Processing Group&#39;s single schedule: they are then the  group&#39;s DateExceptions. On a schedule line leave them empty and give them on the group.
    timesOfDay: ,  // optional — The local times of day, as HH:mm in the TimeZone, at which the line runs on each of its dates, e.g.  [\&quot;13:00\&quot;, \&quot;15:00\&quot;]. Either every schedule line of a group has times of day or none does.
    navProductionStage: "...",  // optional — The NAV production stage the line&#39;s NAV points produce: Estimate, Candidate or Final. Defaults to Estimate.  Where two lines give the same NAV point, the more advanced stage applies. Available values: Estimate, Candidate, Final.
    holidayCalendarIds: new List<ResourceId>()  // optional — The holiday calendar(s), by scope and code, used when determining business days for the schedule. A  calendar from any scope can be given. Combined with HolidayCalendars.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ProcessingGroupSchedule>(json);
```


## Related Models

- [DateTimeOrCutLabel](DateTimeOrCutLabel.md) — used in `EffectiveFrom`
- [DateTimeOrCutLabel](DateTimeOrCutLabel.md) — used in `EffectiveAt`
- [ResourceId](ResourceId.md) — used in `HolidayCalendarIds`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

