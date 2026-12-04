# Finbourne.Sdk.Lusid.Model.ProcessingGroupMemberOverride

A member override of a Processing Group: for one fund and NAV type, an extra NAV point (Add) or a NAV point the  member is left out of (Remove), at a local date and optional time in the group's time zone.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **FundScope** | **string** | Required | The scope of the fund. |
| **FundCode** | **string** | Required | The code of the fund. |
| **NavTypeCode** | **string** | Required | The code of the fund&#39;s NAV type, e.g. Official. Together with the fund it is the member. |
| **LocalDate** | **string** | Required | The local date (yyyy-MM-dd) in the group&#39;s time zone. |
| **LocalTime** | **string** | Optional | The local time (HH:mm) in the group&#39;s time zone. Required for an Add on a group with times of day. Without it a  Remove leaves the member out at every NAV point on the local date; a group without times of day takes no time. |
| **Action** | **string** | Required | Add (the member gets an extra NAV point, at which only the members added there are due) or Remove (the member  is left out; the point must be scheduled). Available values: Add, Remove. |
| **NavProductionStage** | **string** | Optional | The NAV production stage an Add&#39;s NAV point produces: Estimate, Candidate or Final. Defaults to Estimate. Only an  Add takes one. Available values: Estimate, Candidate, Final. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ProcessingGroupMemberOverride(
    fundScope: "...",  // required — The scope of the fund.
    fundCode: "...",  // required — The code of the fund.
    navTypeCode: "...",  // required — The code of the fund&#39;s NAV type, e.g. Official. Together with the fund it is the member.
    localDate: "...",  // required — The local date (yyyy-MM-dd) in the group&#39;s time zone.
    localTime: "...",  // optional — The local time (HH:mm) in the group&#39;s time zone. Required for an Add on a group with times of day. Without it a  Remove leaves the member out at every NAV point on the local date; a group without times of day takes no time.
    action: "...",  // required — Add (the member gets an extra NAV point, at which only the members added there are due) or Remove (the member  is left out; the point must be scheduled). Available values: Add, Remove.
    navProductionStage: "..."  // optional — The NAV production stage an Add&#39;s NAV point produces: Estimate, Candidate or Final. Defaults to Estimate. Only an  Add takes one. Available values: Estimate, Candidate, Final.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ProcessingGroupMemberOverride>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

