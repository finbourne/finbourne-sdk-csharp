# Finbourne.Sdk.Lusid.Model.RecResultDecisionUpdate

The decision update within a batch review item. Omitting the object leaves the existing decision  untouched; a null value nullifies it (dissolving any group).
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Value** | **string** | Optional | The decision value. Null nullifies the decision. Available values: Acknowledge, FixAtSource, FixAsGroup, Accept, ForceMatch, Tolerate. |
| **Affirm** | **bool** | Optional | Whether to affirm an existing decision (e.g. after revisions were requested). |
| **CoreRulesExcused** | **List&lt;string&gt;** | Optional | The ruleNames of the core rules excused by a ForceMatch. Identical on every group member; non-null only for ForceMatch. |
| **PropagateUntil** | [DateTimeOrCutLabel](DateTimeOrCutLabel.md) | Optional | A date-time or cut label up to which the decision propagates to later instances. Exclusive: an instance instantiated on it does not receive the decision. Allowed with any decision value, not with affirm or without a value. Must be later than the asAtInstantiated of the result&#39;s instance. Identical on every member of a group decision. Recording a decision again replaces it; omitting it leaves none. |
| **CloseStreak** | **bool?** | Optional | Close the open earlier members of the target&#39;s streak as ClosedBySuccessor too. Allowed only with value Accept or ForceMatch. Defaults to false. Recording the decision again reopens the members it closed. Affirming closes any member that has become eligible since. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecResultDecisionUpdate(
    value: "...",  // optional — The decision value. Null nullifies the decision. Available values: Acknowledge, FixAtSource, FixAsGroup, Accept, ForceMatch, Tolerate.
    affirm: true,  // optional — Whether to affirm an existing decision (e.g. after revisions were requested).
    coreRulesExcused: ,  // optional — The ruleNames of the core rules excused by a ForceMatch. Identical on every group member; non-null only for ForceMatch.
    propagateUntil: new DateTimeOrCutLabel(...),  // optional — A date-time or cut label up to which the decision propagates to later instances. Exclusive: an instance instantiated on it does not receive the decision. Allowed with any decision value, not with affirm or without a value. Must be later than the asAtInstantiated of the result&#39;s instance. Identical on every member of a group decision. Recording a decision again replaces it; omitting it leaves none.
    closeStreak: true  // optional — Close the open earlier members of the target&#39;s streak as ClosedBySuccessor too. Allowed only with value Accept or ForceMatch. Defaults to false. Recording the decision again reopens the members it closed. Affirming closes any member that has become eligible since.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecResultDecisionUpdate>(json);
```

- [DateTimeOrCutLabel](DateTimeOrCutLabel.md) — used in `PropagateUntil`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

