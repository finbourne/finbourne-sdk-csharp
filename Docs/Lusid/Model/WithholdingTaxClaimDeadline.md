# Finbourne.Sdk.Lusid.Model.WithholdingTaxClaimDeadline

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RelationalDatasetDefinitionId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **Fund** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **TaxMarket** | **string** | Required | The tax market the deadline applies to: the country of the instrument that paid the income, not the tax country of the holder. It is compared exactly and case-sensitively, and it is not trimmed. |
| **EffectiveAt** | **DateTimeOffset** | Required | The effective datetime of the deadline. The deadline applies to a claim whose pay date is on or after the UTC date of this datetime. |
| **DeadlineMonths** | **int** | Required | A withholding tax reclaim claim expires this whole number of months after its pay date, or after the end of the calendar year of its pay date, as the deadline basis says. It is from 0 to 1200. |
| **DeadlineBasis** | **string** | Required | The date the months count from: PayDate, the pay date of the claim, or EndOfPayDateYear, the end of the calendar year of the pay date. Available values: PayDate, EndOfPayDateYear. |
| **EffectiveAtEntered** | **string** | Required | The effectiveAt datetime as entered when the DataPoint was created. |
| **DataPointVersion** | [DataPointVersion](DataPointVersion.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxClaimDeadline(
    relationalDatasetDefinitionId: new ResourceId(...),  // required
    fund: new ResourceId(...),  // optional
    taxMarket: "...",  // required — The tax market the deadline applies to: the country of the instrument that paid the income, not the tax country of the holder. It is compared exactly and case-sensitively, and it is not trimmed.
    effectiveAt: DateTimeOffset.Now,  // required — The effective datetime of the deadline. The deadline applies to a claim whose pay date is on or after the UTC date of this datetime.
    deadlineMonths: 0,  // required — A withholding tax reclaim claim expires this whole number of months after its pay date, or after the end of the calendar year of its pay date, as the deadline basis says. It is from 0 to 1200.
    deadlineBasis: "...",  // required — The date the months count from: PayDate, the pay date of the claim, or EndOfPayDateYear, the end of the calendar year of the pay date. Available values: PayDate, EndOfPayDateYear.
    effectiveAtEntered: "...",  // required — The effectiveAt datetime as entered when the DataPoint was created.
    dataPointVersion: new DataPointVersion(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxClaimDeadline>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [DataPointVersion](DataPointVersion.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

