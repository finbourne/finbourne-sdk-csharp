# Finbourne.Sdk.Lusid.Model.RecResultException

The exception lifecycle of a rec result. Present only for exception result types  (Break, PartialMatch, PartialCross); null for Match and Cross.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Status** | **string** | Required | Whether the exception is Open or Closed. Available values: Open, Closed. |
| **ClosureType** | **string** | Optional | How the exception was closed. Non-null only when status is Closed. Available values: Cleared, Accepted, ForceMatched, ClosedBySuccessor. |
| **AsAtClosed** | **DateTimeOffset?** | Optional | The asAt of the transaction that closed the exception. Non-null only when status is Closed. |
| **AsAtClosureInvalidated** | **DateTimeOffset?** | Optional | First-failure bookmark: the asAt at which a judgement closure&#39;s validity condition first failed against the latest run&#39;s data. The closure stays until a reviewer clears the decision, which dissolves the group. The run sets the review status to Required. You cannot affirm the decision while the condition fails. |
| **InstanceNextAbsent** | [RecInstanceNextAbsent](RecInstanceNextAbsent.md) | Optional | *No description available.* |
| **StreakClosed** | **bool** | Required | True while this result closes at least one earlier member of its streak as ClosedBySuccessor. Filterable and sortable. |
| **ClosedBy** | [RecAgedResult](RecAgedResult.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecResultException(
    status: "...",  // required — Whether the exception is Open or Closed. Available values: Open, Closed.
    closureType: "...",  // optional — How the exception was closed. Non-null only when status is Closed. Available values: Cleared, Accepted, ForceMatched, ClosedBySuccessor.
    asAtClosed: DateTimeOffset.Now,  // optional — The asAt of the transaction that closed the exception. Non-null only when status is Closed.
    asAtClosureInvalidated: DateTimeOffset.Now,  // optional — First-failure bookmark: the asAt at which a judgement closure&#39;s validity condition first failed against the latest run&#39;s data. The closure stays until a reviewer clears the decision, which dissolves the group. The run sets the review status to Required. You cannot affirm the decision while the condition fails.
    instanceNextAbsent: new RecInstanceNextAbsent(...),  // optional
    streakClosed: true,  // required — True while this result closes at least one earlier member of its streak as ClosedBySuccessor. Filterable and sortable.
    closedBy: new RecAgedResult(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecResultException>(json);
```

- [RecInstanceNextAbsent](RecInstanceNextAbsent.md)
- [RecAgedResult](RecAgedResult.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

