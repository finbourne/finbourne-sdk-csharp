# Finbourne.Sdk.Lusid.Model.ValuationPoint

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Href** | **string** | Optional | The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime. |
| **ValuationPointCode** | **string** | Optional | The code of the Valuation Point. |
| **Variant** | **string** | Optional | The Variant name for the Valuation Point. |
| **Name** | **string** | Optional | Identifiable Name assigned to the Valuation Point. |
| **Status** | **string** | Required | The status of the Valuation Point. Available values: Undefined, Estimate, Final, Candidate, Unofficial, Rejected. |
| **ApplyClearDown** | **bool** | Optional | Indicates whether a clear down was applied when the Valuation Point was created. |
| **EffectiveAt** | **DateTimeOffset** | Required | The effective time of the Valuation Point. |
| **QueryAsAt** | **DateTimeOffset** | Optional | The AsAt time of the Valuation Point. This is the AsAt time that will be used when requests are made using the entry. |
| **HoldingsAsAt** | **DateTimeOffset** | Optional | The AsAt time used for building holdings in the Valuation Point. |
| **ValuationAsAt** | **DateTimeOffset** | Optional | The AsAt time used for performing valuations in the Valuation Point. |
| **Previous** | [PreviousValuationPoint](PreviousValuationPoint.md) | Optional | *No description available.* |
| **Properties** | [Dictionary&lt;string, Property&gt;](Property.md) | Optional | The Valuation Point properties. These are from the &#39;DiaryEntry&#39; domain. |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **StagedModifications** | [StagedModificationsInfo](StagedModificationsInfo.md) | Optional | *No description available.* |
| **BucketSetSeeds** | [List&lt;BucketSetSeed&gt;](BucketSetSeed.md) | Optional | The bucket set seeds set on this variant of the Valuation Point. Null when it has none. |
| **ApplyDeemedDisposals** | [List&lt;DeemedDisposalSelection&gt;](DeemedDisposalSelection.md) | Optional | The deemed disposal definitions this variant of the Valuation Point applies, in the order they run, each with its mode, &#39;Recalculate&#39; or &#39;Fixed&#39;. Empty when it applies none. |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ValuationPoint(
    href: "...",  // optional — The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime.
    valuationPointCode: "...",  // optional — The code of the Valuation Point.
    variant: "...",  // optional — The Variant name for the Valuation Point.
    name: "...",  // optional — Identifiable Name assigned to the Valuation Point.
    status: "...",  // required — The status of the Valuation Point. Available values: Undefined, Estimate, Final, Candidate, Unofficial, Rejected.
    applyClearDown: true,  // optional — Indicates whether a clear down was applied when the Valuation Point was created.
    effectiveAt: DateTimeOffset.Now,  // required — The effective time of the Valuation Point.
    queryAsAt: DateTimeOffset.Now,  // optional — The AsAt time of the Valuation Point. This is the AsAt time that will be used when requests are made using the entry.
    holdingsAsAt: DateTimeOffset.Now,  // optional — The AsAt time used for building holdings in the Valuation Point.
    valuationAsAt: DateTimeOffset.Now,  // optional — The AsAt time used for performing valuations in the Valuation Point.
    previous: new PreviousValuationPoint(...),  // optional
    properties: new Property(...),  // optional — The Valuation Point properties. These are from the &#39;DiaryEntry&#39; domain.
    varVersion: new ModelVersion(...),  // optional
    stagedModifications: new StagedModificationsInfo(...),  // optional
    bucketSetSeeds: new List<BucketSetSeed>(),  // optional — The bucket set seeds set on this variant of the Valuation Point. Null when it has none.
    applyDeemedDisposals: new List<DeemedDisposalSelection>(),  // optional — The deemed disposal definitions this variant of the Valuation Point applies, in the order they run, each with its mode, &#39;Recalculate&#39; or &#39;Fixed&#39;. Empty when it applies none.
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ValuationPoint>(json);
```

- [PreviousValuationPoint](PreviousValuationPoint.md)
- [Property](Property.md) — used in `Properties`
- [ModelVersion](ModelVersion.md)
- [StagedModificationsInfo](StagedModificationsInfo.md)
- [BucketSetSeed](BucketSetSeed.md) — used in `BucketSetSeeds`
- [DeemedDisposalSelection](DeemedDisposalSelection.md) — used in `ApplyDeemedDisposals`
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

