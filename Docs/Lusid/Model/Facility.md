# Finbourne.Sdk.Lusid.Model.Facility

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Href** | **string** | Optional | The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime. |
| **FacilityCode** | **string** | Optional | The code of the Facility, unique within the Fund. |
| **DisplayName** | **string** | Required | The name of the Facility. |
| **Description** | **string** | Optional | A description for the Facility. |
| **Lender** | **string** | Required | The name of the lender providing the Facility. |
| **Limit** | **decimal** | Required | The committed limit of the Facility. Must be greater than zero. |
| **Currency** | **string** | Required | The three-letter currency code in which the Facility is denominated. |
| **RateReference** | **string** | Optional | The reference rate the Facility interest is based on, for example SOFR. Optional. |
| **Margin** | **decimal** | Required | The margin over the reference rate, expressed as a decimal. Must be zero or greater. |
| **CommitmentFeeRate** | **decimal** | Required | The annual commitment fee rate charged on the undrawn balance, expressed as a decimal. Must be zero or greater. |
| **DayCountConvention** | **string** | Required | The day count convention used to accrue interest. One of: Act360, Act365, Act365F, Thirty360. |
| **AvailableFrom** | **DateTimeOffset?** | Optional | The first date the Facility may be drawn, inclusive. A draw dated before it is refused. Required on creation; a Facility stored without one may be drawn on any date. |
| **MaturityDate** | **DateTimeOffset?** | Optional | The last date the Facility may be drawn, inclusive. A draw dated after it is refused; a repayment is not. Optional; omit for a Facility with no maturity. |
| **LimitChanges** | [List&lt;FacilityLimitChange&gt;](FacilityLimitChange.md) | Optional | Changes to the committed limit after the initial limit, each in force from its effective date until the next. Each must take effect after AvailableFrom and, when set, on or before MaturityDate. A draw is held to the limit in force on its date. |
| **Warnings** | [List&lt;Warning&gt;](Warning.md) | Optional | Warnings about the Facility as stored, for example that its limit is now below what is already drawn. Only present on a successful update. |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new Facility(
    href: "...",  // optional — The specific Uniform Resource Identifier (URI) for this resource at the requested effective and asAt datetime.
    facilityCode: "...",  // optional — The code of the Facility, unique within the Fund.
    displayName: "...",  // required — The name of the Facility.
    description: "...",  // optional — A description for the Facility.
    lender: "...",  // required — The name of the lender providing the Facility.
    limit: 0.0d,  // required — The committed limit of the Facility. Must be greater than zero.
    currency: "...",  // required — The three-letter currency code in which the Facility is denominated.
    rateReference: "...",  // optional — The reference rate the Facility interest is based on, for example SOFR. Optional.
    margin: 0.0d,  // required — The margin over the reference rate, expressed as a decimal. Must be zero or greater.
    commitmentFeeRate: 0.0d,  // required — The annual commitment fee rate charged on the undrawn balance, expressed as a decimal. Must be zero or greater.
    dayCountConvention: "...",  // required — The day count convention used to accrue interest. One of: Act360, Act365, Act365F, Thirty360.
    availableFrom: DateTimeOffset.Now,  // optional — The first date the Facility may be drawn, inclusive. A draw dated before it is refused. Required on creation; a Facility stored without one may be drawn on any date.
    maturityDate: DateTimeOffset.Now,  // optional — The last date the Facility may be drawn, inclusive. A draw dated after it is refused; a repayment is not. Optional; omit for a Facility with no maturity.
    limitChanges: new List<FacilityLimitChange>(),  // optional — Changes to the committed limit after the initial limit, each in force from its effective date until the next. Each must take effect after AvailableFrom and, when set, on or before MaturityDate. A draw is held to the limit in force on its date.
    warnings: new List<Warning>(),  // optional — Warnings about the Facility as stored, for example that its limit is now below what is already drawn. Only present on a successful update.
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
var instance = JsonConvert.DeserializeObject<Facility>(json);
```

- [FacilityLimitChange](FacilityLimitChange.md) — used in `LimitChanges`
- [Warning](Warning.md) — used in `Warnings`
- [ModelVersion](ModelVersion.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

