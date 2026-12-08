# Finbourne.Sdk.Horizon.Model.AlertRule

An alert rule on an integration instance. Finbourne.Horizon.Integrations.Web.Dto.AlertRule.Type selects the rule and decides which of the optional fields apply. A field that does not belong to the selected type is rejected.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Type** | **string** | Required | The rule type (Allowed: MustStartBy, CompleteBy, MaxDuration, FailedAfterRetries, ConsecutiveFailures, MinimumRecords, FailedOrSkipped, Stale, DisabledOrUnscheduled) |
| **Severity** | **string** | Optional | The severity alerts from this rule are raised at (Allowed: Critical, High, Medium, Low, Informational). Critical pages on-call for a client-facing outage. High needs action today. Medium is a missed or late run. Low is an overrun or record-count check. Informational never pages. Defaults per type when omitted are Medium for MustStartBy, CompleteBy, FailedAfterRetries and Stale, High for ConsecutiveFailures and DisabledOrUnscheduled, and Low for MaxDuration, MinimumRecords and FailedOrSkipped. |
| **TimeOfDay** | **string** | Optional | MustStartBy and CompleteBy. The local time of day, as HH:mm, that is the deadline. Either this or AfterScheduleMinutes. |
| **VarTimeZone** | **string** | Optional | MustStartBy and CompleteBy. The IANA or Windows time zone id that TimeOfDay is expressed in. The schedule&#39;s zone when omitted. |
| **DaysOfWeek** | **List&lt;string&gt;** | Optional | MustStartBy and CompleteBy. The days the rule applies on, by name (e.g. Monday). Every day when omitted. |
| **GraceMinutes** | **int?** | Optional | MustStartBy, CompleteBy and DisabledOrUnscheduled. Minutes past the deadline, or since the instance was disabled, before the condition counts as a breach. 0 when omitted. |
| **AfterScheduleMinutes** | **int?** | Optional | MustStartBy and CompleteBy. The deadline is this many minutes after each cron occurrence of the instance&#39;s time trigger. Either this or TimeOfDay. |
| **ApproachingAt** | **decimal?** | Optional | MustStartBy and CompleteBy. Raise an Informational early warning when this fraction (0 to 1 exclusive) of the time from the schedule occurrence to the deadline has passed with no run. No early warning when omitted. |
| **MaxMinutes** | **int?** | Optional | MaxDuration. Alert once a run has been running for longer than this many minutes. Minimum 10. Either this or BaselineMultiplier. |
| **IncludePaused** | **bool?** | Optional | MaxDuration. Also measure paused runs. False when omitted. |
| **BaselineMultiplier** | **decimal?** | Optional | MaxDuration. Alert once a run exceeds this multiple of the median duration of recent successful runs, never less than 5 minutes. Either this or MaxMinutes. |
| **BaselineRuns** | **int?** | Optional | MaxDuration and MinimumRecords. How many recent completed runs the baseline median is taken over. 14 when omitted. |
| **AlertOnFirstFailure** | **bool?** | Optional | FailedAfterRetries only. Also alert on the first failure of a retry chain, not only when the retries are exhausted. False when omitted. |
| **Count** | **int?** | Optional | ConsecutiveFailures only. How many consecutive failed runs, with no success between, raise the alert. 3 when omitted. |
| **BaselineFloor** | **decimal?** | Optional | MinimumRecords. Alert when a completed run processed fewer records than this fraction (0 to 1) of the baseline median. |
| **MaxFailedCount** | **int?** | Optional | FailedOrSkipped. Alert when more than this many records of an ended run failed. |
| **MaxFailedPercent** | **decimal?** | Optional | FailedOrSkipped. Alert when more than this percentage (0 to 100) of an ended run&#39;s records failed. |
| **MaxSkippedCount** | **int?** | Optional | FailedOrSkipped. Alert when more than this many records of an ended run were skipped. |
| **MaxSkippedPercent** | **decimal?** | Optional | FailedOrSkipped. Alert when more than this percentage (0 to 100) of an ended run&#39;s records were skipped. |
| **CountUnfinishedAsFailed** | **bool?** | Optional | FailedOrSkipped. Count records that reached neither Loaded nor Failed as failed. False when omitted. |
| **StaleAfterMinutes** | **int?** | Optional | Stale only. Alert when no run has started for this many minutes. Measured from the instance&#39;s creation until its first run. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new AlertRule(
    type: "...",  // required — The rule type (Allowed: MustStartBy, CompleteBy, MaxDuration, FailedAfterRetries, ConsecutiveFailures, MinimumRecords, FailedOrSkipped, Stale, DisabledOrUnscheduled)
    severity: "...",  // optional — The severity alerts from this rule are raised at (Allowed: Critical, High, Medium, Low, Informational). Critical pages on-call for a client-facing outage. High needs action today. Medium is a missed or late run. Low is an overrun or record-count check. Informational never pages. Defaults per type when omitted are Medium for MustStartBy, CompleteBy, FailedAfterRetries and Stale, High for ConsecutiveFailures and DisabledOrUnscheduled, and Low for MaxDuration, MinimumRecords and FailedOrSkipped.
    timeOfDay: "...",  // optional — MustStartBy and CompleteBy. The local time of day, as HH:mm, that is the deadline. Either this or AfterScheduleMinutes.
    varTimeZone: "...",  // optional — MustStartBy and CompleteBy. The IANA or Windows time zone id that TimeOfDay is expressed in. The schedule&#39;s zone when omitted.
    daysOfWeek: ,  // optional — MustStartBy and CompleteBy. The days the rule applies on, by name (e.g. Monday). Every day when omitted.
    graceMinutes: 0,  // optional — MustStartBy, CompleteBy and DisabledOrUnscheduled. Minutes past the deadline, or since the instance was disabled, before the condition counts as a breach. 0 when omitted.
    afterScheduleMinutes: 0,  // optional — MustStartBy and CompleteBy. The deadline is this many minutes after each cron occurrence of the instance&#39;s time trigger. Either this or TimeOfDay.
    approachingAt: 0.0d,  // optional — MustStartBy and CompleteBy. Raise an Informational early warning when this fraction (0 to 1 exclusive) of the time from the schedule occurrence to the deadline has passed with no run. No early warning when omitted.
    maxMinutes: 0,  // optional — MaxDuration. Alert once a run has been running for longer than this many minutes. Minimum 10. Either this or BaselineMultiplier.
    includePaused: true,  // optional — MaxDuration. Also measure paused runs. False when omitted.
    baselineMultiplier: 0.0d,  // optional — MaxDuration. Alert once a run exceeds this multiple of the median duration of recent successful runs, never less than 5 minutes. Either this or MaxMinutes.
    baselineRuns: 0,  // optional — MaxDuration and MinimumRecords. How many recent completed runs the baseline median is taken over. 14 when omitted.
    alertOnFirstFailure: true,  // optional — FailedAfterRetries only. Also alert on the first failure of a retry chain, not only when the retries are exhausted. False when omitted.
    count: 0,  // optional — ConsecutiveFailures only. How many consecutive failed runs, with no success between, raise the alert. 3 when omitted.
    baselineFloor: 0.0d,  // optional — MinimumRecords. Alert when a completed run processed fewer records than this fraction (0 to 1) of the baseline median.
    maxFailedCount: 0,  // optional — FailedOrSkipped. Alert when more than this many records of an ended run failed.
    maxFailedPercent: 0.0d,  // optional — FailedOrSkipped. Alert when more than this percentage (0 to 100) of an ended run&#39;s records failed.
    maxSkippedCount: 0,  // optional — FailedOrSkipped. Alert when more than this many records of an ended run were skipped.
    maxSkippedPercent: 0.0d,  // optional — FailedOrSkipped. Alert when more than this percentage (0 to 100) of an ended run&#39;s records were skipped.
    countUnfinishedAsFailed: true,  // optional — FailedOrSkipped. Count records that reached neither Loaded nor Failed as failed. False when omitted.
    staleAfterMinutes: 0  // optional — Stale only. Alert when no run has started for this many minutes. Measured from the instance&#39;s creation until its first run.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AlertRule>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

