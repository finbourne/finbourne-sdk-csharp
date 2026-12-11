# Finbourne.Sdk.Lusid.Model.RecResultSet

The collection of reconciliation results for a given rec type within a rec instance. Identified by  its rec type and instance. The latest run's data is promoted to the root; prior runs are available  via previousRuns.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RecType** | **string** | Required | The type of rec that this result set belongs to (e.g. Holding). Together with the rec instance, this uniquely identifies the result set. Available values: Holding, CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, External, Instrument, LegalEntity, Portfolio, CustomEntity, Person. |
| **ExternalRecTypeName** | **string** | Optional | The client&#39;s name for an External rec type, as stamped from the matching ruleset&#39;s externalRecType when the run executed. Null for native rec types. Filterable. |
| **CustomEntityType** | **string** | Optional | The name of the custom entity type, which starts with ~. Set when the rec type is CustomEntity and null for every other rec type. Filterable. |
| **RecInstance** | [RecInstanceSummary](RecInstanceSummary.md) | Required | *No description available.* |
| **RunNumber** | **int** | Required | The run number within the instance. Increments with each re-run. |
| **RunAsAt** | **DateTimeOffset** | Required | The asAt datetime at which the run happened. |
| **Execution** | [RecExecution](RecExecution.md) | Required | *No description available.* |
| **DatesReconciled** | [RecDatesReconciled](RecDatesReconciled.md) | Required | *No description available.* |
| **ResultCounts** | [RecResultCounts](RecResultCounts.md) | Required | *No description available.* |
| **Review** | [RecReview](RecReview.md) | Required | *No description available.* |
| **ApprovalStatus** | **string** | Required | The position of this result set in the approval ceremony. Available values: UnderReview, PendingApproval, RevisionsRequested, Approved, NotApplicable. |
| **RequiredApprovals** | [List&lt;RecRequiredApproval&gt;](RecRequiredApproval.md) | Required | The approval slots required for this result set, passed through from the rec definition&#39;s review configuration. May be empty. |
| **Submissions** | [List&lt;RecSubmission&gt;](RecSubmission.md) | Required | An append-only log of review submissions. May be empty. |
| **Decisions** | [List&lt;RecApprovalDecision&gt;](RecApprovalDecision.md) | Required | An append-only log of approver decisions. May be empty. |
| **PreviousRuns** | [List&lt;RecSupersededRun&gt;](RecSupersededRun.md) | Required | Prior run snapshots, each frozen at the point of re-run. Populated only when includePreviousRuns is true. |
| **CurrentUserCapabilities** | [Dictionary&lt;string, RecCapability&gt;](RecCapability.md) | Required | The approval operations that the calling user can try on the result set, keyed by name: submitForApproval and provideApprovalDecision. Every key is always present. Evaluated for the calling user at the asAt of the response, so it cannot be filtered or sorted on. A client must also check currentUserCanDecide of the approval slot before it offers a decision. The endpoint for each operation checks its gates again. |
| **Href** | **string** | Optional | The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime. |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecResultSet(
    recType: "...",  // required — The type of rec that this result set belongs to (e.g. Holding). Together with the rec instance, this uniquely identifies the result set. Available values: Holding, CashHolding, Valuation, InputTransaction, OutputTransaction, SettlementActivity, External, Instrument, LegalEntity, Portfolio, CustomEntity, Person.
    externalRecTypeName: "...",  // optional — The client&#39;s name for an External rec type, as stamped from the matching ruleset&#39;s externalRecType when the run executed. Null for native rec types. Filterable.
    customEntityType: "...",  // optional — The name of the custom entity type, which starts with ~. Set when the rec type is CustomEntity and null for every other rec type. Filterable.
    recInstance: new RecInstanceSummary(...),  // required
    runNumber: 0,  // required — The run number within the instance. Increments with each re-run.
    runAsAt: DateTimeOffset.Now,  // required — The asAt datetime at which the run happened.
    execution: new RecExecution(...),  // required
    datesReconciled: new RecDatesReconciled(...),  // required
    resultCounts: new RecResultCounts(...),  // required
    review: new RecReview(...),  // required
    approvalStatus: "...",  // required — The position of this result set in the approval ceremony. Available values: UnderReview, PendingApproval, RevisionsRequested, Approved, NotApplicable.
    requiredApprovals: new List<RecRequiredApproval>(),  // required — The approval slots required for this result set, passed through from the rec definition&#39;s review configuration. May be empty.
    submissions: new List<RecSubmission>(),  // required — An append-only log of review submissions. May be empty.
    decisions: new List<RecApprovalDecision>(),  // required — An append-only log of approver decisions. May be empty.
    previousRuns: new List<RecSupersededRun>(),  // required — Prior run snapshots, each frozen at the point of re-run. Populated only when includePreviousRuns is true.
    currentUserCapabilities: new RecCapability(...),  // required — The approval operations that the calling user can try on the result set, keyed by name: submitForApproval and provideApprovalDecision. Every key is always present. Evaluated for the calling user at the asAt of the response, so it cannot be filtered or sorted on. A client must also check currentUserCanDecide of the approval slot before it offers a decision. The endpoint for each operation checks its gates again.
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
var instance = JsonConvert.DeserializeObject<RecResultSet>(json);
```

- [RecInstanceSummary](RecInstanceSummary.md)
- [RecExecution](RecExecution.md)
- [RecDatesReconciled](RecDatesReconciled.md)
- [RecResultCounts](RecResultCounts.md)
- [RecReview](RecReview.md)
- [RecRequiredApproval](RecRequiredApproval.md) — used in `RequiredApprovals`
- [RecSubmission](RecSubmission.md) — used in `Submissions`
- [RecApprovalDecision](RecApprovalDecision.md) — used in `Decisions`
- [RecSupersededRun](RecSupersededRun.md) — used in `PreviousRuns`
- [RecCapability](RecCapability.md) — used in `CurrentUserCapabilities`
- [ModelVersion](ModelVersion.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

