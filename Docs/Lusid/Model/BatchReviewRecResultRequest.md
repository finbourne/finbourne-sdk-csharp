# Finbourne.Sdk.Lusid.Model.BatchReviewRecResultRequest

One item of a batch review request: applies review content to its targeted rec result(s), the instance's own and  those it has adopted. Exactly one target, except FixAsGroup/ForceMatch which require two or more. A result id is  unique within one instance. Every item names the rec type of its targets, so a group decision covers results of one  rec type only.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstanceId** | [RecInstanceId](RecInstanceId.md) | Required | *No description available.* |
| **RecType** | **string** | Required | The rec type whose results this item targets (e.g. Holding). Available values: Holding, CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, External, Instrument, LegalEntity, Portfolio, CustomEntity, Person. |
| **RecResultIds** | **List&lt;string&gt;** | Required | The instance&#39;s own rec results targeted by this batch item, which may be empty when adoptedResults names the targets. Exactly one target across both, except FixAsGroup/ForceMatch which require two or more. A decision on a result that a later instance has adopted is refused here; name it in adoptedResults of an item for that instance. |
| **AdoptedResults** | [List&lt;BatchReviewAdoptedRecResult&gt;](BatchReviewAdoptedRecResult.md) | Optional | Results of earlier instances that this item&#39;s instance has adopted, decided in this instance&#39;s result set. Optional. Each must have review.adoptedBy naming this item&#39;s instance and be of this item&#39;s rec type. FixAtSource, FixAsGroup and propagateUntil are refused on them. |
| **Decision** | [RecResultDecisionUpdate](RecResultDecisionUpdate.md) | Optional | *No description available.* |
| **AssignedUser** | [RecResultAssignmentUpdate](RecResultAssignmentUpdate.md) | Optional | *No description available.* |
| **AssignedRole** | [RecResultAssignmentUpdate](RecResultAssignmentUpdate.md) | Optional | *No description available.* |
| **AddCommentText** | **string** | Optional | Optional comment text to add to each targeted result. |
| **Properties** | [List&lt;PerpetualProperty&gt;](PerpetualProperty.md) | Optional | Properties in the RecResult domain to set on each result. A property with a null value is deleted and omitted properties are left unchanged. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new BatchReviewRecResultRequest(
    instanceId: new RecInstanceId(...),  // required
    recType: "...",  // required — The rec type whose results this item targets (e.g. Holding). Available values: Holding, CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, External, Instrument, LegalEntity, Portfolio, CustomEntity, Person.
    recResultIds: ,  // required — The instance&#39;s own rec results targeted by this batch item, which may be empty when adoptedResults names the targets. Exactly one target across both, except FixAsGroup/ForceMatch which require two or more. A decision on a result that a later instance has adopted is refused here; name it in adoptedResults of an item for that instance.
    adoptedResults: new List<BatchReviewAdoptedRecResult>(),  // optional — Results of earlier instances that this item&#39;s instance has adopted, decided in this instance&#39;s result set. Optional. Each must have review.adoptedBy naming this item&#39;s instance and be of this item&#39;s rec type. FixAtSource, FixAsGroup and propagateUntil are refused on them.
    decision: new RecResultDecisionUpdate(...),  // optional
    assignedUser: new RecResultAssignmentUpdate(...),  // optional
    assignedRole: new RecResultAssignmentUpdate(...),  // optional
    addCommentText: "...",  // optional — Optional comment text to add to each targeted result.
    properties: new List<PerpetualProperty>()  // optional — Properties in the RecResult domain to set on each result. A property with a null value is deleted and omitted properties are left unchanged.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<BatchReviewRecResultRequest>(json);
```


## Related Models

- [RecInstanceId](RecInstanceId.md)
- [BatchReviewAdoptedRecResult](BatchReviewAdoptedRecResult.md) — used in `AdoptedResults`
- [RecResultDecisionUpdate](RecResultDecisionUpdate.md)
- [RecResultAssignmentUpdate](RecResultAssignmentUpdate.md)
- [RecResultAssignmentUpdate](RecResultAssignmentUpdate.md)
- [PerpetualProperty](PerpetualProperty.md) — used in `Properties`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

