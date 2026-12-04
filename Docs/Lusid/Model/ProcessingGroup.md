# Finbourne.Sdk.Lusid.Model.ProcessingGroup

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Href** | **string** | Optional | The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime. |
| **Id** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **DisplayName** | **string** | Optional | The name of the Processing Group. |
| **Description** | **string** | Optional | A description for the Processing Group. |
| **Schedule** | [ProcessingGroupSchedule](ProcessingGroupSchedule.md) | Optional | *No description available.* |
| **ScheduleLines** | [List&lt;ProcessingGroupSchedule&gt;](ProcessingGroupSchedule.md) | Optional | The schedule lines of the Processing Group, each with its own effectiveFrom / effectiveAt, dates rule, times of day and NAV production stage. Their NAV points are unioned, and the same instant from two lines counts once, at the more advanced NAV production stage. Give either this or schedule, not both. |
| **VarTimeZone** | **string** | Optional | The IANA time zone (tzdb id, e.g. Europe/London) the times of day of every schedule line are local to. Required when the schedule lines have times of day; without them each date runs at UTC midnight. Defaults to the time zone of schedule when that is given. |
| **DateExceptions** | **List&lt;string&gt;** | Optional | Local dates (yyyy-MM-dd) in the time zone on which the Processing Group does not run, and, on a group with times of day, local date-times (yyyy-MM-ddTHH:mm) of single NAV points it skips. A date-time must match a scheduled NAV point. Defaults to the date exceptions of schedule when that is given. |
| **ExtraNavPoints** | [List&lt;ProcessingGroupExtraNavPoint&gt;](ProcessingGroupExtraNavPoint.md) | Optional | One-off NAV points the Processing Group runs at in addition to its schedule lines, e.g. 24 December also at 16:00. Each must not already be scheduled. |
| **MemberOverrides** | [List&lt;ProcessingGroupMemberOverride&gt;](ProcessingGroupMemberOverride.md) | Optional | Member-level changes to the NAV points, each for one fund and NAV type at a local date and optional time in the time zone. An Add gives the member an extra NAV point, at which only the members added there are due, and still adds it where a date exception removes the point for everyone. A Remove leaves the member out at that point, or at every point on the local date when no time is given. The fund and NAV type must be a member of the group on the date, a Remove must remove a scheduled NAV point, and one member and point can have only one override. |
| **ReferenceListId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **WorkflowId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **ResolvedReferenceList** | [ReferenceList](ReferenceList.md) | Optional | *No description available.* |
| **RunAsUserId** | **string** | Optional | The id of the user every run the Processing Group starts executes as, typically a service user. Required while a workflow is linked, and cannot be removed while one is. |
| **ListExceptionFilter** | **string** | Optional | A filter selecting reference list items to exclude whenever this Processing Group resolves its reference list. Optional. |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ProcessingGroup(
    href: "...",  // optional — The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime.
    id: new ResourceId(...),  // required
    displayName: "...",  // optional — The name of the Processing Group.
    description: "...",  // optional — A description for the Processing Group.
    schedule: new ProcessingGroupSchedule(...),  // optional
    scheduleLines: new List<ProcessingGroupSchedule>(),  // optional — The schedule lines of the Processing Group, each with its own effectiveFrom / effectiveAt, dates rule, times of day and NAV production stage. Their NAV points are unioned, and the same instant from two lines counts once, at the more advanced NAV production stage. Give either this or schedule, not both.
    varTimeZone: "...",  // optional — The IANA time zone (tzdb id, e.g. Europe/London) the times of day of every schedule line are local to. Required when the schedule lines have times of day; without them each date runs at UTC midnight. Defaults to the time zone of schedule when that is given.
    dateExceptions: ,  // optional — Local dates (yyyy-MM-dd) in the time zone on which the Processing Group does not run, and, on a group with times of day, local date-times (yyyy-MM-ddTHH:mm) of single NAV points it skips. A date-time must match a scheduled NAV point. Defaults to the date exceptions of schedule when that is given.
    extraNavPoints: new List<ProcessingGroupExtraNavPoint>(),  // optional — One-off NAV points the Processing Group runs at in addition to its schedule lines, e.g. 24 December also at 16:00. Each must not already be scheduled.
    memberOverrides: new List<ProcessingGroupMemberOverride>(),  // optional — Member-level changes to the NAV points, each for one fund and NAV type at a local date and optional time in the time zone. An Add gives the member an extra NAV point, at which only the members added there are due, and still adds it where a date exception removes the point for everyone. A Remove leaves the member out at that point, or at every point on the local date when no time is given. The fund and NAV type must be a member of the group on the date, a Remove must remove a scheduled NAV point, and one member and point can have only one override.
    referenceListId: new ResourceId(...),  // optional
    workflowId: new ResourceId(...),  // optional
    resolvedReferenceList: new ReferenceList(...),  // optional
    runAsUserId: "...",  // optional — The id of the user every run the Processing Group starts executes as, typically a service user. Required while a workflow is linked, and cannot be removed while one is.
    listExceptionFilter: "...",  // optional — A filter selecting reference list items to exclude whenever this Processing Group resolves its reference list. Optional.
    varVersion: new ModelVersion(...),  // optional
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ProcessingGroup>(json);
```

- [ResourceId](ResourceId.md)
- [ProcessingGroupSchedule](ProcessingGroupSchedule.md)
- [ProcessingGroupSchedule](ProcessingGroupSchedule.md) — used in `ScheduleLines`
- [ProcessingGroupExtraNavPoint](ProcessingGroupExtraNavPoint.md) — used in `ExtraNavPoints`
- [ProcessingGroupMemberOverride](ProcessingGroupMemberOverride.md) — used in `MemberOverrides`
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [ReferenceList](ReferenceList.md)
- [ModelVersion](ModelVersion.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

