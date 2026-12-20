# Finbourne.Sdk.Lusid.Model.RecResult

An individual reconciliation result — the aggregate result for a set of core rule values within a  rec type, with its type/status, review and exception axes, rule values and item-level detail.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | **string** | Required | The id of the result within its instance: its rec type, result type and result number, e.g. &#39;Holding-break-3&#39;. Unique within the instance, and kept across its runs for as long as the result keeps its result type. |
| **ResultNumber** | **int** | Required | The result&#39;s number within its result type. Kept across runs while the result keeps its type; never reused once assigned. |
| **FirstRunSeen** | **int** | Required | The run in which the result was first assigned its id. |
| **AsAtFirstSeen** | **DateTimeOffset** | Required | The runAsAt of the run in which the result first appeared in its instance, the run numbered firstRunSeen. Written once: re-runs leave it unchanged. |
| **RecType** | **string** | Required | The type of rec that the result belongs to (e.g. Holding). Available values: Holding, CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, External, Instrument, LegalEntity, Portfolio, CustomEntity, Person. |
| **ExternalRecTypeName** | **string** | Optional | The client&#39;s name for an External rec type, as stamped from the matching ruleset&#39;s externalRecType when the run executed. Null for native rec types. Filterable. |
| **CustomEntityType** | **string** | Optional | The name of the custom entity type, which starts with ~. Set when the rec type is CustomEntity and null for every other rec type. Filterable. |
| **InstanceId** | [RecInstanceId](RecInstanceId.md) | Required | *No description available.* |
| **AsAtInstantiated** | **DateTimeOffset** | Required | The asAt datetime at which the instance was first created. |
| **RecDefinitionId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **RecDefinitionDisplayName** | **string** | Required | The display name of the rec definition the rec was instantiated for, as it stood as-at instantiation. Not re-synchronised if the definition is later renamed. |
| **RunNumber** | **int** | Required | The run number within the instance. Increments with each re-run. |
| **RunAsAt** | **DateTimeOffset** | Required | The asAt datetime at which the run happened. |
| **DatesReconciled** | [RecDatesReconciled](RecDatesReconciled.md) | Required | *No description available.* |
| **ResultType** | **string** | Required | The type of result. Exceptions: PartialMatch, PartialCross, Break. Non-exceptions: Match, Cross. Available values: Match, Cross, PartialMatch, PartialCross, Break. |
| **ResultCardinality** | **string** | Required | The item cardinality of the result, read left to right (e.g. OneToOne, ManyToNone). Available values: OneToOne, OneToMany, ManyToOne, ManyToMany, OneToNone, ManyToNone, NoneToOne, NoneToMany, NoneToNone. |
| **ResultLifeCycle** | **string** | Required | The run-over-run change in the result, evaluated each run against the prior run. Available values: New, Unchanged, Changed, Cleared. |
| **Exception** | [RecResultException](RecResultException.md) | Optional | *No description available.* |
| **Review** | [RecResultReview](RecResultReview.md) | Required | *No description available.* |
| **CoreRules** | [List&lt;CoreRuleValues&gt;](CoreRuleValues.md) | Required | The core matching rules and the values that pin this result to its reconciled position. |
| **AggregateRules** | [List&lt;AggregateRuleValues&gt;](AggregateRuleValues.md) | Required | The aggregate matching rules and their measured values. |
| **SupplementalAttributes** | [List&lt;SupplementalAttributeValues&gt;](SupplementalAttributeValues.md) | Required | Additional attribute values carried on the result for context. Do not contribute to matching or the result id. |
| **Items** | [RecResultItemDetails](RecResultItemDetails.md) | Required | *No description available.* |
| **LinkedResults** | [List&lt;RecLinkedResult&gt;](RecLinkedResult.md) | Required | Results of other rec types whose items share an identifier with this result&#39;s items, established by the linking pass of the instance named in linkedInInstance over that instance&#39;s own results and the open exceptions it had adopted from earlier instances. Only exceptions link, and only to exceptions; symmetric. The same pair may appear once per instance that linked it. Set at the end of each run, so empty until then. |
| **Comments** | [List&lt;RecUserComment&gt;](RecUserComment.md) | Required | User-authored comments attached to the result. Carried forward across runs. |
| **Streak** | [RecResultStreak](RecResultStreak.md) | Optional | *No description available.* |
| **Properties** | [Dictionary&lt;string, PerpetualProperty&gt;](PerpetualProperty.md) | Optional | Properties in the RecResult domain. Filterable and sortable. Always includes the properties the matching ruleset populates, with a null value where the result holds none yet. |
| **AssignedUser** | **string** | Optional | The LUSID user id assigned to the result. |
| **AssignedRole** | **string** | Optional | The LUSID IAM role id assigned to the result. |
| **CurrentUserCapabilities** | [Dictionary&lt;string, RecCapability&gt;](RecCapability.md) | Required | The review operations that the calling user can try on the result, keyed by name: provideReviewDecision, assign and annotate. Every key is always present. Evaluated for the calling user at the asAt of the response, so it cannot be filtered or sorted on. A batch response uses the latest asAt. The endpoint for each operation checks its gates again. |
| **Href** | **string** | Optional | The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime. |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecResult(
    id: "...",  // required — The id of the result within its instance: its rec type, result type and result number, e.g. &#39;Holding-break-3&#39;. Unique within the instance, and kept across its runs for as long as the result keeps its result type.
    resultNumber: 0,  // required — The result&#39;s number within its result type. Kept across runs while the result keeps its type; never reused once assigned.
    firstRunSeen: 0,  // required — The run in which the result was first assigned its id.
    asAtFirstSeen: DateTimeOffset.Now,  // required — The runAsAt of the run in which the result first appeared in its instance, the run numbered firstRunSeen. Written once: re-runs leave it unchanged.
    recType: "...",  // required — The type of rec that the result belongs to (e.g. Holding). Available values: Holding, CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, External, Instrument, LegalEntity, Portfolio, CustomEntity, Person.
    externalRecTypeName: "...",  // optional — The client&#39;s name for an External rec type, as stamped from the matching ruleset&#39;s externalRecType when the run executed. Null for native rec types. Filterable.
    customEntityType: "...",  // optional — The name of the custom entity type, which starts with ~. Set when the rec type is CustomEntity and null for every other rec type. Filterable.
    instanceId: new RecInstanceId(...),  // required
    asAtInstantiated: DateTimeOffset.Now,  // required — The asAt datetime at which the instance was first created.
    recDefinitionId: new ResourceId(...),  // required
    recDefinitionDisplayName: "...",  // required — The display name of the rec definition the rec was instantiated for, as it stood as-at instantiation. Not re-synchronised if the definition is later renamed.
    runNumber: 0,  // required — The run number within the instance. Increments with each re-run.
    runAsAt: DateTimeOffset.Now,  // required — The asAt datetime at which the run happened.
    datesReconciled: new RecDatesReconciled(...),  // required
    resultType: "...",  // required — The type of result. Exceptions: PartialMatch, PartialCross, Break. Non-exceptions: Match, Cross. Available values: Match, Cross, PartialMatch, PartialCross, Break.
    resultCardinality: "...",  // required — The item cardinality of the result, read left to right (e.g. OneToOne, ManyToNone). Available values: OneToOne, OneToMany, ManyToOne, ManyToMany, OneToNone, ManyToNone, NoneToOne, NoneToMany, NoneToNone.
    resultLifeCycle: "...",  // required — The run-over-run change in the result, evaluated each run against the prior run. Available values: New, Unchanged, Changed, Cleared.
    exception: new RecResultException(...),  // optional
    review: new RecResultReview(...),  // required
    coreRules: new List<CoreRuleValues>(),  // required — The core matching rules and the values that pin this result to its reconciled position.
    aggregateRules: new List<AggregateRuleValues>(),  // required — The aggregate matching rules and their measured values.
    supplementalAttributes: new List<SupplementalAttributeValues>(),  // required — Additional attribute values carried on the result for context. Do not contribute to matching or the result id.
    items: new RecResultItemDetails(...),  // required
    linkedResults: new List<RecLinkedResult>(),  // required — Results of other rec types whose items share an identifier with this result&#39;s items, established by the linking pass of the instance named in linkedInInstance over that instance&#39;s own results and the open exceptions it had adopted from earlier instances. Only exceptions link, and only to exceptions; symmetric. The same pair may appear once per instance that linked it. Set at the end of each run, so empty until then.
    comments: new List<RecUserComment>(),  // required — User-authored comments attached to the result. Carried forward across runs.
    streak: new RecResultStreak(...),  // optional
    properties: new PerpetualProperty(...),  // optional — Properties in the RecResult domain. Filterable and sortable. Always includes the properties the matching ruleset populates, with a null value where the result holds none yet.
    assignedUser: "...",  // optional — The LUSID user id assigned to the result.
    assignedRole: "...",  // optional — The LUSID IAM role id assigned to the result.
    currentUserCapabilities: new RecCapability(...),  // required — The review operations that the calling user can try on the result, keyed by name: provideReviewDecision, assign and annotate. Every key is always present. Evaluated for the calling user at the asAt of the response, so it cannot be filtered or sorted on. A batch response uses the latest asAt. The endpoint for each operation checks its gates again.
    href: "...",  // optional — The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime.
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
var instance = JsonConvert.DeserializeObject<RecResult>(json);
```

- [RecInstanceId](RecInstanceId.md)
- [ResourceId](ResourceId.md)
- [RecDatesReconciled](RecDatesReconciled.md)
- [RecResultException](RecResultException.md)
- [RecResultReview](RecResultReview.md)
- [CoreRuleValues](CoreRuleValues.md) — used in `CoreRules`
- [AggregateRuleValues](AggregateRuleValues.md) — used in `AggregateRules`
- [SupplementalAttributeValues](SupplementalAttributeValues.md) — used in `SupplementalAttributes`
- [RecResultItemDetails](RecResultItemDetails.md)
- [RecLinkedResult](RecLinkedResult.md) — used in `LinkedResults`
- [RecUserComment](RecUserComment.md) — used in `Comments`
- [RecResultStreak](RecResultStreak.md)
- [PerpetualProperty](PerpetualProperty.md) — used in `Properties`
- [RecCapability](RecCapability.md) — used in `CurrentUserCapabilities`
- [ModelVersion](ModelVersion.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

