# Finbourne.Sdk.Lusid.Model.RegistryLine

A line of a portfolio's registry: a partner register line with the fields of a holding row and its capital  balances. Registry lines are never holdings, so a line here is absent from the portfolio's holdings.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **InstrumentScope** | **string** | Optional | The scope in which the line&#39;s capital-interest instrument is in. |
| **InstrumentUid** | **string** | Required | The unique Lusid Instrument Id (LUID) of the capital-interest instrument of the line. |
| **SubHoldingKeys** | [Dictionary&lt;string, PerpetualProperty&gt;](PerpetualProperty.md) | Optional | The sub-holding properties which identify the holding. Each property will be from the &#39;Transaction&#39; domain. These are configured on a transaction portfolio. |
| **Properties** | [Dictionary&lt;string, Property&gt;](Property.md) | Optional | The properties which have been requested to be decorated onto the line. These will be from the &#39;Instrument&#39; or &#39;Holding&#39; domain; the capital balances are available as &#39;Holding/system&#39; properties when requested by key. |
| **HoldingType** | **string** | Required | The code for the type of the holding e.g. P, B, C, R, F etc. |
| **HoldingTypeName** | **string** | Optional | The decoded type of the holding e.g. Position, Balance, CashCommitment, Receivable, ForwardFX etc. |
| **Units** | **decimal** | Required | The number of units of the line, one per open line. |
| **SettledUnits** | **decimal** | Required | The number of settled units of the line. |
| **Cost** | [CurrencyAndAmount](CurrencyAndAmount.md) | Required | *No description available.* |
| **CostPortfolioCcy** | [CurrencyAndAmount](CurrencyAndAmount.md) | Required | *No description available.* |
| **Currency** | **string** | Optional | The commitment currency of the line. |
| **HoldingId** | **long?** | Optional | A single identifier for the line within the portfolio, constructed from the LusidInstrumentId, sub-holding keys and currency. |
| **InvestorRecordId** | **string** | Required | The identifier of the investor record the line belongs to, as the partners register serves it: the value of its Instrument/default/FundEntityId property when it has one, otherwise the InvestorEntityId its CapitalInterest declares when that is a single value, otherwise its LUSID instrument id. An InvestorEntityId in the &#39;idTypeScope/idTypeCode/value&#39; form is served as the LUSID instrument id until the partner routes accept that form. |
| **CommitmentLineId** | **string** | Required | The identifier of the commitment (register) line, as its capital-interest instrument declares it. |
| **Committed** | **decimal** | Required | The committed capital, in the commitment currency. |
| **UncalledCommitment** | **decimal** | Required | The commitment not yet called, in the commitment currency. |
| **PaidIn** | **decimal** | Required | The capital paid in, in the commitment currency. |
| **Returned** | **decimal** | Required | The capital returned, in the commitment currency. |
| **Recallable** | **decimal** | Required | The returned capital that may be recalled, in the commitment currency. |
| **Unfunded** | **decimal** | Required | The unfunded commitment: the uncalled commitment plus the recallable capital, in the commitment currency. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RegistryLine(
    portfolioId: new ResourceId(...),  // required
    instrumentScope: "...",  // optional — The scope in which the line&#39;s capital-interest instrument is in.
    instrumentUid: "...",  // required — The unique Lusid Instrument Id (LUID) of the capital-interest instrument of the line.
    subHoldingKeys: new PerpetualProperty(...),  // optional — The sub-holding properties which identify the holding. Each property will be from the &#39;Transaction&#39; domain. These are configured on a transaction portfolio.
    properties: new Property(...),  // optional — The properties which have been requested to be decorated onto the line. These will be from the &#39;Instrument&#39; or &#39;Holding&#39; domain; the capital balances are available as &#39;Holding/system&#39; properties when requested by key.
    holdingType: "...",  // required — The code for the type of the holding e.g. P, B, C, R, F etc.
    holdingTypeName: "...",  // optional — The decoded type of the holding e.g. Position, Balance, CashCommitment, Receivable, ForwardFX etc.
    units: 0.0d,  // required — The number of units of the line, one per open line.
    settledUnits: 0.0d,  // required — The number of settled units of the line.
    cost: new CurrencyAndAmount(...),  // required
    costPortfolioCcy: new CurrencyAndAmount(...),  // required
    currency: "...",  // optional — The commitment currency of the line.
    holdingId: 0L,  // optional — A single identifier for the line within the portfolio, constructed from the LusidInstrumentId, sub-holding keys and currency.
    investorRecordId: "...",  // required — The identifier of the investor record the line belongs to, as the partners register serves it: the value of its Instrument/default/FundEntityId property when it has one, otherwise the InvestorEntityId its CapitalInterest declares when that is a single value, otherwise its LUSID instrument id. An InvestorEntityId in the &#39;idTypeScope/idTypeCode/value&#39; form is served as the LUSID instrument id until the partner routes accept that form.
    commitmentLineId: "...",  // required — The identifier of the commitment (register) line, as its capital-interest instrument declares it.
    committed: 0.0d,  // required — The committed capital, in the commitment currency.
    uncalledCommitment: 0.0d,  // required — The commitment not yet called, in the commitment currency.
    paidIn: 0.0d,  // required — The capital paid in, in the commitment currency.
    returned: 0.0d,  // required — The capital returned, in the commitment currency.
    recallable: 0.0d,  // required — The returned capital that may be recalled, in the commitment currency.
    unfunded: 0.0d  // required — The unfunded commitment: the uncalled commitment plus the recallable capital, in the commitment currency.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RegistryLine>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [PerpetualProperty](PerpetualProperty.md) — used in `SubHoldingKeys`
- [Property](Property.md) — used in `Properties`
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

