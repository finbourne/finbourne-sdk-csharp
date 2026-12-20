# Finbourne.Sdk.Lusid.Model.FundConfiguration

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Href** | **string** | Optional | The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime. |
| **Id** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **DisplayName** | **string** | Optional | The name of the FundConfiguration. |
| **Description** | **string** | Optional | A description for the FundConfiguration. |
| **DealingFilters** | [List&lt;ComponentFilter&gt;](ComponentFilter.md) | Optional | The set of filters used to decide which JE lines are included in the dealing. |
| **PnlFilters** | [List&lt;ComponentFilter&gt;](ComponentFilter.md) | Optional | The set of filters used to decide which JE lines are included in the PnL. |
| **BackOutFilters** | [List&lt;ComponentFilter&gt;](ComponentFilter.md) | Optional | The set of filters used to decide which JE lines are included in the back outs. |
| **ExternalFeeFilters** | [List&lt;ExternalFeeComponentFilter&gt;](ExternalFeeComponentFilter.md) | Optional | The set of filters used to decide which JE lines are used for inputting fees from an external source. |
| **Properties** | [Dictionary&lt;string, Property&gt;](Property.md) | Optional | A set of properties for the Fund Configuration. |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **BucketSets** | [List&lt;BucketSetDefinition&gt;](BucketSetDefinition.md) | Optional | The ordered set of component bucket set definitions for this fund configuration. Each bucket set defines how JE lines are grouped into buckets at VP finalisation. A change is refused while a Fee of a Fund that uses this fund configuration reads a bucket the change would remove, or would have it read from another bucket set. |
| **ApportionmentBucketSet** | **string** | Optional | The code of the bucket set definition within this fund configuration that is designated as the apportionment bucket set. Must reference a BucketSetDefinition code within the BucketSets collection. Required when the fund configuration has bucket sets. |
| **ApportionmentMethodProperty** | [ApportionmentMethodProperty](ApportionmentMethodProperty.md) | Optional | *No description available.* |
| **PartnershipAccounting** | [PartnershipAccountingConfiguration](PartnershipAccountingConfiguration.md) | Optional | *No description available.* |
| **FundTerms** | [FundTerms](FundTerms.md) | Optional | *No description available.* |
| **Closings** | [List&lt;FundClosing&gt;](FundClosing.md) | Optional | The register of fund closings (first close, subsequent closes, final close) for partnership funds using this configuration. |
| **SplitMappings** | [List&lt;SplitMapping&gt;](SplitMapping.md) | Optional | How transactions are split into price components, by transaction class. Each mapping names the transaction classes it applies to, the bucket set whose per-unit values give the rates, and the buckets to split out. A transaction whose type requests a split but whose class has no mapping is not split. |
| **BucketSetMappings** | **Dictionary&lt;string, string&gt;** | Optional | Maps a usage that LUSID knows, for example UKCorporationTax, to the code of the bucket set on this FundConfiguration that serves it. |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FundConfiguration(
    href: "...",  // optional — The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime.
    id: new ResourceId(...),  // required
    displayName: "...",  // optional — The name of the FundConfiguration.
    description: "...",  // optional — A description for the FundConfiguration.
    dealingFilters: new List<ComponentFilter>(),  // optional — The set of filters used to decide which JE lines are included in the dealing.
    pnlFilters: new List<ComponentFilter>(),  // optional — The set of filters used to decide which JE lines are included in the PnL.
    backOutFilters: new List<ComponentFilter>(),  // optional — The set of filters used to decide which JE lines are included in the back outs.
    externalFeeFilters: new List<ExternalFeeComponentFilter>(),  // optional — The set of filters used to decide which JE lines are used for inputting fees from an external source.
    properties: new Property(...),  // optional — A set of properties for the Fund Configuration.
    varVersion: new ModelVersion(...),  // optional
    bucketSets: new List<BucketSetDefinition>(),  // optional — The ordered set of component bucket set definitions for this fund configuration. Each bucket set defines how JE lines are grouped into buckets at VP finalisation. A change is refused while a Fee of a Fund that uses this fund configuration reads a bucket the change would remove, or would have it read from another bucket set.
    apportionmentBucketSet: "...",  // optional — The code of the bucket set definition within this fund configuration that is designated as the apportionment bucket set. Must reference a BucketSetDefinition code within the BucketSets collection. Required when the fund configuration has bucket sets.
    apportionmentMethodProperty: new ApportionmentMethodProperty(...),  // optional
    partnershipAccounting: new PartnershipAccountingConfiguration(...),  // optional
    fundTerms: new FundTerms(...),  // optional
    closings: new List<FundClosing>(),  // optional — The register of fund closings (first close, subsequent closes, final close) for partnership funds using this configuration.
    splitMappings: new List<SplitMapping>(),  // optional — How transactions are split into price components, by transaction class. Each mapping names the transaction classes it applies to, the bucket set whose per-unit values give the rates, and the buckets to split out. A transaction whose type requests a split but whose class has no mapping is not split.
    bucketSetMappings: ,  // optional — Maps a usage that LUSID knows, for example UKCorporationTax, to the code of the bucket set on this FundConfiguration that serves it.
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FundConfiguration>(json);
```

- [ResourceId](ResourceId.md)
- [ComponentFilter](ComponentFilter.md) — used in `DealingFilters`
- [ComponentFilter](ComponentFilter.md) — used in `PnlFilters`
- [ComponentFilter](ComponentFilter.md) — used in `BackOutFilters`
- [ExternalFeeComponentFilter](ExternalFeeComponentFilter.md) — used in `ExternalFeeFilters`
- [Property](Property.md) — used in `Properties`
- [ModelVersion](ModelVersion.md)
- [BucketSetDefinition](BucketSetDefinition.md) — used in `BucketSets`
- [ApportionmentMethodProperty](ApportionmentMethodProperty.md)
- [PartnershipAccountingConfiguration](PartnershipAccountingConfiguration.md)
- [FundTerms](FundTerms.md)
- [FundClosing](FundClosing.md) — used in `Closings`
- [SplitMapping](SplitMapping.md) — used in `SplitMappings`
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

