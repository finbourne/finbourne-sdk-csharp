# Finbourne.Sdk.Lusid.Model.RecBusinessDayLookbackSide

One side of a FixedBusinessDayLookback activity window: how many business days the side reaches back, the time  zone the days are counted in, the holiday calendars that take days out of the count, and the local time the  since bound falls at.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **LookbackBusinessDays** | **int** | Required | The number of business days before the effectiveAt&#39;s local date the window opens on, from 1 to 366. If the effectiveAt falls on a non-business day it counts from the most recent business day before it. |
| **VarTimeZone** | **string** | Required | The IANA time zone (e.g. Europe/London, Asia/Hong_Kong) the effectiveAt is read in and the business days are counted in. The since bound is stamped in UTC. |
| **HolidayCalendars** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | Up to 5 holiday calendars whose dates are not business days, each by scope and code. A day that is a weekend or a holiday in any of them is skipped. With none, business days are Monday to Friday. Every calendar must exist when the definition is written and when a rec is instantiated. |
| **SinceTimeOfDay** | [RecTimeOfDay](RecTimeOfDay.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecBusinessDayLookbackSide(
    lookbackBusinessDays: 0,  // required — The number of business days before the effectiveAt&#39;s local date the window opens on, from 1 to 366. If the effectiveAt falls on a non-business day it counts from the most recent business day before it.
    varTimeZone: "...",  // required — The IANA time zone (e.g. Europe/London, Asia/Hong_Kong) the effectiveAt is read in and the business days are counted in. The since bound is stamped in UTC.
    holidayCalendars: new List<ResourceId>(),  // optional — Up to 5 holiday calendars whose dates are not business days, each by scope and code. A day that is a weekend or a holiday in any of them is skipped. With none, business days are Monday to Friday. Every calendar must exist when the definition is written and when a rec is instantiated.
    sinceTimeOfDay: new RecTimeOfDay(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecBusinessDayLookbackSide>(json);
```

- [ResourceId](ResourceId.md) — used in `HolidayCalendars`
- [RecTimeOfDay](RecTimeOfDay.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

