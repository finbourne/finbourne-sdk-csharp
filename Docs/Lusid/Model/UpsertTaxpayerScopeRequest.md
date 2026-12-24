# Finbourne.Sdk.Lusid.Model.UpsertTaxpayerScopeRequest

The request used to create a Taxpayer Scope, or to replace all of its options from an effective datetime.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **DisplayName** | **string** | Required | The name of the taxpayer. Filterable. |
| **Description** | **string** | Optional | A description of the taxpayer. Optional. Filterable. |
| **WindowDaysBefore** | **int?** | Optional | The number of days before a loss sale in which an acquisition is a replacement, from 0 to 365. Defaults to 30 if not specified. |
| **WindowDaysAfter** | **int?** | Optional | The number of days after a loss sale in which an acquisition is a replacement, from 0 to 365. Defaults to 30 if not specified. |
| **InScopeInstrumentTypes** | **List&lt;string&gt;** | Optional | The instrument types the loss deferral rule is applied to, for example &#39;Equity&#39;. Letters and digits only, at most 100 entries. An empty list leaves the choice to the defaults of the regime. |
| **ExceptionOnlyInstrumentTypes** | **List&lt;string&gt;** | Optional | The instrument types that are raised as an exception for review and never matched automatically. Letters and digits only, at most 100 entries. An instrument type cannot also be in inScopeInstrumentTypes. |
| **IncludeDigitalAssets** | **bool?** | Optional | Whether the loss deferral rule is applied to spot digital assets. Defaults to false if not specified. |
| **TaxYearEnd** | [TaxpayerScopeTaxYearEnd](TaxpayerScopeTaxYearEnd.md) | Optional | *No description available.* |
| **EquivalenceGroupDatasetId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **EffectiveAt** | **DateTimeOffset?** | Optional | The effective datetime from which the options apply. Defaults to the current LUSID system datetime if not specified. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new UpsertTaxpayerScopeRequest(
    displayName: "...",  // required — The name of the taxpayer. Filterable.
    description: "...",  // optional — A description of the taxpayer. Optional. Filterable.
    windowDaysBefore: 0,  // optional — The number of days before a loss sale in which an acquisition is a replacement, from 0 to 365. Defaults to 30 if not specified.
    windowDaysAfter: 0,  // optional — The number of days after a loss sale in which an acquisition is a replacement, from 0 to 365. Defaults to 30 if not specified.
    inScopeInstrumentTypes: ,  // optional — The instrument types the loss deferral rule is applied to, for example &#39;Equity&#39;. Letters and digits only, at most 100 entries. An empty list leaves the choice to the defaults of the regime.
    exceptionOnlyInstrumentTypes: ,  // optional — The instrument types that are raised as an exception for review and never matched automatically. Letters and digits only, at most 100 entries. An instrument type cannot also be in inScopeInstrumentTypes.
    includeDigitalAssets: true,  // optional — Whether the loss deferral rule is applied to spot digital assets. Defaults to false if not specified.
    taxYearEnd: new TaxpayerScopeTaxYearEnd(...),  // optional
    equivalenceGroupDatasetId: new ResourceId(...),  // optional
    effectiveAt: DateTimeOffset.Now  // optional — The effective datetime from which the options apply. Defaults to the current LUSID system datetime if not specified.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<UpsertTaxpayerScopeRequest>(json);
```

- [TaxpayerScopeTaxYearEnd](TaxpayerScopeTaxYearEnd.md)
- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

