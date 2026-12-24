# Finbourne.Sdk.Lusid.Model.TaxpayerScope

One taxpayer, and the options of the loss deferral rule that apply to it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Href** | **string** | Optional | The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime. |
| **Id** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **DisplayName** | **string** | Required | The name of the taxpayer. Filterable. |
| **Description** | **string** | Optional | A description of the taxpayer. Optional. Filterable. |
| **WindowDaysBefore** | **int** | Required | The number of days before a loss sale in which an acquisition is a replacement, from 0 to 365. Defaults to 30 if not specified. |
| **WindowDaysAfter** | **int** | Required | The number of days after a loss sale in which an acquisition is a replacement, from 0 to 365. Defaults to 30 if not specified. |
| **InScopeInstrumentTypes** | **List&lt;string&gt;** | Required | The instrument types the loss deferral rule is applied to, for example &#39;Equity&#39;. Letters and digits only, at most 100 entries. An empty list leaves the choice to the defaults of the regime. |
| **ExceptionOnlyInstrumentTypes** | **List&lt;string&gt;** | Required | The instrument types that are raised as an exception for review and never matched automatically. Letters and digits only, at most 100 entries. An instrument type cannot also be in inScopeInstrumentTypes. |
| **IncludeDigitalAssets** | **bool** | Required | Whether the loss deferral rule is applied to spot digital assets. Defaults to false if not specified. |
| **TaxYearEnd** | [TaxpayerScopeTaxYearEnd](TaxpayerScopeTaxYearEnd.md) | Required | *No description available.* |
| **EquivalenceGroupDatasetId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxpayerScope(
    href: "...",  // optional — The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime.
    id: new ResourceId(...),  // required
    displayName: "...",  // required — The name of the taxpayer. Filterable.
    description: "...",  // optional — A description of the taxpayer. Optional. Filterable.
    windowDaysBefore: 0,  // required — The number of days before a loss sale in which an acquisition is a replacement, from 0 to 365. Defaults to 30 if not specified.
    windowDaysAfter: 0,  // required — The number of days after a loss sale in which an acquisition is a replacement, from 0 to 365. Defaults to 30 if not specified.
    inScopeInstrumentTypes: ,  // required — The instrument types the loss deferral rule is applied to, for example &#39;Equity&#39;. Letters and digits only, at most 100 entries. An empty list leaves the choice to the defaults of the regime.
    exceptionOnlyInstrumentTypes: ,  // required — The instrument types that are raised as an exception for review and never matched automatically. Letters and digits only, at most 100 entries. An instrument type cannot also be in inScopeInstrumentTypes.
    includeDigitalAssets: true,  // required — Whether the loss deferral rule is applied to spot digital assets. Defaults to false if not specified.
    taxYearEnd: new TaxpayerScopeTaxYearEnd(...),  // required
    equivalenceGroupDatasetId: new ResourceId(...),  // optional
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
var instance = JsonConvert.DeserializeObject<TaxpayerScope>(json);
```

- [ResourceId](ResourceId.md)
- [TaxpayerScopeTaxYearEnd](TaxpayerScopeTaxYearEnd.md)
- [ResourceId](ResourceId.md)
- [ModelVersion](ModelVersion.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

