# Finbourne.Sdk.Lusid.Model.Fund

A Fund entity.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Href** | **string** | Optional | The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime. |
| **Id** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **DisplayName** | **string** | Optional | The name of the Fund. |
| **Description** | **string** | Optional | A description for the Fund. |
| **BaseCurrency** | **string** | Optional | The base currency of the Fund in ISO 4217 currency code format. All portfolios must be of a matching base currency. |
| **InvestorStructure** | **string** | Required | The Investor structure to be used by the Fund. Available values: NonUnitised, Classes. |
| **PortfolioIds** | [List&lt;PortfolioEntityIdWithDetails&gt;](PortfolioEntityIdWithDetails.md) | Optional | A list of the portfolios on the fund, which are part of the Fund. Note: These must all have the same base currency, which must also match the Fund Base Currency. |
| **FundConfigurationId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **ShortCode** | **string** | Optional | A short code for the Fund. A fund structure tags journal entry lines with the short code of the member they originated from, so it should be unique across the funds of one structure. Optional. |
| **AborId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **ShareClassInstruments** | [List&lt;InstrumentResolutionDetail&gt;](InstrumentResolutionDetail.md) | Optional | Details the user-provided instrument identifiers and the instrument resolved from them. These would be decommissioned in favour of the new AllocationGroups and ShareClasses structures. |
| **Type** | **string** | Optional | The kind of vehicle the fund is, one of the values of the system/fundVehicleType data type. Master and Feeder are deprecated: the structural role of a fund now lives on its fund structure node, and a fund with either type cannot be a member of a fund structure. Available values: Standalone, Master, Feeder, SPV, AIV, TaxBlocker, CarryVehicle, SponsorCommitmentVehicle, CoInvestVehicle, GPInterestHolder, SMA, CTA. |
| **TaxTransparency** | **string** | Optional | Whether the Fund is looked through for tax: Transparent passes its income and gains to its holders as their own, Opaque is taxed in its own right. Optional; if not set, a TaxBlocker is Opaque and a CarryVehicle or GPInterestHolder is Transparent. A fund structure requires it on every SPV and AIV member. Available values: Transparent, Opaque. |
| **InceptionDate** | **DateTimeOffset** | Required | Inception date of the Fund |
| **DecimalPlaces** | **int?** | Optional | Number of decimal places for reporting |
| **ShareClassClosureTolerance** | **decimal?** | Optional | The largest residual NAV, as an absolute amount in the Fund&#39;s base currency, that a share class redeemed to zero units in issue has written off to the Fund automatically at the valuation point where it reaches zero units. The residual is compared after rounding to the base currency&#39;s minor unit, half away from zero, so a tolerance of zero still writes off a residual that rounds to nothing in that currency and keeps one of half a minor unit or more. A residual above the tolerance stays on the class and the valuation point carries a diagnostic. Cannot be negative. Optional; defaults to 10. |
| **YearEndDate** | [DayMonth](DayMonth.md) | Optional | *No description available.* |
| **PrimaryNavType** | [NavType](NavType.md) | Optional | *No description available.* |
| **AdditionalNavTypes** | [List&lt;NavType&gt;](NavType.md) | Optional | The definitions for any additional NAVs on the Fund. |
| **Properties** | [Dictionary&lt;string, Property&gt;](Property.md) | Optional | A set of properties for the Fund. |
| **CreateInstrument** | **bool** | Optional | Whether to master an instrument upon fund creation. For unitised funds (Classes, Series, or Partners), an instrument is mastered per share class. A share class that supplies no ClientInternal identifier gets one of {FundScope}:{Code}:{ShareClassShortCode}. For non-unitised funds, a single instrument is mastered for the fund itself, with a ClientInternal identifier of {FundScope}:{Code}. Defaults to false. |
| **InstrumentScope** | **string** | Optional | The scope in which instruments are mastered when CreateInstrument is true. For non-unitised funds the fund scope also forms part of the fund instrument&#39;s ClientInternal identifier: {FundScope}:{Code}. Defaults to the default instrument scope. Legacy share class instruments are resolved via ShareClassInstrumentScopes instead. |
| **AllocationGroups** | [List&lt;AllocationGroup&gt;](AllocationGroup.md) | Optional | An optional list of Allocation Group definitions for the Fund. |
| **ShareClasses** | [List&lt;ShareClass&gt;](ShareClass.md) | Optional | An optional list of Share Class definitions for the Fund. |
| **FundInstrument** | [FundInstrument](FundInstrument.md) | Optional | *No description available.* |
| **PricingMethodology** | [PricingMethodology](PricingMethodology.md) | Optional | *No description available.* |
| **ReportingPrices** | [List&lt;ReportingPrice&gt;](ReportingPrice.md) | Optional | Share class prices the Fund publishes at each valuation point under labels of its own, alongside the dealing price, for example a mid price for performance reporting. Optional. Each source other than Mid must be published by the valuation recipe of every active NAV type. Labels must be unique and cannot be dealingPrice, dealingBid or dealingOffer. Patch the list whole at /reportingPrices. |
| **DealingEstimates** | [DealingEstimates](DealingEstimates.md) | Optional | *No description available.* |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **WhtParameters** | [WhtParameters](WhtParameters.md) | Optional | *No description available.* |
| **ValuationTemplateId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **PartnershipAccountingPortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **TimeZoneConventions** | [TimeZoneConventions](TimeZoneConventions.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new Fund(
    href: "...",  // optional — The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime.
    id: new ResourceId(...),  // required
    displayName: "...",  // optional — The name of the Fund.
    description: "...",  // optional — A description for the Fund.
    baseCurrency: "...",  // optional — The base currency of the Fund in ISO 4217 currency code format. All portfolios must be of a matching base currency.
    investorStructure: "...",  // required — The Investor structure to be used by the Fund. Available values: NonUnitised, Classes.
    portfolioIds: new List<PortfolioEntityIdWithDetails>(),  // optional — A list of the portfolios on the fund, which are part of the Fund. Note: These must all have the same base currency, which must also match the Fund Base Currency.
    fundConfigurationId: new ResourceId(...),  // optional
    shortCode: "...",  // optional — A short code for the Fund. A fund structure tags journal entry lines with the short code of the member they originated from, so it should be unique across the funds of one structure. Optional.
    aborId: new ResourceId(...),  // optional
    shareClassInstruments: new List<InstrumentResolutionDetail>(),  // optional — Details the user-provided instrument identifiers and the instrument resolved from them. These would be decommissioned in favour of the new AllocationGroups and ShareClasses structures.
    type: "...",  // optional — The kind of vehicle the fund is, one of the values of the system/fundVehicleType data type. Master and Feeder are deprecated: the structural role of a fund now lives on its fund structure node, and a fund with either type cannot be a member of a fund structure. Available values: Standalone, Master, Feeder, SPV, AIV, TaxBlocker, CarryVehicle, SponsorCommitmentVehicle, CoInvestVehicle, GPInterestHolder, SMA, CTA.
    taxTransparency: "...",  // optional — Whether the Fund is looked through for tax: Transparent passes its income and gains to its holders as their own, Opaque is taxed in its own right. Optional; if not set, a TaxBlocker is Opaque and a CarryVehicle or GPInterestHolder is Transparent. A fund structure requires it on every SPV and AIV member. Available values: Transparent, Opaque.
    inceptionDate: DateTimeOffset.Now,  // required — Inception date of the Fund
    decimalPlaces: 0,  // optional — Number of decimal places for reporting
    shareClassClosureTolerance: 0.0d,  // optional — The largest residual NAV, as an absolute amount in the Fund&#39;s base currency, that a share class redeemed to zero units in issue has written off to the Fund automatically at the valuation point where it reaches zero units. The residual is compared after rounding to the base currency&#39;s minor unit, half away from zero, so a tolerance of zero still writes off a residual that rounds to nothing in that currency and keeps one of half a minor unit or more. A residual above the tolerance stays on the class and the valuation point carries a diagnostic. Cannot be negative. Optional; defaults to 10.
    yearEndDate: new DayMonth(...),  // optional
    primaryNavType: new NavType(...),  // optional
    additionalNavTypes: new List<NavType>(),  // optional — The definitions for any additional NAVs on the Fund.
    properties: new Property(...),  // optional — A set of properties for the Fund.
    createInstrument: true,  // optional — Whether to master an instrument upon fund creation. For unitised funds (Classes, Series, or Partners), an instrument is mastered per share class. A share class that supplies no ClientInternal identifier gets one of {FundScope}:{Code}:{ShareClassShortCode}. For non-unitised funds, a single instrument is mastered for the fund itself, with a ClientInternal identifier of {FundScope}:{Code}. Defaults to false.
    instrumentScope: "...",  // optional — The scope in which instruments are mastered when CreateInstrument is true. For non-unitised funds the fund scope also forms part of the fund instrument&#39;s ClientInternal identifier: {FundScope}:{Code}. Defaults to the default instrument scope. Legacy share class instruments are resolved via ShareClassInstrumentScopes instead.
    allocationGroups: new List<AllocationGroup>(),  // optional — An optional list of Allocation Group definitions for the Fund.
    shareClasses: new List<ShareClass>(),  // optional — An optional list of Share Class definitions for the Fund.
    fundInstrument: new FundInstrument(...),  // optional
    pricingMethodology: new PricingMethodology(...),  // optional
    reportingPrices: new List<ReportingPrice>(),  // optional — Share class prices the Fund publishes at each valuation point under labels of its own, alongside the dealing price, for example a mid price for performance reporting. Optional. Each source other than Mid must be published by the valuation recipe of every active NAV type. Labels must be unique and cannot be dealingPrice, dealingBid or dealingOffer. Patch the list whole at /reportingPrices.
    dealingEstimates: new DealingEstimates(...),  // optional
    varVersion: new ModelVersion(...),  // optional
    whtParameters: new WhtParameters(...),  // optional
    valuationTemplateId: new ResourceId(...),  // optional
    partnershipAccountingPortfolioId: new ResourceId(...),  // optional
    timeZoneConventions: new TimeZoneConventions(...),  // optional
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<Fund>(json);
```

- [ResourceId](ResourceId.md)
- [PortfolioEntityIdWithDetails](PortfolioEntityIdWithDetails.md) — used in `PortfolioIds`
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [InstrumentResolutionDetail](InstrumentResolutionDetail.md) — used in `ShareClassInstruments`
- [DayMonth](DayMonth.md)
- [NavType](NavType.md)
- [NavType](NavType.md) — used in `AdditionalNavTypes`
- [Property](Property.md) — used in `Properties`
- [AllocationGroup](AllocationGroup.md) — used in `AllocationGroups`
- [ShareClass](ShareClass.md) — used in `ShareClasses`
- [FundInstrument](FundInstrument.md)
- [PricingMethodology](PricingMethodology.md)
- [ReportingPrice](ReportingPrice.md) — used in `ReportingPrices`
- [DealingEstimates](DealingEstimates.md)
- [ModelVersion](ModelVersion.md)
- [WhtParameters](WhtParameters.md)
- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [TimeZoneConventions](TimeZoneConventions.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

