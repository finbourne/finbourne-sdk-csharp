# Finbourne.Sdk.Lusid.Model.FundIdList

> **Inherits from:** [ReferenceList](ReferenceList.md)

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Values** | [List&lt;ResourceId&gt;](ResourceId.md) | Required | *No description available.* |
| **NavTypeCodesHint** | **List&lt;string&gt;** | Optional | The NAV type codes this list nominates, in priority order; entries may contain &#39;*&#39; wildcards.  For each entry that names no NAV type of its own, the first matching code the fund defines is  picked. An empty hint picks the fund&#39;s primary (official) NAV type; when nothing matches,  NavTypeFallback decides. Optional. |
| **EntryNavTypeCodes** | **List&lt;string&gt;** | Optional | The NAV type code each entry of Values runs on, by position, so the same fund can appear more than  once with different NAV types. An empty string leaves that entry to NavTypeCodesHint. Each other  code must be one the fund defines. Optional; when given it must have one element per entry of Values. |
| **NavTypeFallback** | **string** | Optional | Available values: Primary, Exclude. |
| **ReferenceListType** | **string** | Required | The reference list values. Available values: PortfolioGroupIdList, PortfolioIdList, AddressKeyList, StringList, InstrumentList, DecimalList, PropertyList, FundIdList, FilteredFundIdList, FilteredPortfolioIdList, StringMapList. Default: `ReferenceListTypeEnum.FundIdList` |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FundIdList(
    values: new List<ResourceId>(),  // required
    navTypeCodesHint: ,  // optional — The NAV type codes this list nominates, in priority order; entries may contain &#39;*&#39; wildcards.  For each entry that names no NAV type of its own, the first matching code the fund defines is  picked. An empty hint picks the fund&#39;s primary (official) NAV type; when nothing matches,  NavTypeFallback decides. Optional.
    entryNavTypeCodes: ,  // optional — The NAV type code each entry of Values runs on, by position, so the same fund can appear more than  once with different NAV types. An empty string leaves that entry to NavTypeCodesHint. Each other  code must be one the fund defines. Optional; when given it must have one element per entry of Values.
    navTypeFallback: "...",  // optional — Available values: Primary, Exclude.
    referenceListType: "..."  // required — The reference list values. Available values: PortfolioGroupIdList, PortfolioIdList, AddressKeyList, StringList, InstrumentList, DecimalList, PropertyList, FundIdList, FilteredFundIdList, FilteredPortfolioIdList, StringMapList.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FundIdList>(json);
```



- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

