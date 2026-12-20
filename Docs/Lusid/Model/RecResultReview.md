# Finbourne.Sdk.Lusid.Model.RecResultReview

The per-result review axis: the workflow state and the recorded review decision. Always present,  including on Match and Cross.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Status** | **string** | Required | The review workflow state: NotRequired, Required or Reviewed. The review configuration sets it. A run sets it to Required when a Force Match no longer holds. Available values: NotRequired, Required, Reviewed. |
| **Decision** | **string** | Optional | The recorded review decision. Null until a decision is made. Available values: Acknowledge, FixAtSource, FixAsGroup, Accept, ForceMatch, Tolerate. |
| **DecisionGroup** | [RecResultDecisionGroup](RecResultDecisionGroup.md) | Optional | *No description available.* |
| **AsAtDecided** | **DateTimeOffset?** | Optional | When the decision was last recorded or affirmed. Null while there is no decision, and on results decided before this field was introduced until they are next decided or affirmed. Filterable and sortable. A null sorts last in either direction. |
| **PropagateUntil** | **DateTimeOffset?** | Optional | The propagation date given with the decision, or null if none was given. Filterable and sortable. A null sorts last in either direction. |
| **Propagated** | **bool** | Required | Whether the decision was propagated from the previous instance rather than recorded by a person. Filterable and sortable. |
| **AdoptedBy** | [RecResultAdoptedBy](RecResultAdoptedBy.md) | Optional | *No description available.* |
| **CloseStreak** | **bool** | Required | Whether the standing decision was recorded with closeStreak. False after the decision is cleared and on a propagated decision. Filterable and sortable. |
| **ReviewingInstance** | [RecResultReviewingInstance](RecResultReviewingInstance.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecResultReview(
    status: "...",  // required — The review workflow state: NotRequired, Required or Reviewed. The review configuration sets it. A run sets it to Required when a Force Match no longer holds. Available values: NotRequired, Required, Reviewed.
    decision: "...",  // optional — The recorded review decision. Null until a decision is made. Available values: Acknowledge, FixAtSource, FixAsGroup, Accept, ForceMatch, Tolerate.
    decisionGroup: new RecResultDecisionGroup(...),  // optional
    asAtDecided: DateTimeOffset.Now,  // optional — When the decision was last recorded or affirmed. Null while there is no decision, and on results decided before this field was introduced until they are next decided or affirmed. Filterable and sortable. A null sorts last in either direction.
    propagateUntil: DateTimeOffset.Now,  // optional — The propagation date given with the decision, or null if none was given. Filterable and sortable. A null sorts last in either direction.
    propagated: true,  // required — Whether the decision was propagated from the previous instance rather than recorded by a person. Filterable and sortable.
    adoptedBy: new RecResultAdoptedBy(...),  // optional
    closeStreak: true,  // required — Whether the standing decision was recorded with closeStreak. False after the decision is cleared and on a propagated decision. Filterable and sortable.
    reviewingInstance: new RecResultReviewingInstance(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecResultReview>(json);
```

- [RecResultDecisionGroup](RecResultDecisionGroup.md)
- [RecResultAdoptedBy](RecResultAdoptedBy.md)
- [RecResultReviewingInstance](RecResultReviewingInstance.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

