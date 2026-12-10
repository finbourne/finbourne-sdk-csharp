# Finbourne.Sdk.Lusid.Model.RecReviewRequirementRule

What the results of one structural category need by way of review: the requirement they carry by default,  and an optional condition that flips it for the results it selects.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **ReviewRequirement** | **string** | Required | Whether this category&#39;s results need reviewing. Available values: Required, NotRequired. |
| **OverrideCondition** | **string** | Optional | A boolean expression over a rec result, e.g. \&quot;resultType eq &#39;Cross&#39;\&quot;. Where it holds for a result, that result is treated as the opposite of the category&#39;s reviewRequirement. Null means the requirement applies to every result in the category. Each run evaluates it after it stamps the result&#39;s streak, so a condition on streak fields sees this run&#39;s streak. Of the review it reads review.asAtDecided, review.propagateUntil and review.propagated as this run settles them, so a condition on review.propagated sees a decision this run propagated. It reads review.status, review.decision and review.decisionGroup as null, and review always exists. A run of a later instance writes exception.instanceNextAbsent, so a condition sees it only on the next run of the result&#39;s own instance. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecReviewRequirementRule(
    reviewRequirement: "...",  // required — Whether this category&#39;s results need reviewing. Available values: Required, NotRequired.
    overrideCondition: "..."  // optional — A boolean expression over a rec result, e.g. \&quot;resultType eq &#39;Cross&#39;\&quot;. Where it holds for a result, that result is treated as the opposite of the category&#39;s reviewRequirement. Null means the requirement applies to every result in the category. Each run evaluates it after it stamps the result&#39;s streak, so a condition on streak fields sees this run&#39;s streak. Of the review it reads review.asAtDecided, review.propagateUntil and review.propagated as this run settles them, so a condition on review.propagated sees a decision this run propagated. It reads review.status, review.decision and review.decisionGroup as null, and review always exists. A run of a later instance writes exception.instanceNextAbsent, so a condition sees it only on the next run of the result&#39;s own instance.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecReviewRequirementRule>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

